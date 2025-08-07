using ClassifiedAds.Data.Relational;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Controllers;

[ApiController, Route("bulk-data")]
public class BulkDataController(ApplicationDbContext context, IBus bus) : ControllerBase
{
    [HttpGet, Route("Trigger-ClassifiedAdPriceChanged")]
    public async Task<IActionResult> Get()
    {
        await bus.Publish(new ClassifiedAdPriceUpdatedEvent(NotificationType.ClassifiedAdPriceChanged,
            Guid.Parse("49e5ebbb-e80e-448a-b976-32fd696f368c"),
            Guid.Parse("a04feeed-cab8-4d6c-990f-36ac9df71702"), 5000, 4500, "TL"));
        return Ok();
    }

    [HttpPost, Route("")]
    public async Task<IActionResult> Import([FromForm] RequestObject request)
    {
        if (request.File.Length == 0)
            return BadRequest("No file uploaded.");

        using (var stream = new MemoryStream())
        {
            request.File.CopyTo(stream);
            stream.Position = 0;

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            var items = new List<BrandModel>();

            using (var package = new ExcelPackage(stream))
            {
                var worksheet = package.Workbook.Worksheets[0];
                int totalRows = worksheet.Dimension.Rows;
                int totalColumns = worksheet.Dimension.Columns;

                var category = context.Categories.FirstOrDefault(w => w.CategoryType == CategoryType.Motorcycle);
                if (category == null)
                {
                    Console.WriteLine($"{CategoryType.Motorcycle}: Missing");
                    throw new Exception("Kategori Tipi Bulunamadı");
                }

                MetadataTypeGroup? groupType = null;

                Guid categoryId = category.CategoryId;

                for (int row = 3; row <= totalRows; row++)
                {
                    bool isRowEmpty = true;
                    for (int column = 1; column <= totalColumns; column++)
                    {
                        if (!string.IsNullOrEmpty(worksheet.Cells[row, column]?.GetText()))
                        {
                            isRowEmpty = false;
                            break;
                        }
                    }

                    if (isRowEmpty)
                    {
                        continue;
                    }

                    var motorcycle = await AddBrandData(worksheet, row, categoryId);

                    for (int column = 6; column <= totalColumns; column++)
                    {
                        Console.WriteLine($"Processing row: {row}/{totalRows} colum: {column}/{totalColumns}");
                        var groupName = worksheet.Cells[1, column]?.GetText();

                        groupType = context.MetadataTypeGroups.FirstOrDefault(w => w.Name == groupName);

                        if (groupType == null)
                        {
                            groupType = new MetadataTypeGroup(groupName, 0, "Bulk");
                            context.MetadataTypeGroups.Add(groupType);
                            await context.SaveChangesAsync();
                        }

                        await ArrangeMetadata(row, column, worksheet, category, motorcycle,
                            groupType?.MetadataTypeGroupId);
                    }
                }
            }
        }

        await context.SaveChangesAsync();
        return Ok();
    }

    private async Task<Brand> AddBrand(ExcelWorksheet worksheet, int row, Guid categoryId)
    {
        var brandName = worksheet.Cells[row, 3]?.GetText();
        if (string.IsNullOrEmpty(brandName))
        {
            Console.WriteLine($"{row}: Missing");
            throw new Exception("Marka Bilgisi Bulunamadı");
        }

        var brand = context.Brands.FirstOrDefault(w => w.Name == brandName);

        if (brand == null)
        {
            brand = new Brand(categoryId, brandName, string.Empty, null,
                "Bulk", brandName.GenerateSlug());
            context.Brands.Add(brand);
            await context.SaveChangesAsync();
        }

        return brand;
    }

    private async Task<VehicleType> AddVehicleType(ExcelWorksheet worksheet, int row)
    {
        var vehicleName = worksheet.Cells[row, 5]?.GetText();
        if (string.IsNullOrEmpty(vehicleName))
        {
            Console.WriteLine($"{row}: Missing");
            throw new Exception("Araç Bilgisi Bulunamadı");
        }

        var vehicleType = context.VehicleTypes.FirstOrDefault(w => w.Name == vehicleName);
        if (vehicleType == null)
        {
            vehicleType = new VehicleType(vehicleName, String.Empty);
            context.VehicleTypes.Add(vehicleType);
            await context.SaveChangesAsync();
        }

        return vehicleType;
    }

