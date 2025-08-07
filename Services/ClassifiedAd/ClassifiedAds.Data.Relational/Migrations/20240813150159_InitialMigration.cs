using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClassifiedAds.Data.Relational.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence<int>(
                name: "ClassifiedAdNumbers",
                startValue: 1000000000L);

            migrationBuilder.CreateTable(
                name: "accelerate_packages",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: false),
                    features = table.Column<string>(type: "jsonb", nullable: false),
                    accelerate_place = table.Column<string>(type: "text", nullable: false),
                    is_popular = table.Column<bool>(type: "boolean", nullable: false),
                    Required = table.Column<bool>(type: "boolean", nullable: false),
                    order = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    modified_by = table.Column<string>(type: "text", nullable: true),
                    modified_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_by = table.Column<string>(type: "text", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_accelerate_packages", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "categories",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    parent_category_id = table.Column<Guid>(type: "uuid", nullable: true),
                    name = table.Column<string>(type: "text", nullable: false),
                    image_url = table.Column<string>(type: "text", nullable: true),
                    big_cover_photo = table.Column<bool>(type: "boolean", nullable: true),
                    category_type = table.Column<string>(type: "text", nullable: false),
                    order = table.Column<int>(type: "integer", nullable: false),
                    slug = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    modified_by = table.Column<string>(type: "text", nullable: true),
                    modified_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_by = table.Column<string>(type: "text", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categories", x => x.id);
                    table.ForeignKey(
                        name: "FK_categories_categories_parent_category_id",
                        column: x => x.parent_category_id,
                        principalTable: "categories",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "cities",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    slug = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cities", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "classified_ad_filters",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    filter_type = table.Column<string>(type: "text", nullable: false),
                    ImageUrl = table.Column<string>(type: "text", nullable: false),
                    title = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: false),
                    query = table.Column<string>(type: "text", nullable: false),
                    Order = table.Column<int>(type: "integer", nullable: false),
                    CreatedUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    ModifiedUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<string>(type: "text", nullable: true),
                    DeletedUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_classified_ad_filters", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "conversation_complains",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    complainer_id = table.Column<Guid>(type: "uuid", nullable: false),
                    conversation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reason = table.Column<string>(type: "text", nullable: false),
                    complained_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_conversation_complains", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "favorite_classified_ad_lists",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    sms_notification = table.Column<bool>(type: "boolean", nullable: false),
                    email_notification = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    modified_by = table.Column<string>(type: "text", nullable: true),
                    modified_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<string>(type: "text", nullable: true),
                    DeletedUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_favorite_classified_ad_lists", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "metadata_type_group",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    modified_by = table.Column<string>(type: "text", nullable: true),
                    modified_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_by = table.Column<string>(type: "text", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_metadata_type_group", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "vehicle_types",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    image_url = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_vehicle_types", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "accelerate_package_prices",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    type_id = table.Column<Guid>(type: "uuid", nullable: false),
                    category_id = table.Column<Guid>(type: "uuid", nullable: false),
                    monthly_price_amount = table.Column<decimal>(type: "numeric", nullable: false),
                    monthly_price_currency = table.Column<string>(type: "text", nullable: false),
                    weekly_price_amount = table.Column<decimal>(type: "numeric", nullable: false),
                    weekly_price_currency = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    modified_by = table.Column<string>(type: "text", nullable: true),
                    modified_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_by = table.Column<string>(type: "text", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_accelerate_package_prices", x => x.id);
                    table.ForeignKey(
                        name: "FK_accelerate_package_prices_accelerate_packages_type_id",
                        column: x => x.type_id,
                        principalTable: "accelerate_packages",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "brands",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    category_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    image_url = table.Column<string>(type: "text", nullable: false),
                    FeaturedOrder = table.Column<int>(type: "integer", nullable: true),
                    slug = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    modified_by = table.Column<string>(type: "text", nullable: true),
                    modified_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_by = table.Column<string>(type: "text", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_brands", x => x.id);
                    table.ForeignKey(
                        name: "FK_brands_categories_category_id",
                        column: x => x.category_id,
                        principalTable: "categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "towns",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    city_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    slug = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_towns", x => x.id);
                    table.ForeignKey(
                        name: "FK_towns_cities_city_id",
                        column: x => x.city_id,
                        principalTable: "cities",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "metadata_types",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    category_id = table.Column<Guid>(type: "uuid", nullable: false),
                    group_id = table.Column<Guid>(type: "uuid", nullable: true),
                    name = table.Column<string>(type: "text", nullable: false),
                    suffix = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    modified_by = table.Column<string>(type: "text", nullable: true),
                    modified_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_by = table.Column<string>(type: "text", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_metadata_types", x => x.id);
                    table.ForeignKey(
                        name: "FK_metadata_types_categories_category_id",
                        column: x => x.category_id,
                        principalTable: "categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_metadata_types_metadata_type_group_group_id",
                        column: x => x.group_id,
                        principalTable: "metadata_type_group",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "brand_models",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    brand_id = table.Column<Guid>(type: "uuid", nullable: false),
                    vehicle_type_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    image_url = table.Column<string>(type: "text", nullable: false),
                    slug = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    modified_by = table.Column<string>(type: "text", nullable: true),
                    modified_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_by = table.Column<string>(type: "text", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_brand_models", x => x.id);
                    table.ForeignKey(
                        name: "FK_brand_models_brands_brand_id",
                        column: x => x.brand_id,
                        principalTable: "brands",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_brand_models_vehicle_types_vehicle_type_id",
                        column: x => x.vehicle_type_id,
                        principalTable: "vehicle_types",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "metadata_forms",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    metadata_type_id = table.Column<Guid>(type: "uuid", nullable: false),
                    category_id = table.Column<Guid>(type: "uuid", nullable: false),
                    form_type = table.Column<string>(type: "text", nullable: false),
                    control_type = table.Column<string>(type: "text", nullable: false),
                    order = table.Column<int>(type: "integer", nullable: false),
                    label = table.Column<string>(type: "text", nullable: false),
                    mask = table.Column<string>(type: "text", nullable: true),
                    mask_type = table.Column<string>(type: "text", nullable: false),
                    placeholder = table.Column<string>(type: "text", nullable: false),
                    multiple_selection = table.Column<bool>(type: "boolean", nullable: false),
                    required = table.Column<bool>(type: "boolean", nullable: false),
                    filterable = table.Column<bool>(type: "boolean", nullable: false),
                    validation_rules = table.Column<string>(type: "jsonb", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    modified_by = table.Column<string>(type: "text", nullable: true),
                    modified_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_by = table.Column<string>(type: "text", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_metadata_forms", x => x.id);
                    table.ForeignKey(
                        name: "FK_metadata_forms_categories_category_id",
                        column: x => x.category_id,
                        principalTable: "categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_metadata_forms_metadata_types_metadata_type_id",
                        column: x => x.metadata_type_id,
                        principalTable: "metadata_types",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "metadata_type_configs",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    constant_type = table.Column<string>(type: "text", nullable: false),
                    metadata_type_id = table.Column<Guid>(type: "uuid", nullable: false),
                    show_in_list = table.Column<bool>(type: "boolean", nullable: false),
                    order = table.Column<int>(type: "integer", nullable: false),
                    CreatedUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    ModifiedUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<string>(type: "text", nullable: true),
                    DeletedUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_metadata_type_configs", x => x.id);
                    table.ForeignKey(
                        name: "FK_metadata_type_configs_metadata_types_metadata_type_id",
                        column: x => x.metadata_type_id,
                        principalTable: "metadata_types",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "metadata_values",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    metadata_type_id = table.Column<Guid>(type: "uuid", nullable: false),
                    value = table.Column<string>(type: "text", nullable: false),
                    order = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    modified_by = table.Column<string>(type: "text", nullable: true),
                    modified_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_by = table.Column<string>(type: "text", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_metadata_values", x => x.id);
                    table.ForeignKey(
                        name: "FK_metadata_values_metadata_types_metadata_type_id",
                        column: x => x.metadata_type_id,
                        principalTable: "metadata_types",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "classified_ads",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    brand_id = table.Column<Guid>(type: "uuid", nullable: true),
                    brand_model_id = table.Column<Guid>(type: "uuid", nullable: true),
                    customer_id = table.Column<Guid>(type: "uuid", nullable: false),
                    category_id = table.Column<Guid>(type: "uuid", nullable: false),
                    city_id = table.Column<Guid>(type: "uuid", nullable: true),
                    town_id = table.Column<Guid>(type: "uuid", nullable: true),
                    classified_ad_number = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "nextval('\"ClassifiedAdNumbers\"')"),
                    impression_count = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    slug = table.Column<string>(type: "text", nullable: false),
                    title = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    amount = table.Column<decimal>(type: "numeric", nullable: false),
                    currency = table.Column<string>(type: "text", nullable: false),
                    communication_preference = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false),
                    approved_by = table.Column<string>(type: "text", nullable: true),
                    approved_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    publication_end_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    reason = table.Column<string>(type: "text", nullable: true),
                    price_history = table.Column<string>(type: "jsonb", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    modified_by = table.Column<string>(type: "text", nullable: true),
                    modified_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_by = table.Column<string>(type: "text", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_classified_ads", x => x.id);
                    table.ForeignKey(
                        name: "FK_classified_ads_brand_models_brand_model_id",
                        column: x => x.brand_model_id,
                        principalTable: "brand_models",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_classified_ads_brands_brand_id",
                        column: x => x.brand_id,
                        principalTable: "brands",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_classified_ads_categories_category_id",
                        column: x => x.category_id,
                        principalTable: "categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_classified_ads_cities_city_id",
                        column: x => x.city_id,
                        principalTable: "cities",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_classified_ads_towns_town_id",
                        column: x => x.town_id,
                        principalTable: "towns",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "motorcycles",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    brand_id = table.Column<Guid>(type: "uuid", nullable: false),
                    brand_model_id = table.Column<Guid>(type: "uuid", nullable: false),
                    slug = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    modified_by = table.Column<string>(type: "text", nullable: true),
                    modified_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_by = table.Column<string>(type: "text", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_motorcycles", x => x.id);
                    table.ForeignKey(
                        name: "FK_motorcycles_brand_models_brand_model_id",
                        column: x => x.brand_model_id,
                        principalTable: "brand_models",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_motorcycles_brands_brand_id",
                        column: x => x.brand_id,
                        principalTable: "brands",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "classified_ad_accelerate_packages",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    classified_ad_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accelerate_package_price_id = table.Column<Guid>(type: "uuid", nullable: false),
                    payment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    price_amount = table.Column<decimal>(type: "numeric", nullable: false),
                    price_currency = table.Column<string>(type: "text", nullable: false),
                    accelerate_place = table.Column<string>(type: "text", nullable: false),
                    start_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    end_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    period = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    modified_by = table.Column<string>(type: "text", nullable: true),
                    modified_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<string>(type: "text", nullable: true),
                    DeletedUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_classified_ad_accelerate_packages", x => x.id);
                    table.ForeignKey(
                        name: "FK_classified_ad_accelerate_packages_accelerate_package_prices~",
                        column: x => x.accelerate_package_price_id,
                        principalTable: "accelerate_package_prices",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_classified_ad_accelerate_packages_classified_ads_classified~",
                        column: x => x.classified_ad_id,
                        principalTable: "classified_ads",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "classified_ad_complaints",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    classified_ad_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ReasonTypeId = table.Column<int>(type: "integer", nullable: false),
                    reason = table.Column<string>(type: "text", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    modified_by = table.Column<string>(type: "text", nullable: true),
                    modified_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<string>(type: "text", nullable: true),
                    DeletedUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_classified_ad_complaints", x => x.id);
                    table.ForeignKey(
                        name: "FK_classified_ad_complaints_classified_ads_classified_ad_id",
                        column: x => x.classified_ad_id,
                        principalTable: "classified_ads",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "classified_ad_medias",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    classified_ad_id = table.Column<Guid>(type: "uuid", nullable: false),
                    IsCover = table.Column<bool>(type: "boolean", nullable: false),
                    Order = table.Column<int>(type: "integer", nullable: false),
                    url = table.Column<string>(type: "text", nullable: false),
                    type = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    modified_by = table.Column<string>(type: "text", nullable: true),
                    modified_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<string>(type: "text", nullable: true),
                    DeletedUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_classified_ad_medias", x => x.id);
                    table.ForeignKey(
                        name: "FK_classified_ad_medias_classified_ads_classified_ad_id",
                        column: x => x.classified_ad_id,
                        principalTable: "classified_ads",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "conversations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    classified_ad_id = table.Column<Guid>(type: "uuid", nullable: false),
                    classified_ad_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    from_id = table.Column<Guid>(type: "uuid", nullable: false),
                    deleted_for_account_ids = table.Column<string>(type: "jsonb", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    modified_by = table.Column<string>(type: "text", nullable: true),
                    modified_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<string>(type: "text", nullable: true),
                    DeletedUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_conversations", x => x.id);
                    table.ForeignKey(
                        name: "FK_conversations_classified_ads_classified_ad_id",
                        column: x => x.classified_ad_id,
                        principalTable: "classified_ads",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "favorite_classified_ads",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    list_id = table.Column<Guid>(type: "uuid", nullable: false),
                    classified_ad_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    modified_by = table.Column<string>(type: "text", nullable: true),
                    modified_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<string>(type: "text", nullable: true),
                    DeletedUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_favorite_classified_ads", x => x.id);
                    table.ForeignKey(
                        name: "FK_favorite_classified_ads_classified_ads_classified_ad_id",
                        column: x => x.classified_ad_id,
                        principalTable: "classified_ads",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_favorite_classified_ads_favorite_classified_ad_lists_list_id",
                        column: x => x.list_id,
                        principalTable: "favorite_classified_ad_lists",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "metadata",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    classified_ad_id = table.Column<Guid>(type: "uuid", nullable: false),
                    type_id = table.Column<Guid>(type: "uuid", nullable: true),
                    value_id = table.Column<Guid>(type: "uuid", nullable: true),
                    Text = table.Column<string>(type: "text", nullable: true),
                    form_type = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    modified_by = table.Column<string>(type: "text", nullable: true),
                    modified_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_by = table.Column<string>(type: "text", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_metadata", x => x.id);
                    table.ForeignKey(
                        name: "FK_metadata_classified_ads_classified_ad_id",
                        column: x => x.classified_ad_id,
                        principalTable: "classified_ads",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_metadata_metadata_types_type_id",
                        column: x => x.type_id,
                        principalTable: "metadata_types",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_metadata_metadata_values_value_id",
                        column: x => x.value_id,
                        principalTable: "metadata_values",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "motorcycle_comparisons",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    motorcycle_one_id = table.Column<Guid>(type: "uuid", nullable: false),
                    motorcycle_two_id = table.Column<Guid>(type: "uuid", nullable: false),
                    motorcycle_three_id = table.Column<Guid>(type: "uuid", nullable: true),
                    motorcycle_four_id = table.Column<Guid>(type: "uuid", nullable: true),
                    motorcycle_one_rate_id = table.Column<int>(type: "integer", nullable: false),
                    comparison_two_rate_id = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    modified_by = table.Column<string>(type: "text", nullable: true),
                    modified_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_by = table.Column<string>(type: "text", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_motorcycle_comparisons", x => x.id);
                    table.ForeignKey(
                        name: "FK_motorcycle_comparisons_motorcycles_motorcycle_four_id",
                        column: x => x.motorcycle_four_id,
                        principalTable: "motorcycles",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_motorcycle_comparisons_motorcycles_motorcycle_one_id",
                        column: x => x.motorcycle_one_id,
                        principalTable: "motorcycles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_motorcycle_comparisons_motorcycles_motorcycle_three_id",
                        column: x => x.motorcycle_three_id,
                        principalTable: "motorcycles",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_motorcycle_comparisons_motorcycles_motorcycle_two_id",
                        column: x => x.motorcycle_two_id,
                        principalTable: "motorcycles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "motorcycle_editor_reviews",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    motorcycle_id = table.Column<Guid>(type: "uuid", nullable: false),
                    editor_fullname = table.Column<string>(type: "text", nullable: false),
                    review_text = table.Column<string>(type: "text", nullable: false),
                    rate = table.Column<double>(type: "double precision", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    modified_by = table.Column<string>(type: "text", nullable: true),
                    modified_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_by = table.Column<string>(type: "text", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_motorcycle_editor_reviews", x => x.id);
                    table.ForeignKey(
                        name: "FK_motorcycle_editor_reviews_motorcycles_motorcycle_id",
                        column: x => x.motorcycle_id,
                        principalTable: "motorcycles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "motorcycle_metadata_type_values",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    motorcycle_id = table.Column<Guid>(type: "uuid", nullable: false),
                    metadata_type_id = table.Column<Guid>(type: "uuid", nullable: false),
                    metadata_value_id = table.Column<Guid>(type: "uuid", nullable: true),
                    metadata_value_text = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    modified_by = table.Column<string>(type: "text", nullable: true),
                    modified_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_by = table.Column<string>(type: "text", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_motorcycle_metadata_type_values", x => x.id);
                    table.ForeignKey(
                        name: "FK_motorcycle_metadata_type_values_metadata_types_metadata_typ~",
                        column: x => x.metadata_type_id,
                        principalTable: "metadata_types",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_motorcycle_metadata_type_values_metadata_values_metadata_va~",
                        column: x => x.metadata_value_id,
                        principalTable: "metadata_values",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_motorcycle_metadata_type_values_motorcycles_motorcycle_id",
                        column: x => x.motorcycle_id,
                        principalTable: "motorcycles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "messages",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    conversation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    sender_id = table.Column<Guid>(type: "uuid", nullable: false),
                    body = table.Column<string>(type: "text", nullable: false),
                    has_read = table.Column<bool>(type: "boolean", nullable: false),
                    deleted_for_account_ids = table.Column<string>(type: "jsonb", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    modified_by = table.Column<string>(type: "text", nullable: true),
                    modified_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<string>(type: "text", nullable: true),
                    DeletedUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_messages", x => x.id);
                    table.ForeignKey(
                        name: "FK_messages_conversations_conversation_id",
                        column: x => x.conversation_id,
                        principalTable: "conversations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "motorcycle_comparison_ratings",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    motorcycle_comparison_id = table.Column<Guid>(type: "uuid", nullable: false),
                    motorcycle_id = table.Column<Guid>(type: "uuid", nullable: false),
                    account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    rate = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "text", nullable: true),
                    modified_by = table.Column<string>(type: "text", nullable: true),
                    modified_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_by = table.Column<string>(type: "text", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_motorcycle_comparison_ratings", x => x.id);
                    table.ForeignKey(
                        name: "FK_motorcycle_comparison_ratings_motorcycle_comparisons_motorc~",
                        column: x => x.motorcycle_comparison_id,
                        principalTable: "motorcycle_comparisons",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "cities",
                columns: new[] { "id", "name", "slug" },
                values: new object[] { new Guid("7345a1d6-f3be-4e3a-bab0-40599b78f2eb"), "İstanbul", "istanbul" });

            migrationBuilder.CreateIndex(
                name: "IX_accelerate_package_prices_type_id",
                table: "accelerate_package_prices",
                column: "type_id");

            migrationBuilder.CreateIndex(
                name: "IX_brand_models_brand_id",
                table: "brand_models",
                column: "brand_id");

            migrationBuilder.CreateIndex(
                name: "IX_brand_models_vehicle_type_id",
                table: "brand_models",
                column: "vehicle_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_brands_category_id",
                table: "brands",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "IX_categories_parent_category_id",
                table: "categories",
                column: "parent_category_id");

            migrationBuilder.CreateIndex(
                name: "IX_classified_ad_accelerate_packages_accelerate_package_price_~",
                table: "classified_ad_accelerate_packages",
                column: "accelerate_package_price_id");

            migrationBuilder.CreateIndex(
                name: "IX_classified_ad_accelerate_packages_classified_ad_id",
                table: "classified_ad_accelerate_packages",
                column: "classified_ad_id");

            migrationBuilder.CreateIndex(
                name: "IX_classified_ad_complaints_classified_ad_id",
                table: "classified_ad_complaints",
                column: "classified_ad_id");

            migrationBuilder.CreateIndex(
                name: "IX_classified_ad_medias_classified_ad_id",
                table: "classified_ad_medias",
                column: "classified_ad_id");

            migrationBuilder.CreateIndex(
                name: "IX_classified_ads_brand_id",
                table: "classified_ads",
                column: "brand_id");

            migrationBuilder.CreateIndex(
                name: "IX_classified_ads_brand_model_id",
                table: "classified_ads",
                column: "brand_model_id");

            migrationBuilder.CreateIndex(
                name: "IX_classified_ads_category_id",
                table: "classified_ads",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "IX_classified_ads_city_id",
                table: "classified_ads",
                column: "city_id");

            migrationBuilder.CreateIndex(
                name: "IX_classified_ads_town_id",
                table: "classified_ads",
                column: "town_id");

            migrationBuilder.CreateIndex(
                name: "IX_conversations_classified_ad_id",
                table: "conversations",
                column: "classified_ad_id");

            migrationBuilder.CreateIndex(
                name: "IX_favorite_classified_ads_classified_ad_id",
                table: "favorite_classified_ads",
                column: "classified_ad_id");

            migrationBuilder.CreateIndex(
                name: "IX_favorite_classified_ads_list_id",
                table: "favorite_classified_ads",
                column: "list_id");

            migrationBuilder.CreateIndex(
                name: "IX_messages_conversation_id",
                table: "messages",
                column: "conversation_id");

            migrationBuilder.CreateIndex(
                name: "IX_metadata_classified_ad_id",
                table: "metadata",
                column: "classified_ad_id");

            migrationBuilder.CreateIndex(
                name: "IX_metadata_type_id",
                table: "metadata",
                column: "type_id");

            migrationBuilder.CreateIndex(
                name: "IX_metadata_value_id",
                table: "metadata",
                column: "value_id");

            migrationBuilder.CreateIndex(
                name: "IX_metadata_forms_category_id",
                table: "metadata_forms",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "IX_metadata_forms_metadata_type_id",
                table: "metadata_forms",
                column: "metadata_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_metadata_type_configs_metadata_type_id",
                table: "metadata_type_configs",
                column: "metadata_type_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_metadata_types_category_id",
                table: "metadata_types",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "IX_metadata_types_group_id",
                table: "metadata_types",
                column: "group_id");

            migrationBuilder.CreateIndex(
                name: "IX_metadata_values_metadata_type_id",
                table: "metadata_values",
                column: "metadata_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_motorcycle_comparison_ratings_motorcycle_comparison_id",
                table: "motorcycle_comparison_ratings",
                column: "motorcycle_comparison_id");

            migrationBuilder.CreateIndex(
                name: "IX_motorcycle_comparisons_motorcycle_four_id",
                table: "motorcycle_comparisons",
                column: "motorcycle_four_id");

            migrationBuilder.CreateIndex(
                name: "IX_motorcycle_comparisons_motorcycle_one_id",
                table: "motorcycle_comparisons",
                column: "motorcycle_one_id");

            migrationBuilder.CreateIndex(
                name: "IX_motorcycle_comparisons_motorcycle_three_id",
                table: "motorcycle_comparisons",
                column: "motorcycle_three_id");

            migrationBuilder.CreateIndex(
                name: "IX_motorcycle_comparisons_motorcycle_two_id",
                table: "motorcycle_comparisons",
                column: "motorcycle_two_id");

            migrationBuilder.CreateIndex(
                name: "IX_motorcycle_editor_reviews_motorcycle_id",
                table: "motorcycle_editor_reviews",
                column: "motorcycle_id");

            migrationBuilder.CreateIndex(
                name: "IX_motorcycle_metadata_type_values_metadata_type_id",
                table: "motorcycle_metadata_type_values",
                column: "metadata_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_motorcycle_metadata_type_values_metadata_value_id",
                table: "motorcycle_metadata_type_values",
                column: "metadata_value_id");

            migrationBuilder.CreateIndex(
                name: "IX_motorcycle_metadata_type_values_motorcycle_id",
                table: "motorcycle_metadata_type_values",
                column: "motorcycle_id");

            migrationBuilder.CreateIndex(
                name: "IX_motorcycles_brand_id",
                table: "motorcycles",
                column: "brand_id");

            migrationBuilder.CreateIndex(
                name: "IX_motorcycles_brand_model_id",
                table: "motorcycles",
                column: "brand_model_id");

            migrationBuilder.CreateIndex(
                name: "IX_towns_city_id",
                table: "towns",
                column: "city_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "classified_ad_accelerate_packages");

            migrationBuilder.DropTable(
                name: "classified_ad_complaints");

            migrationBuilder.DropTable(
                name: "classified_ad_filters");

            migrationBuilder.DropTable(
                name: "classified_ad_medias");

            migrationBuilder.DropTable(
                name: "conversation_complains");

            migrationBuilder.DropTable(
                name: "favorite_classified_ads");

            migrationBuilder.DropTable(
                name: "messages");

            migrationBuilder.DropTable(
                name: "metadata");

            migrationBuilder.DropTable(
                name: "metadata_forms");

            migrationBuilder.DropTable(
                name: "metadata_type_configs");

            migrationBuilder.DropTable(
                name: "motorcycle_comparison_ratings");

            migrationBuilder.DropTable(
                name: "motorcycle_editor_reviews");

            migrationBuilder.DropTable(
                name: "motorcycle_metadata_type_values");

            migrationBuilder.DropTable(
                name: "accelerate_package_prices");

            migrationBuilder.DropTable(
                name: "favorite_classified_ad_lists");

            migrationBuilder.DropTable(
                name: "conversations");

            migrationBuilder.DropTable(
                name: "motorcycle_comparisons");

            migrationBuilder.DropTable(
                name: "metadata_values");

            migrationBuilder.DropTable(
                name: "accelerate_packages");

            migrationBuilder.DropTable(
                name: "classified_ads");

            migrationBuilder.DropTable(
                name: "motorcycles");

            migrationBuilder.DropTable(
                name: "metadata_types");

            migrationBuilder.DropTable(
                name: "towns");

            migrationBuilder.DropTable(
                name: "brand_models");

            migrationBuilder.DropTable(
                name: "metadata_type_group");

            migrationBuilder.DropTable(
                name: "cities");

            migrationBuilder.DropTable(
                name: "brands");

            migrationBuilder.DropTable(
                name: "vehicle_types");

            migrationBuilder.DropTable(
                name: "categories");

            migrationBuilder.DropSequence(
                name: "ClassifiedAdNumbers");
        }
    }
}
