using API_ClinicaVitali.Modelos;
using System.Text.Json;

namespace API_ClinicaVitali.Servicios
{
    public class PacienteServicio
    {
        private readonly string _rutaArchivo;
        private readonly JsonSerializerOptions _opciones = new() { WriteIndented = true };

        public PacienteServicio(IWebHostEnvironment env)
        {
            _rutaArchivo = Path.Combine(env.ContentRootPath, "Archivos", "pacientes.json");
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

        private List<Paciente> LeerTodos()
        {
            var json = File.ReadAllText(_rutaArchivo);
            return JsonSerializer.Deserialize<List<Paciente>>(json) ?? new List<Paciente>();
        }

        private void Guardar(List<Paciente> lista)
        {
            File.WriteAllText(_rutaArchivo, JsonSerializer.Serialize(lista, _opciones));
        }

        public List<Paciente> ObtenerTodos() => LeerTodos();

        public Paciente? ObtenerPorId(string id)
            => LeerTodos().FirstOrDefault(p => p.Id == id);

        public Paciente? BuscarPorCedula(string cedula)
            => LeerTodos().FirstOrDefault(p => p.Cedula == cedula);

        public Paciente Agregar(Paciente paciente)
        {
            var lista = LeerTodos();
            paciente.Id = Guid.NewGuid().ToString();
            paciente.FechaRegistro = DateTime.Now.ToString("yyyy-MM-dd");
            lista.Add(paciente);
            Guardar(lista);
            return paciente;
        }

        public Paciente? Actualizar(string id, Paciente datos)
        {
            var lista = LeerTodos();
            var existente = lista.FirstOrDefault(p => p.Id == id);
            if (existente == null) return null;

            // Solo actualizar campos no nulos / no vacíos
            if (!string.IsNullOrWhiteSpace(datos.Nombre)) existente.Nombre = datos.Nombre;
            if (!string.IsNullOrWhiteSpace(datos.Cedula)) existente.Cedula = datos.Cedula;
            if (!string.IsNullOrWhiteSpace(datos.FechaNacimiento)) existente.FechaNacimiento = datos.FechaNacimiento;
            if (!string.IsNullOrWhiteSpace(datos.Genero)) existente.Genero = datos.Genero;
            if (!string.IsNullOrWhiteSpace(datos.Direccion)) existente.Direccion = datos.Direccion;
            if (!string.IsNullOrWhiteSpace(datos.Telefono)) existente.Telefono = datos.Telefono;
            if (!string.IsNullOrWhiteSpace(datos.Correo)) existente.Correo = datos.Correo;
            if (!string.IsNullOrWhiteSpace(datos.EstadoClinico)) existente.EstadoClinico = datos.EstadoClinico;

            Guardar(lista);
            return existente;
        }

        public bool Eliminar(string id)
        {
            var lista = LeerTodos();
            var existente = lista.FirstOrDefault(p => p.Id == id);
            if (existente == null) return false;
            lista.Remove(existente);
            Guardar(lista);
            return true;
        }
    }
}
