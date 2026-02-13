using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RabbitCareService.Models.Entities;

namespace RabbitCareService.Models.Responses;

public class UpdateCustomerResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;

    public Customer? Customer { get; set; }
}
