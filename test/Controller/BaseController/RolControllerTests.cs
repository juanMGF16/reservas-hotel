using Business.Interfaces.IBusinessImplements;
using Entity.DTOs.Default;
using Entity.DTOs.Hoteleria.Default;
using Entity.DTOs.Hoteleria.Select;
using Entity.DTOs.Select;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Web.Controllers.Implements;

namespace test.Controller.BaseController
{
    public class RolControllerTests
    {
        private readonly RolController _controller;
        private readonly Mock<IRolService> _serviceMock;

        public RolControllerTests()
        {
            _serviceMock = new Mock<IRolService>();
            var loggerMock = new Mock<ILogger<RolController>>();
            _controller = new RolController(_serviceMock.Object, loggerMock.Object);
        }

        [Fact]
        public async Task Get_ShouldReturnOk_WithListOfRoles()
        {
            var fakeData = new List<RolSelectDto>
            {
                new RolSelectDto { Id = 1, Name = "Admin" },
                new RolSelectDto { Id = 2, Name = "Cliente" },
            };
            _serviceMock.Setup(s => s.GetAllAsync()).ReturnsAsync(fakeData);

            var actionResult = await _controller.Get();

            var ok = Assert.IsType<OkObjectResult>(actionResult);
            var payload = Assert.IsAssignableFrom<IEnumerable<RolSelectDto>>(ok.Value);
            Assert.Equal(2, payload.Count());
            Assert.Contains(payload, r => r.Name == "Admin");
        }

        [Fact]
        public async Task GetById_ShouldReturnOk_WhenFound()
        {
            var rol = new RolSelectDto { Id = 10, Name = "QA" };
            _serviceMock.Setup(s => s.GetByIdAsync(10)).ReturnsAsync(rol);

            var actionResult = await _controller.GetById(10);

            var ok = Assert.IsType<OkObjectResult>(actionResult);
            var payload = Assert.IsType<RolSelectDto>(ok.Value);
            Assert.Equal(10, payload.Id);
        }

        [Fact]
        public async Task GetById_ShouldReturnNotFound_WhenNull()
        {
            _serviceMock.Setup(s => s.GetByIdAsync(999)).ReturnsAsync((RolSelectDto?)null);

            var actionResult = await _controller.GetById(999);

            Assert.IsType<NotFoundObjectResult>(actionResult);
        }

        [Fact]
        public async Task Delete_ShouldReturnOk_WhenServiceReturnsTrue()
        {
            _serviceMock.Setup(s => s.DeleteAsync(7)).ReturnsAsync(true);

            var actionResult = await _controller.Delete(7);

            Assert.IsType<OkObjectResult>(actionResult);
        }

        [Fact]
        public async Task Delete_ShouldReturnNotFound_WhenServiceReturnsFalse()
        {
            _serviceMock.Setup(s => s.DeleteAsync(7)).ReturnsAsync(false);

            var actionResult = await _controller.Delete(7);

            Assert.IsType<NotFoundObjectResult>(actionResult);
        }

        [Fact]
        public async Task Put_ShouldReturnOk_WhenUpdated()
        {
            var dto = new RolDto { Id = 5, Name = "Admin", Description = "Administa" };
            _serviceMock.Setup(s => s.UpdateAsync(It.IsAny<RolDto>()))
                        .ReturnsAsync(true);

            var actionResult = await _controller.Put(5, dto);

            Assert.IsType<OkObjectResult>(actionResult);
        }

        [Fact]
        public async Task Put_ShouldReturnNotFound_WhenServiceReturnsFalse()
        {
            var dto = new RolDto { Id = 8, Name = "Admin", Description = "Administa" };
            _serviceMock.Setup(s => s.UpdateAsync(It.IsAny<RolDto>()))
                        .ReturnsAsync(false);

            var actionResult = await _controller.Put(5, dto);

            Assert.IsType<NotFoundObjectResult>(actionResult);
        }
    }
}
