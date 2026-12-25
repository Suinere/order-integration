using System.ComponentModel.DataAnnotations;
using Orders.Core;

namespace Orders.Api.Models;

public class UpdateOrderStatusRequest
{
    [EnumDataType(typeof(OrderStatus))]
    public OrderStatus Status { get; set; }
}