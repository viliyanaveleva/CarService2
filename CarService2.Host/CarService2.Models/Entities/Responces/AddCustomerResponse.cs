using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarService2.Models.Entities.Responces
{
    public class AddCustomerResponse
    {
        public int Id { get; set; }
        public string Message { get; set; } = "Customer created.";
    }
}
