using API_ClinicaVitali.Modelos;
using System.Text.Json;

namespace API_ClinicaVitali.Servicios
{
    public class MedicoServicio
    {
        private readonly string _rutaArchivo;
        private readonly JsonSerializerOptions _opciones = new() { WriteIndented = true };

        public MedicoServicio(IWebHostEnvironment env)
        {
            _rutaArchivo = Path.Combine(env.ContentRootPath, "Archivos", "medicos.json");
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

        private List<Medico> LeerTodos()
        {
            var json = File.ReadAllText(_rutaArchivo);
            return JsonSerializer.Deserialize<List<Medico>>(json) ?? new List<Medico>();
        }

        private void Guardar(List<Medico> lista)
        {
            File.WriteAllText(_rutaArchivo, JsonSerializer.Serialize(lista, _opciones));
        }

        public List<Medico> ObtenerTodos() => LeerTodos();

        public Medico? ObtenerPorId(string id)
            => LeerTodos().FirstOrDefault(m => m.Id == id);

        public Medico Agregar(Medico medico)
        {
            var lista = LeerTodos();
            medico.Id = Guid.NewGuid().ToString();
            lista.Add(medico);
            Guardar(lista);
            return medico;
        }

        public Medico? Actualizar(string id, Medico datos)
        {
            var lista = LeerTodos();
            var existente = lista.FirstOrDefault(m => m.Id == id);
            if (existente == null) return null;

            if (!string.IsNullOrWhiteSpace(datos.Nombre)) existente.Nombre = datos.Nombre;
            if (!string.IsNullOrWhiteSpace(datos.CedulaProfesional)) existente.CedulaProfesional = datos.CedulaProfesional;
            if (!string.IsNullOrWhiteSpace(datos.Especialidad)) existente.Especialidad = datos.Especialidad;
            if (!string.IsNullOrWhiteSpace(datos.Telefono)) existente.Telefono = datos.Telefono;
            if (!string.IsNullOrWhiteSpace(datos.Correo)) existente.Correo = datos.Correo;
            if (!string.IsNullOrWhiteSpace(datos.HorarioConsulta)) existente.HorarioConsulta = datos.HorarioConsulta;
            if (!string.IsNullOrWhiteSpace(datos.Estado)) existente.Estado = datos.Estado;

            Guardar(lista);
            return existente;
        }

        public bool Eliminar(string id)
        {
            var lista = LeerTodos();
            var existente = lista.FirstOrDefault(m => m.Id == id);
            if (existente == null) return false;
            lista.Remove(existente);
            Guardar(lista);
            return true;
        }
    }
}
