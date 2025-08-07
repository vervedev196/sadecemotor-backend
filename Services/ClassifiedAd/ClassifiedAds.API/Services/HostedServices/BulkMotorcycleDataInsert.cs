using Microsoft.EntityFrameworkCore;
using ClassifiedAds.Data.Relational;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using OfficeOpenXml;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Services.HostedServices;

public class BulkMotorcycleDataInsert(IServiceProvider serviceProvider) : BackgroundService
{
    ApplicationDbContext context;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using (var scope = serviceProvider.CreateScope())
        {
            context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var file = File.OpenRead("Data.xlsx");
            using (var stream = new MemoryStream())
            {
                file.CopyTo(stream);
                stream.Position = 0;

                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using (var package = new ExcelPackage(stream))
                {
                    var worksheet = package.Workbook.Worksheets[0];
                    int totalRows = worksheet.Dimension.Rows - 2;
                    int totalColumns = worksheet.Dimension.Columns;

                    var category = context.Categories.FirstOrDefault(w => w.CategoryType == CategoryType.Motorcycle);
                    if (category == null)
                    {
                        Console.WriteLine($"{CategoryType.Motorcycle}: Missing");
                        throw new Exception("Kategori Tipi Bulunamadı");
                    }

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
                    await context.SaveChangesAsync(stoppingToken);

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
                    await context.SaveChangesAsync(stoppingToken);
                    vehicleTypes = context.VehicleTypes.AsNoTracking().ToList();

                    //----------------------------------------------
                    List<BrandModel> newBrandModels = new();
                    var brandModels = context.BrandModels.Include(i => i.Brand).Where(w => w.Brand.CategoryId == categoryId).AsNoTracking().ToList();
                    Dictionary<string, List<string>> newBrandModelNames = new();
                    for (int row = 3; row <= totalRows; row++)
                    {
                        if (string.IsNullOrEmpty(worksheet.Cells[row, 3]?.GetText()?.Trim())) continue;
                        if (string.IsNullOrEmpty(worksheet.Cells[row, 4]?.GetText()?.Trim())) continue;
                        if (string.IsNullOrEmpty(worksheet.Cells[row, 5]?.GetText()?.Trim())) continue;
                        var brandText = worksheet.Cells[row, 3]?.GetText()?.Trim();
                        var modelText = worksheet.Cells[row, 4]?.GetText()?.Trim();
                        var modelExist =
                            brandModels.FirstOrDefault(f => f.Name == modelText && f.Brand.Name == brandText); 
                        var newModelExist =
                            newBrandModelNames.ContainsKey(brandText) && newBrandModelNames[brandText].Contains(modelText);

                        if (modelExist == null && newModelExist == false)
                        {
                            var brand = brands.FirstOrDefault(f => f.Name == worksheet.Cells[row, 3]?.GetText()?.Trim());
                            var vehicleType = vehicleTypes.FirstOrDefault(f =>
                                f.Name == worksheet.Cells[row, 5]?.GetText().Trim());
                            var brandModel = new BrandModel(brand.BrandId, vehicleType.VehicleTypeId,
                                worksheet.Cells[row, 4]?.GetText().Trim(), string.Empty,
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
                    }
                    context.BrandModels.AddRange(newBrandModels);
                    await context.SaveChangesAsync(stoppingToken);

                    brandModels = context.BrandModels.Where(w => w.Brand.CategoryId == categoryId).AsNoTracking().ToList();

                    var metadataTypeGroups = context.MetadataTypeGroups.AsNoTracking().ToList();
                    var metadataTypes = context.MetadataTypes.Where(w => w.CategoryId == categoryId).AsNoTracking().ToList();
                    List<MetadataTypeGroup> newMetadataTypeGroups = new();
                    for (int column = 6; column <= totalColumns; column++)
                    {
                        if (string.IsNullOrEmpty(worksheet.Cells[1, column]?.GetText()?.Trim())) continue;
                        
                        var groupName = worksheet.Cells[1, column]?.GetText()?.Trim();
                        groupType = metadataTypeGroups.FirstOrDefault(w => w.Name == groupName);
                        if (groupType == null)
                        {
                            newMetadataTypeGroups.Add(new MetadataTypeGroup(groupName, 0, "Bulk"));
                        }
                    }
                    context.MetadataTypeGroups.AddRange(newMetadataTypeGroups);
                    await context.SaveChangesAsync(stoppingToken);
                    
                    metadataTypeGroups = context.MetadataTypeGroups.AsNoTracking().ToList();
                    
                    List<MetadataType> newMetadataTypes = new();
                    for (int column = 6; column <= totalColumns; column++)
                    {
                        if (string.IsNullOrEmpty(worksheet.Cells[2, column]?.GetText()?.Trim())) continue;
                        var groupName = worksheet.Cells[1, column]?.GetText()?.Trim();
                        groupType = metadataTypeGroups.FirstOrDefault(w => w.Name == groupName);
                        var keyName = worksheet.Cells[2, column]?.GetText()?.Trim();
                        var keyType = metadataTypes.FirstOrDefault(w => w.Name == keyName);
                        if (keyType == null)
                        {
                            newMetadataTypes.Add(new MetadataType(Guid.NewGuid(), categoryId, groupType?.MetadataTypeGroupId, keyName, null, "Bulk"));
                        }
                    }
                    context.MetadataTypes.AddRange(newMetadataTypes);
                    await context.SaveChangesAsync(stoppingToken);
                    metadataTypes = context.MetadataTypes.Where(w => w.CategoryId == categoryId).AsNoTracking().ToList();
                    //----------------------------------------------
                    
                    
                    List<MetadataValue> newMetadataValues = new();
                    var values = context.MetadataValues.AsNoTracking().ToList();
                    for (int column = 6; column <= totalColumns; column++)
                    {
                        List<string> metadataValues = new();
                        for (int row = 3; row <= totalRows; row++)
                        {
                            if (string.IsNullOrEmpty(worksheet.Cells[row, column]?.GetText()?.Trim())) continue;
                            metadataValues.Add(worksheet.Cells[row, column]?.GetText().Trim());
                        }
                        metadataValues = metadataValues.Distinct().ToList();
                        var metadataType = metadataTypes.FirstOrDefault(w => w.Name == worksheet.Cells[2, column]?.GetText()?.Trim());
                        var typeValues = values.Where(w => w.MetadataTypeId == metadataType.MetadataTypeId).ToList();
                        var valuesNotInDb = metadataValues.Except(typeValues.Select(s => s.Value)).ToList();
                        var i = 0;
                        var newValues = valuesNotInDb.Select(s => new MetadataValue(metadataType.MetadataTypeId, s, ++i, "Bulk")).ToList();
                        newMetadataValues.AddRange(newValues);
                    }
                    context.MetadataValues.AddRange(newMetadataValues);
                    await context.SaveChangesAsync(stoppingToken);
                    values = context.MetadataValues.AsNoTracking().ToList();
                    
                    //----------------------------------------------
                    var dataMetadataTypes = new List<string>();
                    for (int column = 6; column <= totalColumns; column++)
                    {
                        var keyName = worksheet.Cells[2, column]?.GetText()?.Trim();
                        dataMetadataTypes.Add(keyName);
                    }

                    metadataTypes = context.MetadataTypes.Where(w => w.CategoryId == categoryId).AsNoTracking().ToList();
                    foreach (var type in dataMetadataTypes)
                    {
                        var metadataType = metadataTypes.FirstOrDefault(w => w.Name == type);
                        var formType = new MetadataForm(metadataType.MetadataTypeId, metadataType.CategoryId, dataMetadataTypes.IndexOf(type)+1, metadataType.Name, "Seçiniz",
                            MetadataFormType.Comparison, ControlType.Dropdown, false, false, false, "Bulk");
                        context.MetadataForms.Add(formType);
                    }
                    await context.SaveChangesAsync(stoppingToken);
                    

                    brands = context.Brands.Where(w => w.CategoryId == categoryId).AsNoTracking().ToList();
                    brandModels = context.BrandModels.Include(i => i.Brand).Where(w => w.Brand.CategoryId == categoryId).AsNoTracking().ToList();
                    var motorcycles = context.Motorcycles.AsNoTracking().ToList();
                    var newMotorcycles = new List<Motorcycle>();
                    for (int row = 3; row <= totalRows; row++)
                    {
                        if (string.IsNullOrEmpty(worksheet.Cells[row, 3]?.GetText()?.Trim())) continue;
                        if (string.IsNullOrEmpty(worksheet.Cells[row, 4]?.GetText()?.Trim())) continue;
                        if (string.IsNullOrEmpty(worksheet.Cells[row, 5]?.GetText()?.Trim())) continue;
                        
                        var brandText = worksheet.Cells[row, 3]?.GetText()?.Trim();
                        var brand = brands.FirstOrDefault(w => w.Name == brandText);
                        var brandModelText = worksheet.Cells[row, 4]?.GetText()?.Trim();
                        var brandModel = brandModels.FirstOrDefault(w => w.Name == brandModelText);
                        
                        var motorcycle = motorcycles.FirstOrDefault(w => w.BrandModelId == brandModel.BrandModelId);
                        if (motorcycle == null)
                        {
                            newMotorcycles.Add(new Motorcycle(brandModel.Name, brandModel.BrandId, brandModel.BrandModelId, "Bulk",
                                $"{brand.Name.GenerateSlug()}-{brandModel.Name.GenerateSlug()}"));
                        }
                    }
                    context.Motorcycles.AddRange(newMotorcycles);
                    await context.SaveChangesAsync(stoppingToken);
                    
                    motorcycles = context.Motorcycles.Include(i => i.MetadataTypeValues).AsNoTracking().ToList();
                    var metadatavalues = context.MetadataValues.Include(i => i.MetadataType).Where(w => w.MetadataType.CategoryId == categoryId).AsNoTracking().ToList();
                    metadataTypes = context.MetadataTypes.Where(w => w.CategoryId == categoryId).AsNoTracking().ToList();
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

                        var motorcycleValues = motorcycles.Where(w => w.MotorcycleId == motorcycle.MotorcycleId).SelectMany(s => s.MetadataTypeValues).ToList();
                        for (int column = 6; column <= totalColumns; column++)
                        {
                            var typeText = worksheet.Cells[2, column]?.GetText()?.Trim();
                            var valueText = worksheet.Cells[row, column]?.GetText()?.Trim();
                            var metadataType = metadataTypes.FirstOrDefault(w => w.Name == typeText);
                            var metadatavalue = metadatavalues.FirstOrDefault(w => w.MetadataTypeId == metadataType.MetadataTypeId && w.Value == valueText);
                            if (motorcycleValues.Any(a => a.MetadataTypeId == metadatavalue.MetadataTypeId && a.MetadataValueId == metadatavalue.MetadataValueId)) continue;
                            
                            context.MotorcycleMetadataTypeValues.Add(new MotorcycleMetadataTypeValue(
                                motorcycleId: motorcycle.MotorcycleId,
                                metadataTypeId: metadatavalue.MetadataTypeId,
                                metadataValueId: metadatavalue.MetadataValueId, "Bulk"));
                        }
                    }

                    await context.SaveChangesAsync(stoppingToken);
                }
            }
        }
    }
}