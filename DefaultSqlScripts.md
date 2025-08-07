## Metadata
Aşağıdaki sql insertlerin ilgili kategorilere uygun olarak eklenmesi gerekmektedir.
Mesela status için `MetadataType` tablosuna bir kayıt eklenir ve bu kaydın `Id`si ile `MetadataTypeConfig` tablosuna bir kayıt eklenir.

`INSERT INTO public.metadata_type_configs (id, constant_type, metadata_type_id, show_in_list, "order", "CreatedUtc", "CreatedBy", "ModifiedBy", "ModifiedUtc", "DeletedBy", "DeletedUtc") VALUES ('422a0392-e705-4f83-9f31-2144c830dc04', 'Kilometer', '4df9cc53-89f3-4043-b830-34ee913cfd1d', true, 3, '2024-04-04 11:36:01.282049 +00:00', 'Migration', null, null, null, null);
INSERT INTO public.metadata_type_configs (id, constant_type, metadata_type_id, show_in_list, "order", "CreatedUtc", "CreatedBy", "ModifiedBy", "ModifiedUtc", "DeletedBy", "DeletedUtc") VALUES ('a42400a7-e71f-4ad7-8999-80f0bbbd0a26', 'Year', '49e56da1-63c1-4d69-ab65-8f167b77fecd', true, 1, '2024-04-04 11:36:01.282047 +00:00', 'Migration', null, null, null, null);
INSERT INTO public.metadata_type_configs (id, constant_type, metadata_type_id, show_in_list, "order", "CreatedUtc", "CreatedBy", "ModifiedBy", "ModifiedUtc", "DeletedBy", "DeletedUtc") VALUES ('2b77a41f-249f-4e42-b225-5f84a0f460d1', 'EngineDisplacement', 'ca2758c6-1665-4ffd-b48b-58027c881a49', true, 2, '2024-04-04 11:36:01.282048 +00:00', 'Migration', null, null, null, null);
INSERT INTO public.metadata_type_configs (id, constant_type, metadata_type_id, show_in_list, "order", "CreatedUtc", "CreatedBy", "ModifiedBy", "ModifiedUtc", "DeletedBy", "DeletedUtc") VALUES ('50e7d7ef-06d0-4d2c-99f6-bcc120399276', 'MotorcycleUsageCondition', 'a6f02467-336f-4aa1-af36-2bf3d7434ec4', false, 100, '2024-08-28 02:40:33.924000 +00:00', 'Development', null, null, null, null);
INSERT INTO public.metadata_type_configs (id, constant_type, metadata_type_id, show_in_list, "order", "CreatedUtc", "CreatedBy", "ModifiedBy", "ModifiedUtc", "DeletedBy", "DeletedUtc") VALUES ('c3ff75d6-bf3e-4589-b069-3824002cfef1', 'VehicleInspectionDate', 'ab9d84ca-5238-4bd0-812a-d010c71220cd', false, 101, '2024-09-12 00:50:21.141000 +00:00', 'Development', null, null, null, null);
INSERT INTO public.metadata_type_configs (id, constant_type, metadata_type_id, show_in_list, "order", "CreatedUtc", "CreatedBy", "ModifiedBy", "ModifiedUtc", "DeletedBy", "DeletedUtc") VALUES ('2d6e159b-723b-491c-8934-207dba3b5de3', 'UsedSparePartsCondition', '27c20623-864d-4acd-a959-cdeff294d628', false, 100, '2024-09-15 01:08:29.407000 +00:00', 'Development', null, null, null, null);
INSERT INTO public.metadata_type_configs (id, constant_type, metadata_type_id, show_in_list, "order", "CreatedUtc", "CreatedBy", "ModifiedBy", "ModifiedUtc", "DeletedBy", "DeletedUtc") VALUES ('c608369e-a3b6-4832-bc7b-b599321a7a9f', 'Status', '63faac41-1f6e-4ecf-8e2b-c75881bf4cc6', false, 100, '2024-09-15 01:08:29.407000 +00:00', 'Development', null, null, null, null);
INSERT INTO public.metadata_type_configs (id, constant_type, metadata_type_id, show_in_list, "order", "CreatedUtc", "CreatedBy", "ModifiedBy", "ModifiedUtc", "DeletedBy", "DeletedUtc") VALUES ('fe18ffd2-cfc0-4067-8f4f-9a8a0f3c02bc', 'CompatibleBrand', '69541a53-a9fa-4dfe-a1cf-684c124ea160', false, 100, '2024-09-26 01:08:29.407000 +00:00', 'Deployment', null, null, null, null);
INSERT INTO public.metadata_type_configs (id, constant_type, metadata_type_id, show_in_list, "order", "CreatedUtc", "CreatedBy", "ModifiedBy", "ModifiedUtc", "DeletedBy", "DeletedUtc") VALUES ('62d68d56-5d52-49b2-9990-538816225454', 'AccountType', 'fd370dcd-55a6-4eda-972c-7e8d5c884c0f', false, 100, '2024-11-01 00:26:48.802000 +00:00', 'Deployment', null, null, null, null);`

