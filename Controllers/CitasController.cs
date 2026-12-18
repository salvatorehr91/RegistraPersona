using Microsoft.AspNetCore.Mvc;
using RegistraPersona.Context;
using RegistraPersona.Models;
using RegistraPersona.Services;

namespace RegistraPersona.Controllers;

    [ApiController]
    [Route("[controller]")]
    public class CitasController : ControllerBase
    {
        private readonly ConexionDbContext _conexion;
        private readonly ILogger<CitasController> _logger;

        public CitasController(ILogger<CitasController> logger, ConexionDbContext conexion)
        {
            _conexion = conexion;
            _logger = logger;
        }

        [HttpGet]
        public ActionResult<List<Citas>> GetAll()
        {
            var citas = _conexion.Citas.ToList();
            return Ok(citas);
        }

        [HttpGet("{id}")]
        public ActionResult<Citas> GetCita(int id)
        {
            var cita = _conexion.Citas.FirstOrDefault(c => c.CitaId == id);
            if (cita == null)
            {
                return NotFound();
            }
            return Ok(cita);
        }
    }
