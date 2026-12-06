using System.ComponentModel.DataAnnotations;

namespace TrainingApp.Models;

/// <summary>Shape of a product on the pages (with validation rules).</summary>
public class ProductModel
{
    public int ProductID { get; set; }

    [Required(ErrorMessage = "Enter the product name.")]
    [StringLength(100)]
    [Display(Name = "Product name")]
    public string ProductName { get; set; } = string.Empty;

    [Range(0, 1000000, ErrorMessage = "Price must be between 0 and 1,000,000.")]
    public decimal Price { get; set; }

    [Range(0, 100000, ErrorMessage = "Quantity must be between 0 and 100,000.")]
    public int Quantity { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Select a category.")]
    [Display(Name = "Category")]
    public int ProductCategoryID { get; set; }

    // Display only (filled when listing). Nullable so it is not treated as a required input.
    public string? CategoryName { get; set; }
}
