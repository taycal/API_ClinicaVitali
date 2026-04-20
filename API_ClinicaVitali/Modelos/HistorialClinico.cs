namespace API_ClinicaVitali.Modelos
{
    public class HistorialClinico
    {
        public string Id { get; set; } = string.Empty;
        public string IdPaciente { get; set; } = string.Empty;
        public string IdMedico { get; set; } = string.Empty;
        public string Diagnostico { get; set; } = string.Empty;
        public string Tratamiento { get; set; } = string.Empty;
        public string FechaConsulta { get; set; } = string.Empty;
    }
}
