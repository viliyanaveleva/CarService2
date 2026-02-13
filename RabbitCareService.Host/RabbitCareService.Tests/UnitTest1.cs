using AutoMapper;
using RabbitCareService.BL.Services;
using RabbitCareService.DL.Interfaces;
using RabbitCareService.Models.Entities;
using RabbitCareService.Models.Entities.Responces;
using Moq;
using Xunit;

namespace RabbitCareService.Tests
{
    public class CustomerServiceTests
    {
        private readonly Mock<ICustomerStaticRepository> _customerRepositoryMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly CustomerService _service;

        public CustomerServiceTests()
        {
            _customerRepositoryMock = new Mock<ICustomerStaticRepository>();
            _mapperMock = new Mock<IMapper>();

            _service = new CustomerService(
                _customerRepositoryMock.Object,
                _mapperMock.Object
            );
        }

        [Fact]
        public void GetCustomerById_WhenCustomerExists_ReturnsResponse()
        {
            // Arrange
            var customer = new Customer
            {
                Id = 1
            };

            var response = new GetCustomerByIdResponse
            {
                Id = 1
            };

            _customerRepositoryMock
                .Setup(r => r.GetCustomerbyID(1))
                .Returns(customer);

            _mapperMock
                .Setup(m => m.Map<GetCustomerByIdResponse>(customer))
                .Returns(response);

            // Act
            var result = _service.GetCustomerById(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
        }

        [Fact]
        public void GetCustomerById_WhenCustomerDoesNotExist_ReturnsNull()
        {
            // Arrange
            _customerRepositoryMock
                .Setup(r => r.GetCustomerbyID(It.IsAny<int>()))
                .Returns((Customer)null);

            // Act
            var result = _service.GetCustomerById(999);

            // Assert
            Assert.Null(result);
        }
    }
}
