using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RabbitCareService.Models.Entities.Responces
{
    public class AddCustomerResponse
    {
        public int Id { get; set; }
        public string Message { get; set; } = "Customer created.";
    }
}
