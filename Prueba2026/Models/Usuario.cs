namespace Prueba2026.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Documento { get; set; }
        public string TipoDocumento { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public string PasswordHash { get; set; }
        public DateTime? FechaBloqueo { get; set; }
        public int IntentosFallidos { get; set; } = 0;
        public bool Bloqueado { get; set; } = false;
    }
}
