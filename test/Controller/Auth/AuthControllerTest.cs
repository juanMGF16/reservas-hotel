using Business.Interfaces.IBusinessImplements.Auth;
using Entity.DTOs.Auth;
using Entity.Domain.Config;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ModelSecurity.Controllers.Implements.Auth;
using ModelSecurity.Infrastructure.Cookies.Implements;
using Moq;

namespace test.Controller.Auth
{
    public class AuthControllerTest
    {
        private readonly Mock<ILogger<AuthController>> _loggerMock;
        private readonly Mock<IAuthService> _authServiceMock;
        private readonly Mock<IToken> _tokenMock;
        private readonly Mock<IAuthCookieFactory> _cookieFactoryMock;
        private readonly IOptions<JwtSettings> _jwtOptions;
        private readonly IOptions<CookieSettings> _cookieOptions;

        private readonly AuthController _controller;

        public AuthControllerTest()
        {
            _loggerMock = new Mock<ILogger<AuthController>>();
            _authServiceMock = new Mock<IAuthService>();
            _tokenMock = new Mock<IToken>();
            _cookieFactoryMock = new Mock<IAuthCookieFactory>();

            _jwtOptions = Options.Create(new JwtSettings
            {
                AccessTokenExpirationMinutes = 15,
                RefreshTokenExpirationDays = 7
            });

            _cookieOptions = Options.Create(new CookieSettings
            {
                AccessTokenName = "access_token",
                RefreshTokenName = "refresh_token",
                CsrfCookieName = "XSRF-TOKEN"
            });

            _controller = new AuthController(
                _loggerMock.Object,
                _tokenMock.Object,
                _authServiceMock.Object,
                _jwtOptions,
                _cookieOptions,
                _cookieFactoryMock.Object
            );
        }

        [Fact]
        public async Task Register_ShouldReturn200_WhenSuccess()
        {
            var dto = new RegisterUserDto
            {
                NombreCompleto = "Usuario Test",
                DocumentoIdentidad = "1001",
                Telefono = "3000000000",
                Email = "user@test.com",
                UserName = "user@Test",
                Password = "12345",
                ConfirmPassword = "12345"
            };

            _authServiceMock
                .Setup(s => s.RegisterAsync(dto))
                .ThrowsAsync(new Exception("Error interno"));

            var result = await _controller.Registrarse(dto);

            var objectResult = Assert.IsType<ObjectResult>(result);
            objectResult.StatusCode.Should().Be(StatusCodes.Status200OK);
            objectResult.Value.Should().BeEquivalentTo(new { isSuccess = true });
        }

        [Fact]
        public async Task Register_ShouldReturn400_WhenServiceThrows()
        {
            var dto = new RegisterUserDto
            {
                NombreCompleto = "Usuario Test",
                DocumentoIdentidad = "1001",
                Telefono = "3000000000",
                Email = "user@test.com",
                UserName = "user@Test",
                Password = "12345",
                ConfirmPassword = "12345"
            };

            _authServiceMock
                .Setup(s => s.RegisterAsync(dto))
                .ThrowsAsync(new Exception("Error interno"));

            var result = await _controller.Registrarse(dto);

            var objectResult = Assert.IsType<ObjectResult>(result);
            objectResult.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            objectResult.Value.Should().BeEquivalentTo(new { isSuccess = false, message = "Error interno" });
        }
    }
}
