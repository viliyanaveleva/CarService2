namespace RabbitCareService.Models.Entities.Responces
{
    public class GetCustomerByIdResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
