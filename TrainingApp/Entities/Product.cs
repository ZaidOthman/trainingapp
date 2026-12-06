namespace TrainingApp.Entities;

public class Product
{
    public int ProductID { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }

    public int ProductCategoryID { get; set; }
    public ProductCategory? ProductCategory { get; set; }
}
