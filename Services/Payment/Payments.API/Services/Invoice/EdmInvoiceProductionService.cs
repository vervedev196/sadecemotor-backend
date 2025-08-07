using System.Xml;
using System.Xml.Serialization;
using MassTransit;
using Microsoft.Extensions.Options;
using Payments.API.EFaturaEDMProduction;
using SadeceMotor.Shared.Contracts.Emails;

namespace Payments.Consumer.Services.Invoice;

public class EdmInvoiceProductionService : IEdmInvoiceService
{
    private EFaturaEDMPortClient _eFaturaEdmPortClient;
    private readonly REQUEST_HEADERType _requestHeaderType;
    private readonly string _invoiceUser;
    private readonly string _invoiceUserPassword;
    private readonly ILogger<EdmInvoiceProductionService> _logger;
    private readonly IBus _bus;

    public EdmInvoiceProductionService(ILogger<EdmInvoiceProductionService> logger, IBus bus, IOptions<InvoiceOptions> invoiceOptions)
    {
        _requestHeaderType = new REQUEST_HEADERType()
        {
            CLIENT_TXN_ID = Guid.NewGuid().ToString(),
            ACTION_DATE = DateTime.Now,
            ACTION_DATESpecified = true,
            APPLICATION_NAME = "Entegre Turk",
            HOSTNAME = "EntegreTurk",
            CHANNEL_NAME = "",
            COMPRESSED = "N",
            REASON = "EntegreTürk"
        };
        _invoiceUser = invoiceOptions.Value.Username;
        _invoiceUserPassword = invoiceOptions.Value.Password;
        _logger = logger;
        _bus = bus;
    }

    private async Task<string> LoginAsync()
    {
        _eFaturaEdmPortClient = new EFaturaEDMPortClient(EFaturaEDMPortClient.EndpointConfiguration.EFaturaEDMPort);

        
        _requestHeaderType.ACTION_DATE = DateTime.Now;
        _requestHeaderType.CHANNEL_NAME = "Entegre Türk";

        try
        {
            var result = await _eFaturaEdmPortClient.LoginAsync(new LoginRequest()
            {
                USER_NAME = _invoiceUser,
                PASSWORD = _invoiceUserPassword,
                REQUEST_HEADER = _requestHeaderType,
                SECRET_KEY = "C11F6639-989A-4E92-8B95-95C21A8D25F3"
            });

            return result.LoginResponse.SESSION_ID;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return null;
        }
    }

    public async Task<(string? alias, bool result)> CheckUserAsync(string taxNumber)
    {
        _eFaturaEdmPortClient = new EFaturaEDMPortClient(EFaturaEDMPortClient.EndpointConfiguration.EFaturaEDMPort);

        var sessionId = await LoginAsync();
        _requestHeaderType.SESSION_ID = sessionId;
        _requestHeaderType.ACTION_DATE = DateTime.Now;

        var user = await _eFaturaEdmPortClient.CheckUserAsync(new CheckUserRequest()
        {
            REQUEST_HEADER = _requestHeaderType,
            USER = new GIBUSER()
            {
                IDENTIFIER = taxNumber
            }
        });

        var selectedUser = user.CheckUserResponse.FirstOrDefault(p => p.UNIT == "PK");

        var any = user.CheckUserResponse.Length > 0 && user.CheckUserResponse.Count(f => f.IDENTIFIER == taxNumber) > 0;
        return (selectedUser?.ALIAS, any);
    }

    public async Task<byte[]> GetInvoice(string UUID)
    {
        _eFaturaEdmPortClient = new EFaturaEDMPortClient(EFaturaEDMPortClient.EndpointConfiguration.EFaturaEDMPort);

        var sessionId = await LoginAsync();
        _requestHeaderType.SESSION_ID = sessionId;
        _requestHeaderType.CLIENT_TXN_ID = "44cb7301-755c-46f0-be3c-507bd9f89bf1";
        _requestHeaderType.ACTION_DATE = DateTime.Now;
        _requestHeaderType.REASON = "Test";
        _requestHeaderType.APPLICATION_NAME = "Entegre Türk";
        _requestHeaderType.HOSTNAME = "Entegre Türk";
        _requestHeaderType.COMPRESSED = "N";

        var result = await _eFaturaEdmPortClient.GetInvoiceAsync(new GetInvoiceRequest()
        {
            HEADER_ONLY = "N",
            INVOICE_CONTENT_TYPE = INVOICE_CONTENT_TYPE.HTML,
            INVOICE_SEARCH_KEY = new GetInvoiceRequestINVOICE_SEARCH_KEY()
            {
                UUID = UUID
            },
            REQUEST_HEADER = _requestHeaderType
        });

        return result.GetInvoiceResponse?.First()?.CONTENT.Value;
    }

