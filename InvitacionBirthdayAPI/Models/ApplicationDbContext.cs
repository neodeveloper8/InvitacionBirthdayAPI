using Microsoft.EntityFrameworkCore;

namespace InvitacionBirthdayAPI.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<InvitacionRSVP> InvitacionRSVP { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<InvitacionRSVP>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nombre).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Respuesta).IsRequired().HasMaxLength(10);
                entity.Property(e => e.FechaRespuesta).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.IP).HasMaxLength(50);
            });
        }
    }
}
