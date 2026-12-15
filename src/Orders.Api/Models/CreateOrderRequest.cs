using System.ComponentModel.DataAnnotations;

namespace Orders.Api.Models;

public class CreateOrderRequest
{
    [Required, MaxLength(200)]
    public string CustomerName { get; set; } = "";

    [Range(0.01, 1_000_000)]
    public decimal Amount { get; set; }

    [Required, StringLength(3, MinimumLength = 3)]
    public string Currency { get; set; } = "TRY";
}