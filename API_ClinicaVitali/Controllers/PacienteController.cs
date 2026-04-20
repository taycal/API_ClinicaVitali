using API_ClinicaVitali.Autenticacion;
using API_ClinicaVitali.Modelos;
using API_ClinicaVitali.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace API_ClinicaVitali.Controllers
{
    [BasicAuthentication]
    [Route("api/[controller]")]
    [ApiController]
    public class PacienteController : ControllerBase
    {
        private readonly PacienteServicio _servicio;

        public PacienteController(PacienteServicio servicio)
        {
            _servicio = servicio;
        }

        /// <summary>Obtiene la lista completa de pacientes registrados.</summary>
        [HttpGet]
        public ActionResult<List<Paciente>> Get()
        {
            return Ok(_servicio.ObtenerTodos());
        }

        /// <summary>Obtiene un paciente por su ID único.</summary>
        [HttpGet("{id}")]
        public ActionResult<Paciente> GetPorId(string id)
        {
            var paciente = _servicio.ObtenerPorId(id);
            if (paciente == null)
                return NotFound(new { mensaje = $"Paciente con ID '{id}' no encontrado." });
            return Ok(paciente);
        }

        /// <summary>Busca un paciente por número de cédula.</summary>
        [HttpGet("cedula/{cedula}")]
        public ActionResult<Paciente> GetPorCedula(string cedula)
        {
            var paciente = _servicio.BuscarPorCedula(cedula);
            if (paciente == null)
                return NotFound(new { mensaje = $"Paciente con cédula '{cedula}' no encontrado." });
            return Ok(paciente);
        }

        /// <summary>Registra un nuevo paciente en el sistema.</summary>
        [HttpPost]
        public ActionResult<Paciente> Post([FromBody] Paciente paciente)
        {
            if (string.IsNullOrWhiteSpace(paciente.Nombre) || string.IsNullOrWhiteSpace(paciente.Cedula))
                return BadRequest(new { mensaje = "Los campos 'Nombre' y 'Cedula' son obligatorios." });

            var nuevo = _servicio.Agregar(paciente);
            return CreatedAtAction(nameof(GetPorId), new { id = nuevo.Id }, nuevo);
        }

        /// <summary>Actualiza los datos de un paciente. Solo se modifican los campos enviados (no nulos).</summary>
        [HttpPut("{id}")]
        public ActionResult<Paciente> Put(string id, [FromBody] Paciente paciente)
        {
            var actualizado = _servicio.Actualizar(id, paciente);
            if (actualizado == null)
                return NotFound(new { mensaje = $"Paciente con ID '{id}' no encontrado." });
            return Ok(actualizado);
        }

        /// <summary>Elimina un paciente del sistema por su ID.</summary>
        [HttpDelete("{id}")]
        public ActionResult Delete(string id)
        {
            var eliminado = _servicio.Eliminar(id);
            if (!eliminado)
                return NotFound(new { mensaje = $"Paciente con ID '{id}' no encontrado." });
            return Ok(new { mensaje = "Paciente eliminado correctamente." });
        }
    }
}
