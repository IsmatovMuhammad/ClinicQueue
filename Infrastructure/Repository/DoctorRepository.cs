using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class DoctorRepository(DataBase dataBase) : IDoctorRepository
{
    private DataBase data = dataBase;
    public async Task<bool> AddDoctor(Doctor doctor)
    {
        data.Doctors.Add(doctor);
        var res = await data.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> DeleteDoctor(int id)
    {
        var del = await data.Doctors.FirstOrDefaultAsync(x => x.Id == id);
        if(del != null)
        {
            data.Doctors.Remove(del);
        }
        var res = await data.SaveChangesAsync();
        return res > 0;
    }

    public async Task<Doctor> GetDoctor(int id)
    {
        var res = await data.Doctors.FirstOrDefaultAsync(x => x.Id == id);
        return res??new();
    }

    public async Task<List<Doctor>> GetDoctors()
    {
        return await data.Doctors.ToListAsync();
    }

    public async Task<bool> UpdateDoctor(Doctor doctor)
    {
        var upd = await data.Doctors.FirstOrDefaultAsync();
        if(upd != null)
        {
            upd.FullName = doctor.FullName;
            upd.Specialty = doctor.Specialty;
            upd.Isactive = doctor.Isactive;
            upd.Hiredat = doctor.Hiredat;
        }
        var res = await data.SaveChangesAsync();
        return res > 0;
    }

}
