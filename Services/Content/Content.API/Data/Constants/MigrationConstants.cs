namespace Content.API.Data.Constants;

public abstract class MigrationConstants
{
    public static Guid MainPageId = Guid.Parse("82e9d514-6fc8-41a8-8d0f-ab3160768938");
    public static Guid CategoryId = Guid.Parse("f87be9c0-ef19-400e-8b66-4898b8064166");
    public static Guid CategoryBrandId = Guid.Parse("2d328a12-f27e-43fe-9573-754bf97884be");
    public static Guid CategoryBrandModelId = Guid.Parse("86ac380e-b9fa-4088-abda-ab3152571990");
    public static Guid CategoryBrandModelFilterId = Guid.Parse("880abb25-5e0e-4be7-a9de-345841353026");
    public static Guid CategoryFilterId = Guid.Parse("c7aacf04-26e1-4861-b574-9f66a8e0169a");
    public static Guid CategoryPaginationOrderId = Guid.Parse("34399ebc-d6db-4d77-b648-c41dd6f68e81");
    public static Guid ClassifiedAdDetailId = Guid.Parse("3fd0089c-05ad-406f-8dca-18c87b9b2a2c");
    public static Guid ComparisonMainPageId = Guid.Parse("144084d5-a308-4164-a242-cfe01109da62");
    public static Guid ComparisonWithTwoId = Guid.Parse("8828c167-387d-4d95-a0b6-fd9b64d4bc53");
    public static Guid ComparisonWithThreeId = Guid.Parse("35f4d87b-6b51-4765-b760-54ebcbe67816");
    public static Guid EducationMainPageId = Guid.Parse("2056e465-7dd3-4c26-bceb-e40e2572028e");
    public static Guid EducationDetailId = Guid.Parse("e5b7ce36-8a2c-407d-a1d1-6b7593b7ffed");
    public static Guid NewClassifiedAdId = Guid.Parse("1a101842-811e-4e84-b660-2550154425e2");
    public static Guid BlogMainPageId = Guid.Parse("23796e14-7e59-4b49-ab18-eaa90dc2d21c");
    public static Guid BlogCategoryId = Guid.Parse("1636e814-4e1b-4d99-9875-123703edef2d");
    public static Guid BlogDetailId = Guid.Parse("8b1d8f4d-0c2d-49b1-8748-6958e4667f3b");
    public static Guid SocialMainPageId = Guid.Parse("9ab16e57-bccf-43e8-9f60-61b645e37564");
    public static Guid SocialEventId = Guid.Parse("7e8c25f2-77d1-4675-bd8b-3ff6d0ddf8ee");
    public static Guid SocialRouteId = Guid.Parse("c7493f85-9d9c-4536-bef5-f4a064e0c7e9");
    public static Guid SocialSearchId = Guid.Parse("34e5fcb8-163b-4208-959b-9eba87ba3a8b");
    public static Guid SocialPostId = Guid.Parse("2c3bdc14-d4b4-4cc6-8d6f-8b1d075ffcd9");
    public static Guid SearchId = Guid.Parse("8b4560c5-1dd0-4a2a-bc3d-0d5e1a9618d8");
    public static Guid SpecialDayMainPageId = Guid.Parse("8c8bb5b4-35bc-472b-82d1-9e6cf530c9c6");
    public static Guid SpecialDayDetailId = Guid.Parse("80ec2206-5294-4b6f-a502-72e6578e0c28");
    public static Guid LoginId = Guid.Parse("18c2382a-eb46-4499-96ee-cf72a926e20a");
    public static Guid ContactPageId = Guid.Parse("41e28de4-aa07-41c1-8238-ab97fa23557b");
    public static Guid ContactPolicyId = Guid.Parse("2ff88cb3-5700-40b5-bda6-ad6484f70b34");
    public static Guid CorporateId = Guid.Parse("727bb341-10e1-4d91-ab0c-f37a5319c6de");
    public static Guid CorporateProfileId = Guid.Parse("b6c69a12-fbd2-4490-ad68-84d536cabd2f");
    public static Guid MarketplaceCategoryId = Guid.Parse("e79dd8e4-dc89-423d-bc55-1e37511d8e4d");
    public static Guid MarketplaceCategoryCampaignId = Guid.Parse("5ceff14b-8b98-458c-9dc8-0e170da9c7e9");

    public const string CategoryNamePlaceHolder = "{category_name}";
    public const string BrandNamePlaceHolder = "{brand_name}";
    public const string BrandModelNamePlaceHolder = "{brand_model_name}";
    public const string FilterPlaceHolder = "{filter_name}={filter_value}";
    public const string ClassifiedAdPlaceHolder = "{classified_ad_name}";
    public const string ClassifiedAdIdPlaceHolder = "{classified_ad_id}";
    public const string ProductOnePlaceHolder = "{product_one}";
    public const string ProductTwoPlaceHolder = "{product_two}";
    public const string ProductThreePlaceHolder = "{product_three}";
    public const string EducationNamePlaceHolder = "{education_name}";
    public const string BlogNamePlaceHolder = "{blog_name}";
    public const string EvetNamePlaceHolder = "{event_name}";
    public const string MotorcycleRoutesPlaceHolder = "{routes_name}";
    public const string SearchTermPlaceHolder = "{search_term_name}";
    public const string PostNamePlaceHolder = "{post_name}";
    public const string SpecialDayPlaceHolder = "{special_day}";
    public const string CorporatePageTypePlaceHolder = "{corporate_page_type}";

    public const string LongDescription =
        "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Integer sit amet feugiat erat, in volutpat sem. Nam accumsan ante fringilla ipsum mattis placerat. Aliquam erat volutpat. Curabitur volutpat mi nibh, vel facilisis augue pellentesque ut. Suspendisse volutpat nec leo id cursus. Nam eget elit sit amet tortor semper congue. Morbi sit amet lacus ante. Nam ullamcorper maximus tellus eu rhoncus. Sed venenatis suscipit elementum.\\\\n\\\\nAenean bibendum, risus ac finibus efficitur, diam dui placerat leo,";
}