namespace API_ClinicaVitali.Modelos
{
    public class Paciente
    {
        public string Id { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Cedula { get; set; } = string.Empty;
        public string FechaNacimiento { get; set; } = string.Empty;
        /// <summary>Masculino / Femenino / Otro</summary>
        public string Genero { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string EstadoClinico { get; set; } = string.Empty;
        public string FechaRegistro { get; set; } = string.Empty;
    }
}
