using API_ClinicaVitali.Modelos;
using System.Text.Json;

namespace API_ClinicaVitali.Servicios
{
    public class HistorialClinicoServicio
    {
        private readonly string _rutaArchivo;
        private readonly JsonSerializerOptions _opciones = new() { WriteIndented = true };

        public HistorialClinicoServicio(IWebHostEnvironment env)
        {
            _rutaArchivo = Path.Combine(env.ContentRootPath, "Archivos", "historial.json");
            InicializarArchivo();
        }

        private void InicializarArchivo()
        {
            if (!File.Exists(_rutaArchivo))
            {
                var dir = Path.GetDirectoryName(_rutaArchivo)!;
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                File.WriteAllText(_rutaArchivo, "[]");
            }
        }

        private List<HistorialClinico> LeerTodos()
        {
            var json = File.ReadAllText(_rutaArchivo);
            return JsonSerializer.Deserialize<List<HistorialClinico>>(json) ?? new List<HistorialClinico>();
        }

        private void Guardar(List<HistorialClinico> lista)
        {
            File.WriteAllText(_rutaArchivo, JsonSerializer.Serialize(lista, _opciones));
        }

        public List<HistorialClinico> ObtenerTodos() => LeerTodos();

        public HistorialClinico? ObtenerPorId(string id)
            => LeerTodos().FirstOrDefault(h => h.Id == id);

        public HistorialClinico Agregar(HistorialClinico historial)
        {
            var lista = LeerTodos();
            historial.Id = Guid.NewGuid().ToString();
            if (string.IsNullOrWhiteSpace(historial.FechaConsulta))
                historial.FechaConsulta = DateTime.Now.ToString("yyyy-MM-dd");
            lista.Add(historial);
            Guardar(lista);
            return historial;
        }

        public HistorialClinico? Actualizar(string id, HistorialClinico datos)
        {
            var lista = LeerTodos();
            var existente = lista.FirstOrDefault(h => h.Id == id);
            if (existente == null) return null;

            if (!string.IsNullOrWhiteSpace(datos.IdPaciente)) existente.IdPaciente = datos.IdPaciente;
            if (!string.IsNullOrWhiteSpace(datos.IdMedico)) existente.IdMedico = datos.IdMedico;
            if (!string.IsNullOrWhiteSpace(datos.Diagnostico)) existente.Diagnostico = datos.Diagnostico;
            if (!string.IsNullOrWhiteSpace(datos.Tratamiento)) existente.Tratamiento = datos.Tratamiento;
            if (!string.IsNullOrWhiteSpace(datos.FechaConsulta)) existente.FechaConsulta = datos.FechaConsulta;

            Guardar(lista);
            return existente;
        }

        // DELETE no implementado según requerimientos del proyecto
    }
}