## Payment

E-Fatura kesilebilmesi için gerekli olan konfigürasyonlar aşağıdaki gibi eklenmelidir.

`INSERT INTO public.payment_configs (id, type, value, created_at, created_by, modified_by, modified_at, deleted_by, deleted_at) VALUES ('569cb614-efdb-45ef-9cd1-b2aa9903ec43', 'EInvoiceSerial', 'SPE', '2024-11-06 13:55:08.826000 +00:00', 'ProdDeploy', 'GenerateInvoiceConsumer', null, null, null);
INSERT INTO public.payment_configs (id, type, value, created_at, created_by, modified_by, modified_at, deleted_by, deleted_at) VALUES ('aee92c03-58f3-4cf9-9a17-a10286f6b120', 'LastEInvoiceNumber', '3', '2024-11-06 13:55:11.396000 +00:00', 'ProdDeploy', 'GenerateInvoiceConsumer', '2024-11-19 17:34:41.898466 +00:00', null, null);
INSERT INTO public.payment_configs (id, type, value, created_at, created_by, modified_by, modified_at, deleted_by, deleted_at) VALUES ('29b34a08-7302-4adb-889e-68f5c2ec9170', 'EArchiveInvoiceSerial', 'SPA', '2024-11-06 13:55:08.826000 +00:00', 'ProdDeploy', 'GenerateInvoiceConsumer', null, null, null);
INSERT INTO public.payment_configs (id, type, value, created_at, created_by, modified_by, modified_at, deleted_by, deleted_at) VALUES ('217084fb-1755-47a2-9993-58eea68cae36', 'LastEArchiveInvoiceNumber', '63', '2024-11-06 13:55:11.396000 +00:00', 'ProdDeploy', 'GenerateInvoiceConsumer', '2024-12-04 11:46:51.517419 +00:00', null, null);`

## Identity 

Aşağıdaki Roller Mutlaka Eklenmelidir.

`INSERT INTO public.roles (id, name, normalized_name, concurrency_stamp) VALUES ('5ad5fc7d-9e81-4488-915e-a19be6654492', 'User', 'USER', '76fa9412-2b99-4dc2-aeb9-31f1a4970b87');
INSERT INTO public.roles (id, name, normalized_name, concurrency_stamp) VALUES ('0206648e-3be8-49d6-8885-777a4b010c22', 'CMS User', 'CMS USER', 'bdec8966-e433-45f3-afc9-5e620155cf13');
INSERT INTO public.roles (id, name, normalized_name, concurrency_stamp) VALUES ('d3389873-fb49-4138-9f41-682593abccd7', 'Admin', 'ADMIN', '68FE1D8B-9BB3-4165-AB39-1758E76F3A8C');
INSERT INTO public.roles (id, name, normalized_name, concurrency_stamp) VALUES ('f2b9f35f-b6ee-4ebc-a48c-b271b16c3691', 'Super Admin', 'SUPER ADMIN', 'E433C4FF-20FA-4F0E-9ACA-325900DDC7F8');`

Sistemde bulunan claimler aşağıdaki gibidir.