    public async Task<(bool Status, string Uuid, string XmlBody, string ErrorMessage)> SendInvoiceAsync(SendInvoiceModel model)
    {
        _eFaturaEdmPortClient = new EFaturaEDMPortClient(EFaturaEDMPortClient.EndpointConfiguration.EFaturaEDMPort);
        _eFaturaEdmPortClient.Endpoint.Binding.ReceiveTimeout = TimeSpan.FromMinutes(5);
        _eFaturaEdmPortClient.Endpoint.Binding.SendTimeout = TimeSpan.FromMinutes(5);
        _eFaturaEdmPortClient.Endpoint.Binding.OpenTimeout = TimeSpan.FromMinutes(5);
        _eFaturaEdmPortClient.Endpoint.Binding.CloseTimeout = TimeSpan.FromMinutes(5);

        var invoiceUuid = Guid.NewGuid().ToString();

        InvoiceType invoice = new InvoiceType()
        {
            UBLExtensions = new UBLExtensionType[]
            {
                new UBLExtensionType()
                {
                    ExtensionContent = ""
                }
            },
            UBLVersionID = new UBLVersionIDType()
            {
                Value = "2.1"
            },
            CustomizationID = new CustomizationIDType()
            {
                Value = "TR1.2"
            },
            ProfileID = new ProfileIDType()
            {
                Value = model.InvoiceProfile
            },
            ID = new IDType()
            {
                Value = model.InvoiceNumber
            },
            CopyIndicator = new CopyIndicatorType()
            {
                Value = false
            },
            UUID = new UUIDType()
            {
                Value = invoiceUuid
            },
            IssueDate = new IssueDateType()
            {
                Value = model.InvoiceDate
            },
            IssueTime = new IssueTimeType()
            {
                Value = model.InvoiceDate
            },
            InvoiceTypeCode = new InvoiceTypeCodeType()
            {
                Value = model.InvoiceTypeCode
            },
            Note = new NoteType[]
            {
                new NoteType()
                {
                    Value = model.InvoiceNote
                }
            },
            DocumentCurrencyCode = new DocumentCurrencyCodeType()
            {
                Value = model.DocumentCurrencyCode
            },
            LineCountNumeric = new LineCountNumericType()
            {
                Value = 1
            },
            AccountingSupplierParty = new SupplierPartyType()
            {
                Party = new PartyType()
                {
                    WebsiteURI = new WebsiteURIType()
                    {
                        Value = model.WebsiteName
                    },
                    PartyIdentification = new PartyIdentificationType[]
                    {
                        new PartyIdentificationType()
                        {
                            ID = new IDType()
                            {
                                Value = model.SenderTaxNumber,
                                schemeID = model.SenderTaxSchemeId
                            }
                        },
                    },
                    PartyName = new PartyNameType()
                    {
                        Name = new NameType1()
                        {
                            Value = model.SenderFirmName
                        }
                    },
                    PostalAddress = new AddressType()
                    {
                        BuildingName = new BuildingNameType()
                        {
                            Value = model.SenderBuildingName
                        },
                        CitySubdivisionName = new CitySubdivisionNameType()
                        {
                            Value = model.SenderCitySubDivisionName
                        },
                        CityName = new CityNameType()
                        {
                            Value = model.SenderCityName
                        },
                        Country = new CountryType()
                        {
                            Name = new NameType1()
                            {
                                Value = model.SenderCountryName
                            },
                            IdentificationCode = new IdentificationCodeType()
                            {
                                Value = model.SenderCountryCode
                            }
                        }
                    },
                    PartyTaxScheme = new PartyTaxSchemeType()
                    {
                        TaxScheme = new TaxSchemeType()
                        {
                            Name = new NameType1()
                            {
                                Value = model.SenderTaxSchemeName
                            }
                        }
                    }
                }
            },
            AccountingCustomerParty = new CustomerPartyType()
            {
                Party = new PartyType()
                {
                    PartyIdentification = new PartyIdentificationType[]
                    {
                        new PartyIdentificationType()
                        {
                            ID = new IDType()
                            {
                                Value = model.ReceiverTaxNumber,
                                schemeID = model.ReceiverTaxSchemeId
                            }
                        },
                    },
                    PartyName = new PartyNameType()
                    {
                        Name = new NameType1()
                        {
                            Value = model.ReceiverName
                        }
                    },
                    PostalAddress = new AddressType()
                    {
                        BuildingName = new BuildingNameType()
                        {
                            Value = model.ReceiverBuildingName
                        },
                        CitySubdivisionName = new CitySubdivisionNameType()
                        {
                            Value = model.ReceiverCitySubDivisionName
                        },
                        CityName = new CityNameType()
                        {
                            Value = model.ReceiverCityName
                        },
                        Country = new CountryType()
                        {
                            Name = new NameType1()
                            {
                                Value = model.ReceiverCountryName
                            },
                            IdentificationCode = new IdentificationCodeType()
                            {
                                Value = model.ReceiverCountryCode
                            }
                        }
                    },
                    PartyTaxScheme = new PartyTaxSchemeType()
                    {
                        TaxScheme = new TaxSchemeType()
                        {
                            Name = new NameType1()
                            {
                                Value = model.ReceiverTaxSchemeName
                            }
                        }
                    },
                    Contact = new ContactType()
                    {
                        ElectronicMail = new ElectronicMailType()
                        {
                            Value = model.ReceiverContactEmail
                        }
                    },
                    Person = new PersonType()
                    {
                        FamilyName = new FamilyNameType()
                        {
                            Value = model.ReceiverPersonLastName
                        },
                        FirstName = new FirstNameType()
                        {
                            Value = model.ReceiverPersonFirstName
                        }
                    }
                }
            },
            /*AllowanceCharge = model.InvoiceAllowanceCharges.Select(allowance =>
                new AllowanceChargeType()
                {
                    ChargeIndicator = new ChargeIndicatorType()
                    {
                        Value = false
                    },
                    MultiplierFactorNumeric = new MultiplierFactorNumericType()
                    {
                        Value = allowance.MultiplierFactorNumeric
                    },
                    Amount = new AmountType2()
                    {
                        Value = allowance.Amount,
                        currencyID = model.DocumentCurrencyCode
                    }
                }).ToArray(),*/
            TaxTotal = model.InvoiceTaxTotals.Select(tax => new TaxTotalType()
            {
                TaxAmount = new TaxAmountType()
                {
                    Value = tax.Amount,
                    currencyID = model.DocumentCurrencyCode
                },
                TaxSubtotal = tax.InvoiceTaxSubTotals.Select(sub => new TaxSubtotalType()
                {
                    TaxableAmount = new TaxableAmountType()
                    {
                        Value = sub.TaxableAmount,
                        currencyID = model.DocumentCurrencyCode
                    },
                    TaxAmount = new TaxAmountType()
                    {
                        Value = sub.TaxAmount,
                        currencyID = model.DocumentCurrencyCode
                    },
                    CalculationSequenceNumeric = new CalculationSequenceNumericType()
                    {
                        Value = sub.CalculationSequenceNumeric
                    },
                    Percent = new PercentType1()
                    {
                        Value = sub.Percent
                    },
                    TaxCategory = new TaxCategoryType()
                    {
                        TaxScheme = new TaxSchemeType()
                        {
                            Name = new NameType1()
                            {
                                Value = sub.InvoiceTaxCategory.TaxName
                            },
                            TaxTypeCode = new TaxTypeCodeType()
                            {
                                Value = sub.InvoiceTaxCategory.TaxTypeCode
                            }
                        }
                    }
                }).ToArray(),
            }).ToArray(),
            LegalMonetaryTotal = new MonetaryTotalType()
            {
                LineExtensionAmount = new LineExtensionAmountType()
                {
                    currencyID = model.DocumentCurrencyCode,
                    Value = model.InvoiceLegalMonetaryTotal.LineExtensionAmount
                },
                TaxExclusiveAmount = new TaxExclusiveAmountType()
                {
                    currencyID = model.DocumentCurrencyCode,
                    Value = model.InvoiceLegalMonetaryTotal.TaxExclusiveAmount
                },
                TaxInclusiveAmount = new TaxInclusiveAmountType()
                {
                    currencyID = model.DocumentCurrencyCode,
                    Value = model.InvoiceLegalMonetaryTotal.TaxInclusiveAmount
                },
                AllowanceTotalAmount = new AllowanceTotalAmountType()
                {
                    currencyID = model.DocumentCurrencyCode,
                    Value = model.InvoiceLegalMonetaryTotal.AllowanceTotalAmount
                },
                PayableAmount = new PayableAmountType()
                {
                    currencyID = model.DocumentCurrencyCode,
                    Value = model.InvoiceLegalMonetaryTotal.PayableAmount
                }
            },
            InvoiceLine = model.InvoiceLineItems.Select(invoiceLine => new InvoiceLineType()
            {
                ID = new IDType()
                {
                    Value = invoiceLine.Id
                },
                InvoicedQuantity = new InvoicedQuantityType()
                {
                    unitCode = invoiceLine.QuantityUnitCode,
                    Value = invoiceLine.QuantityValue
                },
                LineExtensionAmount = new LineExtensionAmountType()
                {
                    currencyID = model.DocumentCurrencyCode,
                    Value = invoiceLine.LineExtensionValue
                },
                TaxTotal = new TaxTotalType()
                {
                    TaxAmount = new TaxAmountType()
                    {
                        currencyID = model.DocumentCurrencyCode,
                        Value = invoiceLine.InvoiceTaxTotal.Amount
                    },
                    TaxSubtotal = invoiceLine.InvoiceTaxTotal.InvoiceTaxSubTotals.Select(taxSub =>
                        new TaxSubtotalType()
                        {
                            TaxableAmount = new TaxableAmountType()
                            {
                                currencyID = model.DocumentCurrencyCode,
                                Value = taxSub.TaxableAmount
                            },
                            TaxAmount = new TaxAmountType()
                            {
                                currencyID = model.DocumentCurrencyCode,
                                Value = taxSub.TaxAmount
                            },
                            CalculationSequenceNumeric = new CalculationSequenceNumericType()
                            {
                                Value = taxSub.CalculationSequenceNumeric
                            },
                            Percent = new PercentType1()
                            {
                                Value = taxSub.Percent
                            },
                            TaxCategory = new TaxCategoryType()
                            {
                                TaxScheme = new TaxSchemeType()
                                {
                                    Name = new NameType1()
                                    {
                                        Value = taxSub.InvoiceTaxCategory.TaxName
                                    },
                                    TaxTypeCode = new TaxTypeCodeType()
                                    {
                                        Value = taxSub.InvoiceTaxCategory.TaxTypeCode
                                    }
                                }
                            }
                        }).ToArray()
                },
                Item = new ItemType()
                {
                    Name = new NameType1()
                    {
                        Value = invoiceLine.ItemName
                    }
                },
                Price = new PriceType()
                {
                    PriceAmount = new PriceAmountType()
                    {
                        Value = invoiceLine.Price,
                        currencyID = model.DocumentCurrencyCode
                    }
                }
            }).ToArray()
        };


        XmlWriterSettings settings = new XmlWriterSettings();
        settings.OmitXmlDeclaration = true;
        settings.Indent = true;

        MemoryStream memoryStream = new MemoryStream();
        XmlWriter writer = XmlWriter.Create(memoryStream, settings);
        XmlSerializer x = new XmlSerializer(invoice.GetType());
        x.Serialize(writer, invoice, Tools.InvoiceNamespaces);

        memoryStream.Flush();
        memoryStream.Seek(0, SeekOrigin.Begin);
        StreamReader srRead = new StreamReader(memoryStream);

        string readXml = srRead.ReadToEnd();
        model.Body = readXml;

        try
        {
            var result = await SendInvoiceToServiceAsync(model);
            if (result.Status)
            {
                return (true, result.Uuid, readXml, result.ErrorMessage);
            }
            
            await _bus.Publish(new EmailSendEvent("busra@sadecemotor.com", "Fatura gönderim hatası", GenerateContactFormEmailBody(model.InvoiceNumber, model.ReceiverAlias, model.ReceiverContactEmail, model.InvoiceDate, model.InvoiceLegalMonetaryTotal.PayableAmount, result.ErrorMessage)));
            
            await _bus.Publish(new EmailSendEvent("murat@sadecemotor.com", "Fatura gönderim hatası", GenerateContactFormEmailBody(model.InvoiceNumber, model.ReceiverAlias, model.ReceiverContactEmail, model.InvoiceDate, model.InvoiceLegalMonetaryTotal.PayableAmount, result.ErrorMessage)));

            return (true, result.Uuid, readXml, result.ErrorMessage);
        }
        catch (Exception ex)
        {
            await _bus.Publish(new EmailSendEvent("murat@sadecemotor.com", "Fatura gönderim hatası", GenerateContactFormEmailBody(model.InvoiceNumber, model.ReceiverAlias, model.ReceiverContactEmail, model.InvoiceDate, model.InvoiceLegalMonetaryTotal.PayableAmount, ex.Message)));
            
            _logger.LogError(ex.Message);

            return (false, null, null, ex.Message);
        }
    }

