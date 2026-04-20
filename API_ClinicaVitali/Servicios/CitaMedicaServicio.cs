using API_ClinicaVitali.Modelos;
using System.Text.Json;

namespace API_ClinicaVitali.Servicios
{
    public class CitaMedicaServicio
    {
        private readonly string _rutaArchivo;
        private readonly JsonSerializerOptions _opciones = new() { WriteIndented = true };

        public CitaMedicaServicio(IWebHostEnvironment env)
        {
            _rutaArchivo = Path.Combine(env.ContentRootPath, "Archivos", "citas.json");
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

        private List<CitaMedica> LeerTodos()
        {
            var json = File.ReadAllText(_rutaArchivo);
            return JsonSerializer.Deserialize<List<CitaMedica>>(json) ?? new List<CitaMedica>();
        }

        private void Guardar(List<CitaMedica> lista)
        {
            File.WriteAllText(_rutaArchivo, JsonSerializer.Serialize(lista, _opciones));
        }

        public List<CitaMedica> ObtenerTodos() => LeerTodos();

        public CitaMedica? ObtenerPorId(string id)
            => LeerTodos().FirstOrDefault(c => c.Id == id);

        public CitaMedica Agregar(CitaMedica cita)
        {
            var lista = LeerTodos();
            cita.Id = Guid.NewGuid().ToString();
            lista.Add(cita);
            Guardar(lista);
            return cita;
        }

        public CitaMedica? Actualizar(string id, CitaMedica datos)
        {
            var lista = LeerTodos();
            var existente = lista.FirstOrDefault(c => c.Id == id);
            if (existente == null) return null;

            if (!string.IsNullOrWhiteSpace(datos.IdPaciente)) existente.IdPaciente = datos.IdPaciente;
            if (!string.IsNullOrWhiteSpace(datos.IdMedico)) existente.IdMedico = datos.IdMedico;
            if (!string.IsNullOrWhiteSpace(datos.Fecha)) existente.Fecha = datos.Fecha;
            if (!string.IsNullOrWhiteSpace(datos.Hora)) existente.Hora = datos.Hora;
            if (!string.IsNullOrWhiteSpace(datos.Especialidad)) existente.Especialidad = datos.Especialidad;
            if (!string.IsNullOrWhiteSpace(datos.Estado)) existente.Estado = datos.Estado;

            Guardar(lista);
            return existente;
        }

        public bool Eliminar(string id)
        {
            var lista = LeerTodos();
            var existente = lista.FirstOrDefault(c => c.Id == id);
            if (existente == null) return false;
            lista.Remove(existente);
            Guardar(lista);
            return true;
        }
    }
}