`INSERT INTO public.claims (id, name, value, description) VALUES ('0a1c72e5-047d-46f9-a5f4-ba9a3185f279', 'ListingRead', 'LISTING_READ', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('1549d8ec-e13b-40a2-b2cf-8ca4dbbac254', 'ContentPageRead', 'CONTENTPAGE_READ', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('1b7d442b-fc40-4c37-ba80-b49659b8da42', 'FeedCreate', 'FEED_CREATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('1dedebfd-4d3e-4390-93e0-0c6a315767fa', 'SliderUpdate', 'SLIDER_UPDATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('1e4a8271-aeaf-4951-9afe-46a7848583ce', 'CommunityCreate', 'COMMUNITY_CREATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('1fbcd9a3-a158-4445-8cde-e2f01f94d8f4', 'MetadataCreate', 'METADATA_CREATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('238d275e-655d-4236-8a8e-b39d5913d5c7', 'ContentPageCreate', 'CONTENTPAGE_CREATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('2452bd26-4224-48db-9f00-5e2bb1a14ec2', 'BlogUpdate', 'BLOG_UPDATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('25aa3515-8da1-4b66-ba98-b9d95c8e6273', 'ListingDelete', 'LISTING_DELETE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('305a7e88-3666-4113-a3bf-a5b592a7294d', 'ContentPageUpdate', 'CONTENTPAGE_UPDATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('3bf9f321-9ee9-4a9a-9006-aebcf37c3ea1', 'CommunityDelete', 'COMMUNITY_DELETE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('3c9d0be4-4045-46f5-87b9-adc151de9221', 'AccountUpdate', 'ACCOUNT_UPDATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('3e5cca74-3888-4ac7-b30a-eae502060ffa', 'DataImportCreate', 'DATAIMPORT_CREATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('4154d7ba-1b68-4668-bf45-2a228987f227', 'AppSettingsRead', 'APPSETTINGS_READ', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('454da44b-beb1-4911-b744-ceb551e33655', 'AuthorDelete', 'AUTHOR_DELETE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('45cb961d-fbf1-495d-b4c2-20d9ab2ee966', 'BlogRead', 'BLOG_READ', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('47d7138c-657a-4c83-91c2-6397cb117ab4', 'EventCreate', 'EVENT_CREATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('55a26f91-9e2e-48b8-bf7d-590fb5120fff', 'AcademyUpdate', 'ACADEMY_UPDATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('56fe64cf-6df1-4623-8d59-e30c5aa49684', 'SliderDelete', 'SLIDER_DELETE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('577f645f-6142-4f27-86eb-21cf4ba360b7', 'DataImportDelete', 'DATAIMPORT_DELETE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('6197fe9a-9e96-44a1-beb2-f8a26895e6b6', 'MarketPlaceCreate', 'MARKETPLACE_CREATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('6473be55-80fd-49fa-ad40-fd6464e34b2f', 'EventRead', 'EVENT_READ', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('67086789-6f2a-49b7-be9d-06ead6956c2a', 'AppSettingsUpdate', 'APPSETTINGS_UPDATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('6d36f870-5e88-4679-ab59-4801a48c73e7', 'BlogDelete', 'BLOG_DELETE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('71c43439-0473-44ca-9a03-16c0c787335a', 'MarketPlaceUpdate', 'MARKETPLACE_UPDATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('721e5429-9750-4193-bdc9-7319222051e4', 'CommunityUpdate', 'COMMUNITY_UPDATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('725843b5-610e-4b0f-8283-11585a0d9d27', 'DataImportRead', 'DATAIMPORT_READ', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('7546f438-1c8c-44b7-82ed-fd6aded9edd5', 'BlogCreate', 'BLOG_CREATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('7a2d52ea-bad1-430f-a6ac-60a3bc41e825', 'FeedDelete', 'FEED_DELETE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('80553336-ce9a-4a3a-9ccc-0c82423e0370', 'CommunityRead', 'COMMUNITY_READ', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('81e5f644-fb79-4685-8dce-5b7fd20e8fa5', 'MetadataDelete', 'METADATA_DELETE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('838b16e5-532b-4994-b954-5f0c6f0ecda0', 'FeedUpdate', 'FEED_UPDATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('875c16c7-6cb9-4d74-97e1-5f7eb618123d', 'AcademyRead', 'ACADEMY_READ', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('8de188cb-38dc-4359-ab2e-565f1f8e6b00', 'AccountRead', 'ACCOUNT_READ', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('8ebda89e-6ed4-4e6a-a846-c2c975227e06', 'ContactFormUpdate', 'CONTACTFORM_UPDATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('923f6b17-c27f-4b9d-9cfe-02c5d9d8aa87', 'MarketPlaceDelete', 'MARKETPLACE_DELETE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('958ebec5-9025-410c-9419-f465d23361e4', 'AgreementsUpdate', 'AGREEMENTS_UPDATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('96c86c8b-5fc4-4ddc-b7f1-76b5ecd15b43', 'AgreementsCreate', 'AGREEMENTS_CREATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('a089f5af-933d-42a7-af8e-1bbac7a49de7', 'ContactFormRead', 'CONTACTFORM_READ', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('a1f9204f-93f9-4b29-8b6f-0c0bfad18248', 'ContentPageDelete', 'CONTENTPAGE_DELETE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('a2aa0f16-d23d-41e7-9707-4c48d6957a89', 'FaqCreate', 'FAQ_CREATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('a3de3695-6543-4c18-a9e7-40ae72e4eac7', 'FaqDelete', 'FAQ_DELETE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('a65a8e14-ad49-43b7-ad15-b5d93c16dbbf', 'FaqUpdate', 'FAQ_UPDATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('a815397c-c96a-448a-87bc-be589e1edcca', 'AuthorRead', 'AUTHOR_READ', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('a8aae83e-a12c-48fb-852d-42166712c923', 'ContactFormCreate', 'CONTACTFORM_CREATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('a9009957-04df-4a64-a5c9-154c6b821c16', 'AgreementsDelete', 'AGREEMENTS_DELETE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('aa7b1d18-7e5f-42b7-9dd1-10365b9f621d', 'AuthorUpdate', 'AUTHOR_UPDATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('b07422f1-65a6-43e1-bf4f-51fb04fcc510', 'AcademyDelete', 'ACADEMY_DELETE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('b12d9779-7f81-458e-b068-86deb1f2c97a', 'SliderCreate', 'SLIDER_CREATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('b4b6ed19-8092-46ec-a12f-54e329195d5c', 'AgreementsRead', 'AGREEMENTS_READ', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('ba3e4c7f-e8c3-47e9-875a-a1e6d547a655', 'MarketPlaceRead', 'MARKETPLACE_READ', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('bc19d341-4697-4178-a044-c0caeede2808', 'AcademyCreate', 'ACADEMY_CREATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('bdc2bd03-0ce9-4365-bb0d-c5f91435413b', 'MetadataUpdate', 'METADATA_UPDATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('bfc94c53-5d96-4323-b655-9166e0a75b3e', 'MetadataRead', 'METADATA_READ', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('c228fc8d-79cf-4166-8cb2-a92b6bda328c', 'AccountDelete', 'ACCOUNT_DELETE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('c2781bd8-2804-4cef-8017-1a61788906ad', 'ListingUpdate', 'LISTING_UPDATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('c8a64e67-7202-40bd-afb6-a2b76e736364', 'AuthorCreate', 'AUTHOR_CREATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('ca079676-767a-4b88-8c95-575f638604f8', 'EventDelete', 'EVENT_DELETE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('ca8dea28-0c45-483d-ab31-872aaa356459', 'EventUpdate', 'EVENT_UPDATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('cd0f990b-c312-4f87-94ba-c758443759ed', 'DataImportUpdate', 'DATAIMPORT_UPDATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('d086bee3-5f37-4710-9cd0-1e3ab1d21894', 'SliderRead', 'SLIDER_READ', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('dac6d7c0-094e-4ae3-84f8-3251c6fda74a', 'FeedRead', 'FEED_READ', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('dce2a66d-5ac2-4ce7-b47a-663ae2d808bb', 'ListingCreate', 'LISTING_CREATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('e551b5e3-3777-453e-89ca-c79a47f91702', 'FaqRead', 'FAQ_READ', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('e57b4259-beb0-4b47-8dcc-da5f4b707806', 'ContactFormDelete', 'CONTACTFORM_DELETE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('f362b443-5b1c-4663-9263-116bcc6a3da8', 'AccountCreate', 'ACCOUNT_CREATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('adcd697e-a38b-422a-9db1-7dd84e606bec', 'RoleRead', 'ROLE_READ', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('0ccc61b1-1018-41d3-9715-2541c6ed3460', 'RoleUpdate', 'ROLE_UPDATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('09df8ce8-88de-451d-8685-264c32a96c5a', 'RoleCreate', 'ROLE_CREATE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('df504180-70a6-4b92-ae0b-eba1d10e8554', 'RoleDelete', 'ROLE_DELETE', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('d98e1b18-a2f1-438f-937a-b72a0a5c1bcd', 'DashboardRead', 'DASHBOARD_READ', '');
INSERT INTO public.claims (id, name, value, description) VALUES ('bf439e7a-f5d5-40de-a9e9-9e6e1936a44e', 'PaymentRead', 'PAYMENT_READ', '');`
