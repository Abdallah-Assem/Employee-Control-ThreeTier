
using ThreeTier.DAL.Entity;

namespace ThreeTier.DAL.Database
{
    public class ThreeTierDbContext : DbContext
    {
        public ThreeTierDbContext(DbContextOptions<ThreeTierDbContext> options) : base(options)
        {
        }
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Server=DESKTOP-TJHCBO6\\SQLEXPRESS;Database=Task3TierDb;Trusted_Connection=True;Encrypt=False");
        //}
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure a one-to-many relationship between Employee and Department
            modelBuilder.Entity<Employee>()
                .HasOne(p => p.Department) 
                .WithMany(b => b.Employees) 
                .HasForeignKey(p => p.DeptId) 
                .OnDelete(DeleteBehavior.Cascade); // Define cascade delete behavior
        }
    }
}
