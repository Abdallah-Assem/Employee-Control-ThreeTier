

namespace ThreeTier.DAL.Configration
{
    public class DepartmentConfig : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.ToTable("Department").HasKey(a => a.DeptId);
        }

    }
}
