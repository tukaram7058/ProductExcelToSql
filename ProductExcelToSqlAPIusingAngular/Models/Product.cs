namespace ProductExcelToSqlAPIusingAngular.Models
{
    public class Product
    {
        public int ProductID { get; set; }
        public string? ProductCode {  get; set; }
        public string? ProductName {  get; set; }
        public string? Category {  get; set; }
        public string? Brand {  get; set; }
        public decimal Price {  get; set; }
        public int Quantity {  get; set; }
        public DateTime? ManufacturingDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? Description { get; set; }
    }
}