    private async Task<(bool Status, string Uuid, string ErrorMessage)> SendInvoiceToServiceAsync(SendInvoiceModel model)
    {
        _eFaturaEdmPortClient = new EFaturaEDMPortClient(EFaturaEDMPortClient.EndpointConfiguration.EFaturaEDMPort);
        _eFaturaEdmPortClient.Endpoint.Binding.ReceiveTimeout = TimeSpan.FromMinutes(5);
        _eFaturaEdmPortClient.Endpoint.Binding.SendTimeout = TimeSpan.FromMinutes(5);
        _eFaturaEdmPortClient.Endpoint.Binding.OpenTimeout = TimeSpan.FromMinutes(5);
        _eFaturaEdmPortClient.Endpoint.Binding.CloseTimeout = TimeSpan.FromMinutes(5);
        
        //E Arşiv
        var sessionId = await LoginAsync();
        _requestHeaderType.SESSION_ID = sessionId;
        _requestHeaderType.CLIENT_TXN_ID = "44cb7301-755c-46f0-be3c-507bd9f89bf1";
        _requestHeaderType.ACTION_DATE = DateTime.Now;
        _requestHeaderType.REASON = "Test";
        _requestHeaderType.APPLICATION_NAME = "Entegre Türk";
        _requestHeaderType.HOSTNAME = "Entegre Türk";
        _requestHeaderType.CHANNEL_NAME = model.SenderFirmName; // "Entegre Türk A.Ş.";
        _requestHeaderType.COMPRESSED = "N";
        var invoice = new List<INVOICE>();

        invoice.Add(new INVOICE()
        {
            ID = model.InvoiceNumber, //Fatura No 3 Seri 4 Dönem 9 Karakter geriye kalıyor UT1 2018 000000035,
            UUID = Guid.NewGuid().ToString(),
            CONTENT = new base64Binary()
            {
                Value = Convert.FromBase64String(
                    Convert.ToBase64String(System.Text.UTF8Encoding.UTF8.GetBytes(model.Body)))
            },
            HEADER = new INVOICEHEADER()
            {
                SENDER = model.SenderTaxNumber,
                RECEIVER = model.ReceiverTaxNumber,
                //SUPPLIER = "Gonderici Ünvanı",
                //CUSTOMER = "Alıcı Ünvanı",
                //ISSUE_DATE = DateTime.Now, //"Fatura Tarihi",
                //ISSUE_DATESpecified = true,
                //PAYABLE_AMOUNT = 
                FROM = model.SenderAlias,
                TO = model.ReceiverAlias,

                //PROFILEID = "Fatura Senaryo bilgisi",
                //STATUS = "Fatura edm durum kodu",
                //STATUS_DESCRIPTION = "EDM durum açıklaması",
                //GIB_STATUS_CODE = 0,//"E-Fatura özelinde zarfın GİB durumu",
                //GIB_STATUS_CODESpecified = true,
                //GIB_STATUS_DESCRIPTION = "E fatura özelinde zarfın GİB durum açıklamasıdır",
                //RESPONSE_CODE = "Ticari E-fatura senaryosuna ait faturalar için uygulama yanıtı kodudur(örn:ACCEPT) detaylar için EDM entegrasyon paketindeki, durum kodları listesine bakınız.",
                //RESPONSE_DESCRIPTION = "Yukarıdakinin açıklaması",
                //FILENAME = "Kullanılmıyor",
                //HASH = "Kullanılmıyor",
                //CDATE = DateTime.Now, //EDM sisteminde oluşturulma tarihi
                //CDATESpecified = true,
                //ENVELOPE_IDENTIFIER = "Zarfın id kimlik bilgisi",

                INVOICESERIAL_REQUESTED = "SMT",
                //EXPORT_GTB_REFNO = "Gümrük ticaret bakanlığından dönen REF NO",
                //EXPORT_GTB_GCB_TESCILNO = "Tescil No",
                //EXPORT_GTB_FIILI_IHRACAT_TARIHI = DateTime.Now,
                //EXPORT_GTB_FIILI_IHRACAT_TARIHISpecified = true,
                //INVOICE_TYPE = "SAtış, iade, istisna vb",
                //INVOICE_SEND_TYPE = "E fatura E irsaliye",
                //EARCHIVE_REPORT_UUID = "E Arşiv rapor zarfının UUID",
                //EARCHIVE_REPORT_SENDDATE = DateTime.Now,
                //EARCHIVE_REPORT_STATUS = "E Arsiv rapro durum kodu",
                //EARCHIVE_REPORT_STATUSDESC = "yukarıdakinin açıklaması",
                //CANCEL_EARCHIVE_REPORT_UUID = "",
                //CANCEL_EARCHIVE_REPORT_SENDDATE = DateTime.Now,
                //CANCEL_EARCHIVE_REPORT_STATUS = "",
                //CANCEL_EARCHIVE_REPORT_STATUSDESC = "",
                //ERP_REFERENCE = "Faturanın EDM Bulut ile gelmişse ERP ‘den alınan mantıksal erp referans numarası",
                //DIRECTION = "Faturanın gelen beya giden gönde olduğunu bewlirtmek içindir. “IN” : gelen fatura “OUT”: ggiden fatura"
            }
        });


        invoice.First().HEADER.INTERNETSALES = model.InvoiceProfile == "EARSIVFATURA"; //"internet satısı ise true"
        invoice.First().HEADER.EARCHIVE = model.InvoiceProfile == "EARSIVFATURA"; //E arşiv veya internet satış is true
        if (model.InvoiceProfile == "EARSIVFATURA")
        {
            invoice.First().HEADER.INTERNETSALESDETAILS = new INVOICEHEADERINTERNETSALESDETAILS()
            {
                odemeAracisiAdi = "ParamPos",
                odemeSekli = "ODEMEARACISI",
                webAdresi = "www.sadecemotor.com",
                odemeTarihi = DateTime.UtcNow,
                odemeTarihiSpecified = true
            };
        }

        SendInvoiceRequest request = new SendInvoiceRequest()
        {
            REQUEST_HEADER = _requestHeaderType,
            SENDER = new SendInvoiceRequestSENDER()
            {
                vkn = model.SenderTaxNumber,
                alias = model.SenderAlias
            },
            RECEIVER = new SendInvoiceRequestRECEIVER()
            {
                vkn = model.ReceiverTaxNumber,
                alias = model.ReceiverAlias
            },
            INVOICE = invoice.ToArray()
        };

        try
        {
            var result = await _eFaturaEdmPortClient.SendInvoiceAsync(request);
            return (true, result.SendInvoiceResponse.INVOICE.FirstOrDefault().UUID, result.SendInvoiceResponse.REQUEST_RETURN.RETURN_CODE.ToString());
        }
        catch (Exception e)
        {
            _logger.LogError(e.Message);
            throw new Exception($"Fatura gönderilirken hata oluştu {e.Message}"); //need refactor
        }
    }


