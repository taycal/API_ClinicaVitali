namespace API_ClinicaVitali.Modelos
{
    public class CitaMedica
    {
        public string Id { get; set; } = string.Empty;
        public string IdPaciente { get; set; } = string.Empty;
        public string IdMedico { get; set; } = string.Empty;
        public string Fecha { get; set; } = string.Empty;
        public string Hora { get; set; } = string.Empty;
        public string Especialidad { get; set; } = string.Empty;
        /// <summary>Confirmada / Cancelada / Pendiente</summary>
        public string Estado { get; set; } = "Pendiente";
    }
}
