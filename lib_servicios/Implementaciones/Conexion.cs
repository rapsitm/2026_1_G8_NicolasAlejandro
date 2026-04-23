using lib_servicios.Entidades;
using lib_servicios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace lib_servicios.Implementaciones
{
    public partial class Conexion : DbContext, IConexion
    {
        public string? StringConexion { get; set; }

        public DbSet<Estudiante>? Estudiantes { get; set; }
        public DbSet<Asignaturas>? Asignatura { get; set; }
        public DbSet<Semestre>? Semestres { get; set; }
        public DbSet<Notas>? Notas { get; set; }
    }
}
