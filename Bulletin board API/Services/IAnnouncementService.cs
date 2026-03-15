using Bulletin_board_API.DTOs;
using Bulletin_board_API.Models;

namespace Bulletin_board_API.Services;

public interface IAnnouncementService
{
    Task<IEnumerable<AnnouncementResponseDto>> GetAllAsync();
    Task<AnnouncementResponseDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(AnnouncementCreateDto dto);
    Task<bool> UpdateAsync(int id, AnnouncementUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}
