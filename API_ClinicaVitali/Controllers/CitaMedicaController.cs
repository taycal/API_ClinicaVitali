using API_ClinicaVitali.Autenticacion;
using API_ClinicaVitali.Modelos;
using API_ClinicaVitali.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace API_ClinicaVitali.Controllers
{
    [BasicAuthentication]
    [Route("api/[controller]")]
    [ApiController]
    public class CitaMedicaController : ControllerBase
    {
        private readonly CitaMedicaServicio _servicio;

        public CitaMedicaController(CitaMedicaServicio servicio)
        {
            _servicio = servicio;
        }

        /// <summary>Obtiene la lista completa de citas médicas.</summary>
        [HttpGet]
        public ActionResult<List<CitaMedica>> Get()
        {
            return Ok(_servicio.ObtenerTodos());
        }

        /// <summary>Obtiene una cita médica por su ID único.</summary>
        [HttpGet("{id}")]
        public ActionResult<CitaMedica> GetPorId(string id)
        {
            var cita = _servicio.ObtenerPorId(id);
            if (cita == null)
                return NotFound(new { mensaje = $"Cita médica con ID '{id}' no encontrada." });
            return Ok(cita);
        }

        /// <summary>Registra una nueva cita médica.</summary>
        [HttpPost]
        public ActionResult<CitaMedica> Post([FromBody] CitaMedica cita)
        {
            if (string.IsNullOrWhiteSpace(cita.IdPaciente) || string.IsNullOrWhiteSpace(cita.IdMedico))
                return BadRequest(new { mensaje = "Los campos 'IdPaciente' e 'IdMedico' son obligatorios." });

            var nueva = _servicio.Agregar(cita);
            return CreatedAtAction(nameof(GetPorId), new { id = nueva.Id }, nueva);
        }

        /// <summary>Actualiza una cita médica. Solo se modifican los campos enviados (no nulos).</summary>
        [HttpPut("{id}")]
        public ActionResult<CitaMedica> Put(string id, [FromBody] CitaMedica cita)
        {
            var actualizada = _servicio.Actualizar(id, cita);
            if (actualizada == null)
                return NotFound(new { mensaje = $"Cita médica con ID '{id}' no encontrada." });
            return Ok(actualizada);
        }

        /// <summary>Elimina una cita médica por su ID.</summary>
        [HttpDelete("{id}")]
        public ActionResult Delete(string id)
        {
            var eliminada = _servicio.Eliminar(id);
            if (!eliminada)
                return NotFound(new { mensaje = $"Cita médica con ID '{id}' no encontrada." });
            return Ok(new { mensaje = "Cita médica eliminada correctamente." });
        }
    }
}
