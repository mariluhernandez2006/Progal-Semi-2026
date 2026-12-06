using Microsoft.EntityFrameworkCore;
namespace webapp.Models
{
    public class MyDbContext : DbContext
    {
        public MyDbContext() { }
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options) { }
        public DbSet<Alumno> Alumnos { get; set; }
        public DbSet<Materia> Materias { get; set; }
        public DbSet<Docente> Docentes { get; set; }
        public DbSet<Periodo> Periodos { get; set; }
        public DbSet<Matricula> Matriculas { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Periodo>().HasKey(p=>p.idPeriodo);
            modelBuilder.Entity<Matricula>().HasKey(m=>m.idMatricula);
            modelBuilder.Entity<Matricula>().HasOne(m=>m.alumno).WithMany().HasForeignKey(m=>m.idAlumno).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Matricula>().HasOne(m=>m.periodo).WithMany().HasForeignKey(m=>m.idPeriodo).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Matricula>().HasIndex(m=>new {m.idAlumno,m.idPeriodo}).IsUnique();
            modelBuilder.Entity<Alumno>().HasKey(a=>a.idAlumno);
            modelBuilder.Entity<Materia>().HasKey(a=>a.idMateria);
            modelBuilder.Entity<Docente>().HasKey(a=>a.idDocente);
        }
    }
}
