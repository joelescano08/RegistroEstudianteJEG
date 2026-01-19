using Microsoft.EntityFrameworkCore;
using RegistroEstudianteJEG.DAL;
using RegistroEstudianteJEG.Models;

namespace RegistroEstudianteJEG.Services
{
    public class RegistroEstudianteService
    {
        private readonly RegistroEstudianteContexto contexto;

        public RegistroEstudianteService(RegistroEstudianteContexto contexto)
        {
            this.contexto = contexto;
        }

        public async Task<bool> Existe(string nombres)
        {
            return await contexto.Estudiantes
                .AnyAsync(e => e.Nombres.ToLower() == nombres.ToLower());
        }

        public async Task Insertar(Estudiante estudiante)
        {
            if (await Existe(estudiante.Nombres))
                throw new Exception("Ya existe un estudiante con ese nombre.");

            contexto.Estudiantes.Add(estudiante);
            await contexto.SaveChangesAsync();
        }

        public async Task Modificar(Estudiante estudiante)
        {
            contexto.Estudiantes.Update(estudiante);
            await contexto.SaveChangesAsync();
        }

        public async Task<Estudiante?> Buscar(int id)
        {
            return await contexto.Estudiantes.FindAsync(id);
        }

        public async Task Eliminar(int id)
        {
            var estudiante = await Buscar(id);
            if (estudiante != null)
            {
                contexto.Estudiantes.Remove(estudiante);
                await contexto.SaveChangesAsync();
            }
        }

        public async Task<List<Estudiante>> Listar()
        {
            return await contexto.Estudiantes
                .OrderBy(e => e.Nombres)
                .ToListAsync();
        }
    }
}
