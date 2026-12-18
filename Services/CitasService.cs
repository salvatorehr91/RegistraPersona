using RegistraPersona.Context;
using RegistraPersona.Models;

namespace RegistraPersona.Services
{
    public class CitasService
    {
        private readonly ConexionDbContext _conexion;
        private readonly ILogger<CitasService> _logger;

        static List<Citas> Cita { get; } = default!;

        public CitasService(ILogger<CitasService> logger, ConexionDbContext conexion)
        {
            _conexion = conexion;
            _logger = logger;
        }

        static CitasService()
        {
            Cita = [];
        }

        public static List<Citas> GetAll() => Cita;

        public static Citas? Get(int id) => Cita.FirstOrDefault(c => c.CitaId == id);

    }
}