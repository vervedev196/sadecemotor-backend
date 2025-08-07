using ClassifiedAds.BackgroundJobs.Interfaces;
using ClassifiedAds.Data.Relational;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using Microsoft.EntityFrameworkCore;
using SadeceMotor.Shared.Extensions;
using OfficeOpenXml;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Interfaces;
using LicenseContext = OfficeOpenXml.LicenseContext;

namespace ClassifiedAds.BackgroundJobs.Workers.DataImportWorkers;

public class ProcessMotorcycleData(
    string fileUrl,
    IStorage storage,
    ApplicationDbContext context
)
{
    public async Task Execute()
    {
        using var client = new HttpClient();
        var response = await client.GetAsync(fileUrl);
        response.EnsureSuccessStatusCode();

        var stream = await response.Content.ReadAsStreamAsync();

        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        using var package = new ExcelPackage(stream);

        var worksheet = package.Workbook.Worksheets[0];
        int totalRows = worksheet.Dimension.Rows;
        int totalColumns = worksheet.Dimension.Columns;

        //----------------------------------------------

        var category = context.Categories.FirstOrDefault(w => w.CategoryType == CategoryType.Motorcycle);
        if (category == null)
        {
            Console.WriteLine($"{CategoryType.Motorcycle}: Missing");
            throw new Exception("Kategori Tipi Bulunamadı");
        }

        List<string> excelGroups = new();
        for (int column = 7; column <= totalColumns; column++)
        {
            var groupText = worksheet.Cells[1, column]?.GetText()?.Trim();
            if (!string.IsNullOrEmpty(groupText))
            {
                excelGroups.Add(groupText);
            }
        }

        var dbGroups = context.MetadataTypeGroups.AsNoTracking().Select(g => g.Name).ToList();
        var newGroups = excelGroups.Except(dbGroups).ToList();

        if (newGroups.Any())
        {
            throw new Exception(
                $"Yeni grup eklenemez! Dosyada eklemeye çalıştığınız gruplar: {string.Join(", ", newGroups)}");
        }

        List<string> excelForms = new();
        for (int column = 7; column <= totalColumns; column++)
        {
            var formText = worksheet.Cells[2, column]?.GetText()?.Trim();
            if (!string.IsNullOrEmpty(formText))
            {
                excelForms.Add(formText);
            }
        }

        var dbForms = context.MetadataForms.AsNoTracking().Select(f => f.Label).ToList();
        var newForms = excelForms.Except(dbForms).ToList();
        if (newForms.Any())
        {
            throw new Exception(
                $"Yeni form eklenemez. Dosyada eklemeye çalıştığınız formlar: {string.Join(", ", newForms)}");
        }

        //----------------------------------------------

        MetadataTypeGroup? groupType = null;

        Guid categoryId = category.CategoryId;

        List<string> brandNames = new();

        for (int row = 3; row <= totalRows; row++)
        {
            if (string.IsNullOrEmpty(worksheet.Cells[row, 3]?.GetText()?.Trim())) continue;
            brandNames.Add(worksheet.Cells[row, 3]?.GetText().Trim());
        }

        brandNames = brandNames.Distinct().ToList();
        var brands = context.Brands.Where(w => w.CategoryId == categoryId).AsNoTracking().ToList();

        var brandNamesNotInDb = brandNames.Except(brands.Select(s => s.Name)).ToList();
        var newBrands = brandNamesNotInDb
            .Select(s => new Brand(categoryId, s, string.Empty, null, "Bulk", s.GenerateSlug())).ToList();
        context.Brands.AddRange(newBrands);
        await context.SaveChangesAsync();

        brands = context.Brands.Where(w => w.CategoryId == categoryId).AsNoTracking().ToList();
        //----------------------------------------------
        List<string> vehicleTypeNames = new();

        for (int row = 3; row <= totalRows; row++)
        {
            if (string.IsNullOrEmpty(worksheet.Cells[row, 5]?.GetText()?.Trim())) continue;
            vehicleTypeNames.Add(worksheet.Cells[row, 5]?.GetText().Trim());
        }

        vehicleTypeNames = vehicleTypeNames.Distinct().ToList();
        var vehicleTypes = context.VehicleTypes.AsNoTracking().ToList();

        var vehicleTypesNotInDb = vehicleTypeNames.Except(vehicleTypes.Select(s => s.Name)).ToList();
        var newVehicleTypes = vehicleTypesNotInDb.Select(s => new VehicleType(s, string.Empty)).ToList();
        context.VehicleTypes.AddRange(newVehicleTypes);
        await context.SaveChangesAsync();
        vehicleTypes = context.VehicleTypes.AsNoTracking().ToList();

        //----------------------------------------------
        List<BrandModel> newBrandModels = new();
        var brandModels = context.BrandModels.Include(i => i.Brand).Where(w => w.Brand.CategoryId == categoryId)
            .ToList();
        Dictionary<string, List<string>> newBrandModelNames = new();

        var isImageUrlColumn = worksheet.Cells[2, 6]?.GetText()?.Trim() == "image-url";
        if (!isImageUrlColumn)
        {
            throw new Exception("Görsel URL sütunu bulunamadı.");
        }

        for (int row = 3; row <= totalRows; row++)
        {
            if (string.IsNullOrEmpty(worksheet.Cells[row, 3]?.GetText()?.Trim())) continue;
            if (string.IsNullOrEmpty(worksheet.Cells[row, 4]?.GetText()?.Trim())) continue;
            if (string.IsNullOrEmpty(worksheet.Cells[row, 5]?.GetText()?.Trim())) continue;
            var brandText = worksheet.Cells[row, 3]?.GetText()?.Trim();
            var modelText = worksheet.Cells[row, 4]?.GetText()?.Trim();
            var imageUrlFromExcel = worksheet.Cells[row, 6]?.GetText()?.Trim();
            var modelExist =
                brandModels.FirstOrDefault(f => f.Name == modelText && f.Brand.Name == brandText);
            var newModelExist =
                newBrandModelNames.ContainsKey(brandText) && newBrandModelNames[brandText].Contains(modelText);
            var vehicleType = vehicleTypes.FirstOrDefault(f =>
                f.Name == worksheet.Cells[row, 5]?.GetText().Trim());

            if (modelExist == null && newModelExist == false)
            {
                var imageUrl = String.Empty;
                if (!string.IsNullOrEmpty(imageUrlFromExcel))
                {
                    imageUrl = $"{StorageConstants.StorageBaseUrl}/temp/brand-model/{imageUrlFromExcel}";

                    using var httpClient = new HttpClient();
                    try
                    {
                        var imageStream = await httpClient.GetStreamAsync(imageUrl);
                        var memoryStream = new MemoryStream();
                        await imageStream.CopyToAsync(memoryStream);
                        memoryStream.Position = 0;
                        if (imageStream != null)
                        {
                            imageUrl = await storage.UploadFileAsync(
                                $"classifieds-service/brand-model/{Guid.NewGuid()}",
                                $"{modelText.GenerateSlug()}-{DateTime.UtcNow.Ticks}.webp", "image/webp", memoryStream);
                        }
                        else
                        {
                            imageUrl = string.Empty;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Resim indirilirken hata oluştu: {ex.Message}");
                    }
                }

                var brand = brands.FirstOrDefault(f => f.Name == worksheet.Cells[row, 3]?.GetText()?.Trim());

                var brandModel = new BrandModel(brand.BrandId, vehicleType.VehicleTypeId,
                    worksheet.Cells[row, 4]?.GetText().Trim(), imageUrl,
                    worksheet.Cells[row, 4]?.GetText().Trim().GenerateSlug(), "Bulk");
                newBrandModels.Add(brandModel);

                if (newBrandModelNames.ContainsKey(brandText) == false)
                {
                    newBrandModelNames.Add(brandText, [modelText]);
                }
                else
                {
                    newBrandModelNames[brandText].Add(modelText);
                }
            }
            else if (modelExist != null)
            {
                if (!string.IsNullOrEmpty(imageUrlFromExcel))
                {
                    var newImageUrl = $"{StorageConstants.StorageBaseUrl}/temp/brand-model/{imageUrlFromExcel}";

                    if (modelExist.ImageUrl != newImageUrl)
                    {
                        using var httpClient = new HttpClient();
                        try
                        {
                            var imageStream = await httpClient.GetStreamAsync(newImageUrl);
                            var memoryStream = new MemoryStream();
                            await imageStream.CopyToAsync(memoryStream);
                            memoryStream.Position = 0;

                            if (imageStream != null)
                            {
                                newImageUrl = await storage.UploadFileAsync(
                                    $"classifieds-service/brand-model/{Guid.NewGuid()}",
                                    $"{modelExist.Name.GenerateSlug()}-{DateTime.UtcNow.Ticks}.webp",
                                    "image/webp", memoryStream
                                );
                                modelExist.UpdateImageUrl(newImageUrl);
                            }
                            else
                            {
                                modelExist.UpdateImageUrl(string.Empty);
                            }

                            context.BrandModels.Update(modelExist);
                            await context.SaveChangesAsync();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Güncellenen resim indirilirken hata oluştu: {ex.Message}");
                        }
                    }
                }

                if (vehicleType == null) continue;
                if (modelExist.VehicleTypeId == vehicleType.VehicleTypeId) continue;
                modelExist.UpdateVehicleTypeId(vehicleType.VehicleTypeId, "Bulk");
                context.BrandModels.Update(modelExist);
            }
        }

        context.BrandModels.AddRange(newBrandModels);
        await context.SaveChangesAsync();

        brandModels = context.BrandModels.Where(w => w.Brand.CategoryId == categoryId).AsNoTracking().ToList();

        var metadataTypeGroups = context.MetadataTypeGroups.AsNoTracking().ToList();
        var metadataForms = context.MetadataForms.AsNoTracking().ToList();
        var metadataTypes = context.MetadataTypes.Where(w => w.CategoryId == categoryId).AsNoTracking().ToList();
        List<MetadataTypeGroup> newMetadataTypeGroups = new();
        for (int column = 7; column <= totalColumns; column++)
        {
            if (string.IsNullOrEmpty(worksheet.Cells[1, column]?.GetText()?.Trim())) continue;

            var groupName = worksheet.Cells[1, column]?.GetText()?.Trim();
            var order = column - 7;
            groupType = metadataTypeGroups.FirstOrDefault(w => w.Name == groupName);
            if (groupType == null)
            {
                newMetadataTypeGroups.Add(new MetadataTypeGroup(groupName, order, "Bulk"));
            }
        }

        context.MetadataTypeGroups.AddRange(newMetadataTypeGroups);
        await context.SaveChangesAsync();

        metadataTypeGroups = context.MetadataTypeGroups.AsNoTracking().ToList();
        List<MetadataType> newMetadataTypes = new();
        for (int column = 7; column <= totalColumns; column++)
        {
            if (string.IsNullOrEmpty(worksheet.Cells[2, column]?.GetText()?.Trim())) continue;
            var groupName = worksheet.Cells[1, column]?.GetText()?.Trim();
            groupType = metadataTypeGroups.FirstOrDefault(w => w.Name == groupName);
            var keyName = worksheet.Cells[2, column]?.GetText()?.Trim();
            var form = metadataForms.FirstOrDefault(
                w => w.Label == keyName && w.FormType == MetadataFormType.Comparison);
            var keyType = metadataTypes.FirstOrDefault(w => w.MetadataTypeId == form?.MetadataTypeId);
            if (keyType == null)
            {
                newMetadataTypes.Add(new MetadataType(Guid.NewGuid(), categoryId, groupType?.MetadataTypeGroupId,
                    keyName, null, "Bulk"));
            }
        }

        context.MetadataTypes.AddRange(newMetadataTypes);
        await context.SaveChangesAsync();
        //----------------------------------------------

        metadataTypes = context.MetadataTypes
            .Include(i => i.MetadataForms.Where(w => w.FormType == MetadataFormType.Comparison))
            .Where(w => w.CategoryId == categoryId).AsNoTracking().ToList();

        List<MetadataValue> newMetadataValues = new();
        var values = context.MetadataValues.AsNoTracking().ToList();
        for (int column = 7; column <= totalColumns; column++)
        {
            List<string> metadataValues = new();
            for (int row = 3; row <= totalRows; row++)
            {
                if (string.IsNullOrEmpty(worksheet.Cells[row, column]?.GetText()?.Trim())) continue;
                metadataValues.Add(worksheet.Cells[row, column]?.GetText().Trim());
            }

            metadataValues = metadataValues.Distinct().ToList();
            var text = worksheet.Cells[2, column]?.GetText()?.Trim();
            var metadataType = metadataTypes.Where(w => w.MetadataForms?.FirstOrDefault()?.Label == text)
                .FirstOrDefault();

            var typeValues = values.Where(w => w.MetadataTypeId == metadataType.MetadataTypeId).ToList();
            var valuesNotInDb = metadataValues.Except(typeValues.Select(s => s.Value)).ToList();
            var i = 0;
            var newValues = valuesNotInDb
                .Select(s => new MetadataValue(metadataType.MetadataTypeId, s, ++i, "Bulk")).ToList();
            newMetadataValues.AddRange(newValues);
        }

        context.MetadataValues.AddRange(newMetadataValues);
        await context.SaveChangesAsync();
        values = context.MetadataValues.AsNoTracking().ToList();

        //----------------------------------------------
        var dataMetadataTypes = new List<string>();
        for (int column = 7; column <= totalColumns; column++)
        {
            var keyName = worksheet.Cells[2, column]?.GetText()?.Trim();
            dataMetadataTypes.Add(keyName);
        }

        metadataTypes = context.MetadataTypes.Where(w => w.CategoryId == categoryId).AsNoTracking().ToList();


        foreach (var type in dataMetadataTypes)
        {
            var metadataType = metadataTypes.FirstOrDefault(w => w.Name == type);
            if (metadataType == null)
            {
                continue;
            }

            var metadataForm = context.MetadataForms.FirstOrDefault(w =>
                w.MetadataTypeId == metadataType.MetadataTypeId &&
                w.CategoryId == metadataType.CategoryId &&
                w.Label == metadataType.Name &&
                w.FormType == MetadataFormType.Comparison &&
                w.ControlType == ControlType.Dropdown);

            if (metadataForm != null) continue;

            var formType = new MetadataForm(metadataType.MetadataTypeId, metadataType.CategoryId,
                dataMetadataTypes.IndexOf(type) + 1, metadataType.Name, "Seçiniz",
                MetadataFormType.Comparison, ControlType.Dropdown, false, false, false, "Bulk");
            context.MetadataForms.Add(formType);
        }

        await context.SaveChangesAsync();
        //----------------------------------------------

        brands = context.Brands.Where(w => w.CategoryId == categoryId).AsNoTracking().ToList();
        brandModels = context.BrandModels.Include(i => i.Brand).Where(w => w.Brand.CategoryId == categoryId)
            .AsNoTracking().ToList();
        var motorcycles = context.Motorcycles.AsNoTracking().ToList();
        var newMotorcycles = new List<Motorcycle>();
        for (int row = 3; row <= totalRows; row++)
        {
            if (string.IsNullOrEmpty(worksheet.Cells[row, 3]?.GetText()?.Trim())) continue;
            if (string.IsNullOrEmpty(worksheet.Cells[row, 4]?.GetText()?.Trim())) continue;
            if (string.IsNullOrEmpty(worksheet.Cells[row, 5]?.GetText()?.Trim())) continue;

            var brandText = worksheet.Cells[row, 3]?.GetText()?.Trim();
            var brand = brands.FirstOrDefault(w => w.Name == brandText);
            if (brand == null) continue;
            var brandModelText = worksheet.Cells[row, 4]?.GetText()?.Trim();
            var brandModel = brandModels.FirstOrDefault(w => w.Name == brandModelText && w.BrandId == brand.BrandId);
            if (brandModel == null) continue;

            var motorcycle = motorcycles.FirstOrDefault(w => w.BrandModelId == brandModel.BrandModelId);
            if (motorcycle == null)
            {
                newMotorcycles.Add(new Motorcycle(brandModel.Name, brand.BrandId, brandModel.BrandModelId,
                    "Bulk",
                    $"{brand.Name.GenerateSlug()}-{brandModel.Name.GenerateSlug()}"));
            }
        }

        context.Motorcycles.AddRange(newMotorcycles);
        await context.SaveChangesAsync();

        motorcycles = context.Motorcycles.Include(i => i.MetadataTypeValues).AsNoTracking().ToList();
        var metadatavalues = context.MetadataValues.Include(i => i.MetadataType)
            .Where(w => w.MetadataType.CategoryId == categoryId).AsNoTracking().ToList();
        metadataTypes = context.MetadataTypes
            .Include(i => i.MetadataForms.Where(w => w.FormType == MetadataFormType.Comparison))
            .Where(w => w.CategoryId == categoryId).AsNoTracking().ToList();
        for (int row = 3; row <= totalRows; row++)
        {
            if (string.IsNullOrEmpty(worksheet.Cells[row, 3]?.GetText()?.Trim())) continue;
            if (string.IsNullOrEmpty(worksheet.Cells[row, 4]?.GetText()?.Trim())) continue;
            if (string.IsNullOrEmpty(worksheet.Cells[row, 5]?.GetText()?.Trim())) continue;

            var brandText = worksheet.Cells[row, 3]?.GetText()?.Trim();
            var brandModelText = worksheet.Cells[row, 4]?.GetText()?.Trim();
            var brandModel = brandModels.FirstOrDefault(w => w.Name == brandModelText && w.Brand.Name == brandText);
            if (brandModel == null)
            {
                continue;
            }

            var motorcycle = motorcycles.FirstOrDefault(w => w.BrandModelId == brandModel.BrandModelId);
            if (motorcycle == null) continue;

            var motorcycleValues = motorcycles.Where(w => w.MotorcycleId == motorcycle.MotorcycleId)
                .SelectMany(s => s.MetadataTypeValues).ToList();
            for (int column = 7; column <= totalColumns; column++)
            {
                var typeText = worksheet.Cells[2, column]?.GetText()?.Trim();
                var valueText = worksheet.Cells[row, column]?.GetText()?.Trim();
                if (valueText == null)
                {
                    continue;
                }

                var metadataType =
                    metadataTypes.FirstOrDefault(w => w.MetadataForms?.FirstOrDefault()?.Label == typeText);
                var metadatavalue = metadatavalues.FirstOrDefault(w =>
                    w.MetadataTypeId == metadataType?.MetadataTypeId && w.Value == valueText);
                if (metadatavalue == null)
                {
                    continue;
                }

                if (motorcycleValues.Any(a =>
                        a.MetadataTypeId == metadatavalue.MetadataTypeId &&
                        a.MetadataValueId == metadatavalue.MetadataValueId)) continue;

                var metadataTypeValue = motorcycleValues.FirstOrDefault(w =>
                    w.MetadataTypeId == metadatavalue.MetadataTypeId &&
                    w.MotorcycleId == motorcycle.MotorcycleId);
                if (metadataTypeValue != null)
                {
                    metadataTypeValue.Update(metadataValueId: metadatavalue.MetadataValueId, "Bulk");
                    context.MotorcycleMetadataTypeValues.Update(metadataTypeValue);
                }
                else
                {
                    context.MotorcycleMetadataTypeValues.Add(new MotorcycleMetadataTypeValue(
                        motorcycleId: motorcycle.MotorcycleId,
                        metadataTypeId: metadatavalue.MetadataTypeId,
                        metadataValueId: metadatavalue.MetadataValueId, "Bulk"));
                }
            }
        }

        await context.SaveChangesAsync();
    }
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