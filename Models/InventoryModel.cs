using System;
using System.ComponentModel.DataAnnotations;

public class InventoryModel
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Product Name is required.")]
    [StringLength(255, ErrorMessage = "Product Name cannot exceed 255 characters.")]
    public string ProductName { get; set; }

    [Required(ErrorMessage = "Category is required.")]
    [StringLength(255, ErrorMessage = "Category cannot exceed 255 characters.")]
    public string Category { get; set; }

    [Required(ErrorMessage = "Buying Price is required.")]
    [Range(0, double.MaxValue, ErrorMessage = "Buying Price must be a non-negative value.")]
    public decimal BuyingPrice { get; set; }

    [Required(ErrorMessage = "Quantity is required.")]
    [Range(0, int.MaxValue, ErrorMessage = "Quantity must be a non-negative value.")]
    public int Quantity { get; set; }

    [Required(ErrorMessage = "Threshold is required.")]
    [Range(0, int.MaxValue, ErrorMessage = "Threshold must be a non-negative value.")]
    public int Threshold { get; set; }

    [Required(ErrorMessage = "Unit is required.")]
    [StringLength(50, ErrorMessage = "Unit cannot exceed 50 characters.")]
    public string Unit { get; set; }

    [Required(ErrorMessage = "Expiry Date is required.")]
    [DataType(DataType.Date, ErrorMessage = "Invalid Expiry Date format.")]
    public DateTime ExpiryDate { get; set; }

    [StringLength(500, ErrorMessage = "Image URL cannot exceed 500 characters.")]
    public string ImageLink { get; set; }
    

}

