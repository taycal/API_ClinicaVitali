namespace API_ClinicaVitali.Modelos
{
    public class Medico
    {
        public string Id { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string CedulaProfesional { get; set; } = string.Empty;
        public string Especialidad { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string HorarioConsulta { get; set; } = string.Empty;
        /// <summary>Activo / Inactivo</summary>
        public string Estado { get; set; } = "Activo";
    }
}
