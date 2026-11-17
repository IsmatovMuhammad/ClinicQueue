using System.Data.Common;
using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class RoomRepository(DataBase dataBase) : IRoomRepository
{
    private DataBase data = dataBase;
    public async Task<bool> AddRoom(Room room)
    { 
        data.Rooms.Add(room);
        var res = await data.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> DeleteRoom(int id)
    {
        var del = await data.Rooms.FirstOrDefaultAsync(x => x.Id == id);
        if(del != null)
        {
            data.Rooms.Remove(del);
        }
        var res = await data.SaveChangesAsync();
        return res > 0;
    }

    public async Task<Room> GetRoom(int id)
    {
        var res = await data.Rooms.FirstOrDefaultAsync(x => x.Id == id);
        return res??new();
    }

    public async Task<List<Room>> GetRooms()
    {
        return await data.Rooms.ToListAsync();
    }

    public async Task<bool> UpdateRoom(Room room)
    {
        var up = await data.Rooms.FirstOrDefaultAsync(x => x.Id == room.Id);
        if(up != null)
        {
            up.Name = room.Name;
            up.Isactive = room.Isactive;
        }
        var res = await data.SaveChangesAsync();
        return res > 0;
    }

}
