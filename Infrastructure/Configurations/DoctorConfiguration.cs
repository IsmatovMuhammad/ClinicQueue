using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
{
    public void Configure(EntityTypeBuilder<Doctor> builder)
    {
        builder.ToTable("Doctors");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.FullName).HasMaxLength(100);
        builder.Property(x => x.Specialty).HasMaxLength(100);
        builder.Property(x => x.Isactive);
        builder.Property(x => x.Hiredat);
    }

}
