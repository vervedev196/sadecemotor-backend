using MassTransit;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Payments.Consumer.Services.Invoice;
using Payments.Data.Relational.Entities;
using Payments.Data.Relational.Enums;
using Payments.Data.Relational.Interfaces;
using Payments.Data.Relational.Specifications.PaymentConfigs;
using Payments.Data.Relational.Specifications.Payments;
using SadeceMotor.Shared.Contracts.Payment;
using SadeceMotor.Shared.Protos;
using SadeceMotor.Shared.Services;

namespace Payments.API.Consumer.EInvoice;

public class GenerateInvoiceConsumer(
    IPaymentRepository paymentRepository,
    IPaymentConfigRepository paymentConfigRepository,
    IEdmInvoiceService edmInvoiceService,
    IAuditLogRepository auditLogRepository,
    IOptions<InvoiceOptions> invoiceOptions) : IConsumer<PaymentCompletedEvent>
{
    private const string EAchiveInvoiceProfile = "EARSIVFATURA";
    private const string EInvoiceProfile = "TICARIFATURA";

    public async Task Consume(ConsumeContext<PaymentCompletedEvent> context)
    {
        var paymentSpecification = new GetPaymentByIdSpecification(context.Message.PaymentId, "Cart", "Cart.CartItems");
        var payment = paymentRepository.Get(paymentSpecification);

        var account = await IdentityGrpcClient.GetAccountDetailById(payment.CustomerId);

        GetLocationInfoResponse? location = null;
        if (!string.IsNullOrWhiteSpace(account.CityId) && !string.IsNullOrWhiteSpace(account.TownId))
        {
            location = await ClassifiedAdGrpcClient.GetLocationInfo(Guid.Parse(account.CityId), Guid.Parse(account.TownId));
        }

        var paymentConfigsSpecification = new GetAllPaymentConfigsSpecification();
        var paymentConfigs = paymentConfigRepository.GetAll(paymentConfigsSpecification).ToList();

        var invoiceProfile = EAchiveInvoiceProfile;
        var hasTaxNumber = !string.IsNullOrEmpty(account.TaxNumber);
        var eInvoiceUser = await edmInvoiceService.CheckUserAsync(account.TaxNumber ?? account.IdentityNumber);

        if (eInvoiceUser.result)
        {
            invoiceProfile = EInvoiceProfile;
        }

        var invoiceSerialConfigType = invoiceProfile == EInvoiceProfile ? PaymentConfigType.EInvoiceSerial : PaymentConfigType.EArchiveInvoiceSerial;
        var lastNumberConfigType = invoiceProfile == EInvoiceProfile ? PaymentConfigType.LastEInvoiceNumber : PaymentConfigType.LastEArchiveInvoiceNumber;
        var invoiceSerial = paymentConfigs.Find(f => f.PaymentConfigType == invoiceSerialConfigType)?.Value ?? null;
        var lastNumberString = paymentConfigs.Find(f => f.PaymentConfigType == lastNumberConfigType)?.Value ?? null;

        if (invoiceSerial is null || lastNumberString is null)
            throw new Exception("Invoice Configuration not correct");

        int.TryParse(lastNumberString, out int lastNumber);
        var totalAmount = Math.Round(payment.Cart.CartItems.Sum(s => s.Amount), 2);
        var taxableAmount = Math.Round(totalAmount / 1.20m, 2);
        var receiverTaxNumber = string.IsNullOrEmpty(account.TaxNumber) ? string.IsNullOrEmpty(account.IdentityNumber) ? "11111111111" : account.IdentityNumber : account.TaxNumber;
        var itemOrder = 1;
        var year = DateTime.UtcNow.Year;
        var invoiceNumber = $"{invoiceSerial}{year}{(++lastNumber).ToString().PadLeft(9, '0')}";

        var invoiceRequestModel = new SendInvoiceModel
        {
            InvoiceDate = DateTime.UtcNow,
            InvoiceProfile = invoiceProfile,
            InvoiceTypeCode = "SATIS",
            InvoiceNote = "",
            DocumentCurrencyCode = "TRY",
            InvoiceNumber = invoiceNumber,
            WebsiteName = invoiceOptions.Value.WebsiteName,
            SenderAlias = invoiceOptions.Value.SenderAlias,
            SenderTaxNumber = invoiceOptions.Value.SenderTaxNumber,
            SenderTaxSchemeId = invoiceOptions.Value.SenderTaxSchemeId,
            SenderFirmName = invoiceOptions.Value.SenderFirmName,
            SenderBuildingName = invoiceOptions.Value.SenderBuildingName,
            SenderCitySubDivisionName = invoiceOptions.Value.SenderCitySubDivisionName,
            SenderCityName = invoiceOptions.Value.SenderCityName,
            SenderCountryName = invoiceOptions.Value.SenderCountryName,
            SenderCountryCode = invoiceOptions.Value.SenderCountryCode,
            SenderTaxSchemeName = invoiceOptions.Value.SenderTaxSchemeName,
            ReceiverAlias = invoiceProfile == EInvoiceProfile ? eInvoiceUser.alias : account.Email,
            ReceiverTaxNumber = receiverTaxNumber,
            ReceiverTaxSchemeId = hasTaxNumber ? "VKN" : "TCKN",
            ReceiverName = hasTaxNumber ? account.CompanyName : $"{account.FirstName}{account.LastName}",
            ReceiverBuildingName = account.Address ?? "Türkiye",
            ReceiverCitySubDivisionName = string.IsNullOrWhiteSpace(location?.TownName) ? "-" : location!.TownName,
            ReceiverCityName =  string.IsNullOrWhiteSpace(location?.CityName) ? "-" : location!.CityName,
            ReceiverCountryName = "Türkiye",
            ReceiverCountryCode = "TR",
            ReceiverTaxSchemeName = hasTaxNumber ? "VKN" : "TCKN",
            ReceiverContactEmail = account.Email,
            ReceiverPersonFirstName = account.FirstName,
            ReceiverPersonLastName = account.LastName,
            /*InvoiceAllowanceCharges = new List<InvoiceAllowanceCharge>()
            {
                new InvoiceAllowanceCharge()
                {
                    MultiplierFactorNumeric = 0.1m,
                    Amount = 10
                }
            },*/
            InvoiceTaxTotals =
            [
                new InvoiceTaxTotal
                {
                    Amount = totalAmount,
                    InvoiceTaxSubTotals =
                    [
                        new InvoiceTaxSubTotal
                        {
                            TaxableAmount = taxableAmount,
                            TaxAmount = Math.Round(totalAmount - taxableAmount, 2),
                            CalculationSequenceNumeric = 1,
                            Percent = 20,
                            InvoiceTaxCategory = new InvoiceTaxCategory
                            {
                                TaxName = "KDV",
                                TaxTypeCode = "0015"
                            }
                        }
                    ]
                }
            ],
            InvoiceLegalMonetaryTotal = new InvoiceLegalMonetaryTotal
            {
                LineExtensionAmount = taxableAmount,
                TaxExclusiveAmount = taxableAmount,
                TaxInclusiveAmount = totalAmount,
                AllowanceTotalAmount = 0,
                PayableAmount = totalAmount
            },
            InvoiceLineItems = payment.Cart.CartItems.Select(s => new InvoiceLineItem
            {
                Id = (itemOrder++).ToString(),
                QuantityUnitCode = "C62",
                QuantityValue = s.Quantity,
                LineExtensionValue = Math.Round(s.Amount - (s.Amount - s.Amount / 1.20m), 2),
                InvoiceTaxTotal = new InvoiceTaxTotal
                {
                    Amount = s.Amount,
                    InvoiceTaxSubTotals =
                    [
                        new InvoiceTaxSubTotal
                        {
                            TaxableAmount = Math.Round(s.Amount - (s.Amount - s.Amount / 1.20m), 2),
                            TaxAmount = Math.Round(s.Amount - s.Amount / 1.20m, 2),
                            CalculationSequenceNumeric = 1,
                            Percent = 20,
                            InvoiceTaxCategory = new InvoiceTaxCategory
                            {
                                TaxName = "KDV",
                                TaxTypeCode = "0015"
                            }
                        }
                    ]
                },
                ItemName = s.ItemName,
                Price = Math.Round(s.Amount - (s.Amount - s.Amount / 1.20m), 2)
            }).ToList()
        };

        var invoiceResult = await edmInvoiceService.SendInvoiceAsync(invoiceRequestModel);
        var log = new AuditLog(payment.PaymentId, AuditLogType.SendInvoice, JsonConvert.SerializeObject(invoiceRequestModel));
        log.AddResponse(JsonConvert.SerializeObject(invoiceResult));
        auditLogRepository.Add(log);
        await auditLogRepository.SaveAsync();


        if (invoiceResult.Status)
        {
            var configChange = paymentConfigs.FirstOrDefault(f => f.PaymentConfigType == lastNumberConfigType);
            configChange.UpdateValue(lastNumber.ToString(), nameof(GenerateInvoiceConsumer));

            paymentConfigRepository.Update(configChange);

            payment.SetInvoiceNumber(invoiceNumber);
            payment.SetInvoiceXml(invoiceResult.XmlBody);
            payment.SetInvoiceId(invoiceResult.Uuid);

            paymentRepository.Update(payment);
            await paymentRepository.SaveAsync();
        }
    }
}

public class GenerateInvoiceConsumerDefinition : ConsumerDefinition<GenerateInvoiceConsumer>
{
    public GenerateInvoiceConsumerDefinition()
    {
        EndpointName = "generate_invoice";
        ConcurrentMessageLimit = 1;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator,
        IConsumerConfigurator<GenerateInvoiceConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Interval(10, TimeSpan.FromSeconds(300)));
    }
}