using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class OrderModel
{
    [Required]
    [StringLength(50, ErrorMessage = "OrderId must be less than or equal to 50 characters.")]
    public string OrderId { get; set; }  // Order ID as string

    [Required]
    public DateTime OrderDate { get; set; }  // Order Date (date when order was placed)

    public List<OrderItem> Products { get; set; }  // List of products in the order
}

public class OrderItem
{
    public int Id { get; set; }

    [Required]
    public int ProductId { get; set; }  // Product ID as int

    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0.")]
    public int Quantity { get; set; }  // Quantity as int

    public DateTime OrderDate {get; set;}

    [Range(0.01, double.MaxValue, ErrorMessage = "Buying price must be greater than 0.")]
    public decimal BuyingPrice { get; set; }  // Buying price as money
}
