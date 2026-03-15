using Bulletin_board_API.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Bulletin_board_API.Repositories;

public class AnnouncementRepository : IAnnouncementRepository
{
    private readonly string _connectionString;

    public AnnouncementRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
    }

    public async Task<IEnumerable<Announcement>> GetAllAsync()
    {
        await using var connection = new SqlConnection(_connectionString);
        return await connection.QueryAsync<Announcement>(
            "sp_GetAllAnnouncements", 
            commandType: CommandType.StoredProcedure);
    }
    public async Task<Announcement?> GetByIdAsync(int id)
    {
        await using var connection = new SqlConnection(_connectionString);
        return await connection.QueryFirstOrDefaultAsync<Announcement>(
            "sp_GetAnnouncementById", 
            new { Id = id }, 
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> CreateAsync(Announcement announcement)
    {
        await using var connection = new SqlConnection(_connectionString);
        return await connection.ExecuteScalarAsync<int>(
            "sp_CreateAnnouncement", 
            new 
            { 
                announcement.Title, 
                announcement.Description, 
                announcement.Status, 
                announcement.Category, 
                announcement.SubCategory 
            }, 
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> UpdateAsync(Announcement announcement)
    {
        await using var connection = new SqlConnection(_connectionString);
        var affectedRows = await connection.ExecuteScalarAsync<int>(
            "sp_UpdateAnnouncement", 
            new 
            { 
                announcement.Id,
                announcement.Title, 
                announcement.Description, 
                announcement.Status, 
                announcement.Category, 
                announcement.SubCategory 
            }, 
            commandType: CommandType.StoredProcedure);

        return affectedRows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var connection = new SqlConnection(_connectionString);
        var affectedRows = await connection.ExecuteScalarAsync<int>(
            "sp_DeleteAnnouncement", 
            new { Id = id }, 
            commandType: CommandType.StoredProcedure);

        return affectedRows > 0;
    }
}
