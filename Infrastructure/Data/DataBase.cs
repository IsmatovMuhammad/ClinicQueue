using System.Data.Common;
using Npgsql;
using Microsoft.EntityFrameworkCore;
using Domain.Models;

namespace Infrastructure.Data;

public class DataBase(DbContextOptions<DataBase>options):DbContext(options)
{
    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<Patient> Patients { get; set; }
    public DbSet<Room> Rooms { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
    }

}
