using ClosedXML.Excel;
using ProductExcelToSqlAPIusingAngular.Models;
using System.Globalization;

namespace ProductExcelToSqlAPIusingAngular.Services
{
    public class ExcelReader
    {
        public static List<Product>ReadProducts(Stream stream)
        {
            var products = new List<Product>();
            using var workbook = new XLWorkbook(stream);
            var worksheet = workbook.Worksheet(1);
            var headerRow = worksheet.FirstRowUsed();
            if (headerRow == null)
                return products;

            int headerNumber = headerRow.RowNumber();
            var headers = new Dictionary<string, int>(
                StringComparer.OrdinalIgnoreCase);

            foreach(var cell in headerRow.CellsUsed())
            {
                headers[cell.GetString().Trim()] = cell.Address.ColumnNumber;
            }
            string[] requiredHeaders =
            {
                "ProductCode",
                "ProductName",
                "Category",
                "Brand",
                "Price",
                "Quantity",
                "ManufacturingDate",
                "ExpiryDate",
                "Description",
            };

            foreach(var header in requiredHeaders)
            {
                if (!headers.ContainsKey(header))
                {
                    throw new Exception(
                        $"Excel column'{header}' is missing.");
                }
            }
            int lastRow = worksheet.LastRowUsed().RowNumber();

            for(int rowNumber = headerNumber + 1; rowNumber <= lastRow; rowNumber++)
            {
                var row = worksheet.Row(rowNumber);
                string GetValue(string columnName)
                {
                    return row.Cell(headers[columnName]).GetString().Trim();
                }
                string priceText = GetValue("Price");
                string quantityText = GetValue("Quantity");

                decimal.TryParse(
                    priceText,
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out decimal price);

                int.TryParse(
                    quantityText,
                    out int quantity);

                DateTime? manufacturingDate = null;
                DateTime? expiryDate = null;

                if(DateTime.TryParse(
                    GetValue("ManufacturingDate"),
                    CultureInfo.InvariantCulture,
                    out DateTime mfg))
                {
                    manufacturingDate = mfg;
                }
                if(DateTime.TryParse(
                    GetValue("ExpiryDate"),
                    CultureInfo.InvariantCulture,
                    out DateTime exp))
                {
                    expiryDate = exp;
                }

                if (row.CellsUsed().All(c => c.IsEmpty()))
                    continue;

                Product product = new Product
                {
                    ProductCode = GetValue("ProductCode"),
                    ProductName = GetValue("ProductName"),
                    Category = GetValue("Category"),
                    Brand = GetValue("Brand"),
                    Price = price,
                    Quantity = quantity,
                    ManufacturingDate = manufacturingDate,
                    ExpiryDate = expiryDate,
                    Description = GetValue("Description")
                };
                products.Add(product);
            }
            return products;
        }
    }
}