    private async Task<BrandModel> AddBrandModel(ExcelWorksheet worksheet, int row, Brand brand,
        VehicleType vehicleType)
    {
        var brandModelName = worksheet.Cells[row, 4]?.GetText();
        if (string.IsNullOrEmpty(brandModelName))
        {
            Console.WriteLine($"{row}: Missing");
            throw new Exception("Marka Model Bilgisi Bulunamadı");
        }

        var brandModel = context.BrandModels.FirstOrDefault(w => w.Name == brandModelName);
        if (brandModel == null)
        {
            brandModel = new BrandModel(brand.BrandId, vehicleType.VehicleTypeId, brandModelName,
                String.Empty, brandModelName.GenerateSlug(), "Bulk");
            context.BrandModels.Add(brandModel);
            await context.SaveChangesAsync();
        }

        return brandModel;
    }

    private async Task<Motorcycle> AddMotorcycle(BrandModel brandModel, Brand brand)
    {
        var motorcycle = context.Motorcycles.Where((w => w.BrandModelId == brandModel.BrandModelId))
            .FirstOrDefault();
        if (motorcycle == null)
        {
            motorcycle = new Motorcycle(brandModel.Name, brandModel.BrandId, brandModel.BrandModelId, "Bulk",
                $"{brand.Name.GenerateSlug()}-{brandModel.Name.GenerateSlug()}");
            context.Motorcycles.Add(motorcycle);
            await context.SaveChangesAsync();
        }

        return motorcycle;
    }

    private async Task<Motorcycle> AddBrandData(ExcelWorksheet worksheet, int row, Guid categoryId)
    {
        var brand = await AddBrand(worksheet: worksheet, row: row, categoryId: categoryId);

        var vehicleType = await AddVehicleType(worksheet: worksheet, row);

        var brandModel = await AddBrandModel(worksheet: worksheet, row: row, brand: brand,
            vehicleType: vehicleType);

        var motorcycle = await AddMotorcycle(brandModel, brand);

        return motorcycle;
    }

    private async Task ArrangeMetadata(int row, int column, ExcelWorksheet worksheet, Category category,
        Motorcycle motorcycle, Guid? groupId, string createdBy = "Bulk")
    {
        var keyName = worksheet.Cells[2, column]?.GetText();
        var keyType = context.MetadataTypes.FirstOrDefault(w => w.Name == keyName);

        if (keyType == null)
        {
            keyType = new MetadataType(Guid.NewGuid(), category.CategoryId, groupId, keyName, null, createdBy);
            context.MetadataTypes.Add(keyType);
            await context.SaveChangesAsync();
        }

        var formType = context.MetadataForms.FirstOrDefault(w =>
            w.Label == keyName && w.MetadataTypeId == keyType.MetadataTypeId && w.CategoryId == keyType.CategoryId &&
            w.FormType == MetadataFormType.Comparison);

        if (formType == null)
        {
            formType = new MetadataForm(keyType.MetadataTypeId, keyType.CategoryId, row, keyName, "Seçiniz",
                MetadataFormType.Comparison, ControlType.Dropdown, false, false, false, createdBy);
            context.MetadataForms.Add(formType);
            await context.SaveChangesAsync();
        }

        var value = worksheet.Cells[row, column]?.GetText();
        if (value != null)
        {
            var metadataValue =
                context.MetadataValues.FirstOrDefault(w =>
                    w.MetadataTypeId == keyType.MetadataTypeId && w.Value == value);

            if (metadataValue == null)
            {
                metadataValue = new MetadataValue(keyType.MetadataTypeId, value, 0, createdBy);
                context.MetadataValues.Add(metadataValue);
                await context.SaveChangesAsync();
            }

            var motorcycleTypeValue = context.MotorcycleMetadataTypeValues.FirstOrDefault(w =>
                w.MetadataTypeId == metadataValue.MetadataTypeId &&
                w.MetadataValueId == metadataValue.MetadataValueId &&
                w.MotorcycleId == motorcycle.MotorcycleId);

            if (motorcycleTypeValue == null)
            {
                motorcycleTypeValue = new MotorcycleMetadataTypeValue(motorcycleId: motorcycle.MotorcycleId,
                    metadataTypeId: metadataValue.MetadataTypeId, metadataValueId: metadataValue.MetadataValueId, createdBy);
                context.MotorcycleMetadataTypeValues.Add(motorcycleTypeValue);
                await context.SaveChangesAsync();
            }
        }
    }
}

public class RequestObject
{
    public IFormFile File { get; set; }
}

public static class ExcelExtensions
{
    public static int? GetInt(this ExcelRangeBase cell)
    {
        var text = cell?.Text?.Trim();
        if (int.TryParse(text, out int result))
        {
            return result;
        }

        return null;
    }

    public static string? GetText(this ExcelRangeBase cell)
    {
        var text = cell?.Text?.Trim();
        if (string.IsNullOrEmpty(text) || text == "?")
        {
            return null;
        }

        return text;
    }
}