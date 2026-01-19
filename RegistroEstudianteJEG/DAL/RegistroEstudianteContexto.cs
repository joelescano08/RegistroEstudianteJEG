using Microsoft.EntityFrameworkCore;
using RegistroEstudianteJEG.Models;

namespace RegistroEstudianteJEG.DAL

{
    public class RegistroEstudianteContexto : DbContext
    {
        public RegistroEstudianteContexto (DbContextOptions<RegistroEstudianteContexto> options) : base(options)
        {

        }

        public DbSet<Estudiante> Estudiantes { get; set; }

    }
}
