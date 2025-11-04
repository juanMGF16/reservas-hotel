namespace Entity.DTOs.Auth
{
    public class RegisterUserDto
    {
        public string NombreCompleto { get; set; } = default!;
        public string DocumentoIdentidad { get; set; } = default!;
        public string Telefono { get; set; } = default!;
        public string Email { get; set; } = default!;

        // Datos de Usuario
        public string UserName { get; set; } = default!; // Puede ser igual al Email si lo deseas
        public string Password { get; set; } = default!;
        public string ConfirmPassword { get; set; }
    }
}
