using Microsoft.EntityFrameworkCore;
using PETadoptionapp.Models;

namespace PETadoptionapp
{
    public class PETadoptionappContext : DbContext
    {
        public PETadoptionappContext(DbContextOptions<PETadoptionappContext> options)
            : base(options)
        {
        }

        // الجداول الثلاثة المعتمدة في وثائقك الرسمية داخل الكلاس
        public DbSet<PETadoptionapp.Models.Pet> Pet { get; set; } = default!;
        public DbSet<PETadoptionapp.Models.User> User { get; set; } = default!;
        public DbSet<PETadoptionapp.Models.AdoptionRequest> AdoptionRequests { get; set; } = default!;
    }
}