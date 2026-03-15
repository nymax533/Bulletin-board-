using Bulletin_board_API.Models;

namespace Bulletin_board_API.Repositories;

public interface IAnnouncementRepository
{
    Task<IEnumerable<Announcement>> GetAllAsync();
    Task<Announcement?> GetByIdAsync(int id);
    Task<int> CreateAsync(Announcement announcement);
    Task<bool> UpdateAsync(Announcement announcement);
    Task<bool> DeleteAsync(int id);
}
