using API_ClinicaVitali.Autenticacion;
using API_ClinicaVitali.Modelos;
using API_ClinicaVitali.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace API_ClinicaVitali.Controllers
{
    [BasicAuthentication]
    [Route("api/[controller]")]
    [ApiController]
    public class HistorialClinicoController : ControllerBase
    {
        private readonly HistorialClinicoServicio _servicio;

        public HistorialClinicoController(HistorialClinicoServicio servicio)
        {
            _servicio = servicio;
        }

        /// <summary>Obtiene todos los historiales clínicos registrados.</summary>
        [HttpGet]
        public ActionResult<List<HistorialClinico>> Get()
        {
            return Ok(_servicio.ObtenerTodos());
        }

        /// <summary>Obtiene un historial clínico por su ID único.</summary>
        [HttpGet("{id}")]
        public ActionResult<HistorialClinico> GetPorId(string id)
        {
            var historial = _servicio.ObtenerPorId(id);
            if (historial == null)
                return NotFound(new { mensaje = $"Historial clínico con ID '{id}' no encontrado." });
            return Ok(historial);
        }

        /// <summary>Registra un nuevo historial clínico para un paciente.</summary>
        [HttpPost]
        public ActionResult<HistorialClinico> Post([FromBody] HistorialClinico historial)
        {
            if (string.IsNullOrWhiteSpace(historial.IdPaciente) || string.IsNullOrWhiteSpace(historial.IdMedico))
                return BadRequest(new { mensaje = "Los campos 'IdPaciente' e 'IdMedico' son obligatorios." });

            var nuevo = _servicio.Agregar(historial);
            return CreatedAtAction(nameof(GetPorId), new { id = nuevo.Id }, nuevo);
        }

        /// <summary>Actualiza un historial clínico. Solo se modifican los campos enviados (no nulos).</summary>
        [HttpPut("{id}")]
        public ActionResult<HistorialClinico> Put(string id, [FromBody] HistorialClinico historial)
        {
            var actualizado = _servicio.Actualizar(id, historial);
            if (actualizado == null)
                return NotFound(new { mensaje = $"Historial clínico con ID '{id}' no encontrado." });
            return Ok(actualizado);
        }

        // DELETE no implementado según requerimientos del proyecto
    }
}
