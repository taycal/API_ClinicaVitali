using API_ClinicaVitali.Autenticacion;
using API_ClinicaVitali.Modelos;
using API_ClinicaVitali.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace API_ClinicaVitali.Controllers
{
    [BasicAuthentication]
    [Route("api/[controller]")]
    [ApiController]
    public class MedicoController : ControllerBase
    {
        private readonly MedicoServicio _servicio;

        public MedicoController(MedicoServicio servicio)
        {
            _servicio = servicio;
        }

        /// <summary>Obtiene la lista completa de médicos registrados.</summary>
        [HttpGet]
        public ActionResult<List<Medico>> Get()
        {
            return Ok(_servicio.ObtenerTodos());
        }

        /// <summary>Obtiene un médico por su ID único.</summary>
        [HttpGet("{id}")]
        public ActionResult<Medico> GetPorId(string id)
        {
            var medico = _servicio.ObtenerPorId(id);
            if (medico == null)
                return NotFound(new { mensaje = $"Médico con ID '{id}' no encontrado." });
            return Ok(medico);
        }

        /// <summary>Registra un nuevo médico en el sistema.</summary>
        [HttpPost]
        public ActionResult<Medico> Post([FromBody] Medico medico)
        {
            if (string.IsNullOrWhiteSpace(medico.Nombre) || string.IsNullOrWhiteSpace(medico.CedulaProfesional))
                return BadRequest(new { mensaje = "Los campos 'Nombre' y 'CedulaProfesional' son obligatorios." });

            var nuevo = _servicio.Agregar(medico);
            return CreatedAtAction(nameof(GetPorId), new { id = nuevo.Id }, nuevo);
        }

        /// <summary>Actualiza los datos de un médico. Solo se modifican los campos enviados (no nulos).</summary>
        [HttpPut("{id}")]
        public ActionResult<Medico> Put(string id, [FromBody] Medico medico)
        {
            var actualizado = _servicio.Actualizar(id, medico);
            if (actualizado == null)
                return NotFound(new { mensaje = $"Médico con ID '{id}' no encontrado." });
            return Ok(actualizado);
        }

        /// <summary>Elimina un médico del sistema por su ID.</summary>
        [HttpDelete("{id}")]
        public ActionResult Delete(string id)
        {
            var eliminado = _servicio.Eliminar(id);
            if (!eliminado)
                return NotFound(new { mensaje = $"Médico con ID '{id}' no encontrado." });
            return Ok(new { mensaje = "Médico eliminado correctamente." });
        }
    }
}