    public async Task<int> GetUserCreditCount()
    {
        _eFaturaEdmPortClient = new EFaturaEDMPortClient(EFaturaEDMPortClient.EndpointConfiguration.EFaturaEDMPort);

        var sessionId = await LoginAsync();

        _requestHeaderType.SESSION_ID = sessionId;
        _requestHeaderType.ACTION_DATE = DateTime.Now;

        var result = await _eFaturaEdmPortClient.CheckCounterAsync(new CheckCounterRequest()
        {
            REQUEST_HEADER = _requestHeaderType
        });

        return result.CheckCounterResponse.COUNTER_LEFT;
    }
    
    public string GenerateContactFormEmailBody(string invoiceNumber,string receiver, string receiverEmail,DateTime invoiceDate,decimal amount, string errorMessage)
    {

        var htmlBody = $@"
            <html>
            <body>
                <h2>Fatura Gönderim Hatası</h2>
                <p><strong>Fatura No:</strong> {invoiceNumber}</p>
                <p><strong>Alıcı:</strong> {receiver}</p>
                <p><strong>Alıcı Email:</strong> {receiverEmail}</p>
                <p><strong>Fatura Tarihi:</strong> {invoiceDate:g}</p>
                <p><strong>Fatura Tutarı:</strong> {amount:C0}</p>
                <p><strong>Hata:</strong> {errorMessage}</p>
            </body>
            </html>";

        return htmlBody;
    }
}