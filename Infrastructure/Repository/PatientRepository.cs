using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class PatientRepository(DataBase dataBase) : IPatientRepository
{
    private DataBase data = dataBase;
    public async Task<bool> AddPatient(Patient patient)
    {
        data.Patients.Add(patient);
        var res = await data.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> DeletePatient(int id)
    {
        var del = await data.Patients.FirstOrDefaultAsync(x => x.Id == id);
        if(del != null)
        {
            data.Patients.Remove(del);
        }
        var res = await data.SaveChangesAsync();
        return res > 0;
    }

    public async Task<Patient> GetPatient(int id)
    {
        var res = await data.Patients.FirstOrDefaultAsync(x => x.Id == id);
        return res??new();
    }

    public async Task<List<Patient>> GetPatients()
    {
        return await data.Patients.ToListAsync();
    }

    public async Task<bool> UpdatePatient(Patient patient)
    {
        var up = await data.Patients.FirstOrDefaultAsync(x => x.Id == patient.Id);
        if(up != null)
        {
            up.FullName = patient.FullName;
            up.Phone = patient.Phone;
            up.Birthdate = patient.Birthdate;
            up.Isactive = patient.Isactive;
            up.Createdat = patient.Createdat;
        }
        var res = await data.SaveChangesAsync();
        return res > 0;
    }

}
