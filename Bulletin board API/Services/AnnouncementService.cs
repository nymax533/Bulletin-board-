using Bulletin_board_API.DTOs;
using Bulletin_board_API.Models;
using Bulletin_board_API.Repositories;

namespace Bulletin_board_API.Services;

public class AnnouncementService : IAnnouncementService
{
    private readonly IAnnouncementRepository _repository;

    public AnnouncementService(IAnnouncementRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<AnnouncementResponseDto>> GetAllAsync()
    {
        var announcements = await _repository.GetAllAsync();
        return announcements.Select(a => new AnnouncementResponseDto
        {
            Id = a.Id,
            Title = a.Title,
            Description = a.Description,
            CreatedDate = a.CreatedDate,
            Status = a.Status,
            Category = a.Category,
            SubCategory = a.SubCategory
        });
    }

    public async Task<AnnouncementResponseDto?> GetByIdAsync(int id)
    {
        var announcement = await _repository.GetByIdAsync(id);
        if (announcement is null)
        {
            return null;
        }

        return new AnnouncementResponseDto
        {
            Id = announcement.Id,
            Title = announcement.Title,
            Description = announcement.Description,
            CreatedDate = announcement.CreatedDate,
            Status = announcement.Status,
            Category = announcement.Category,
            SubCategory = announcement.SubCategory
        };
    }

    public Task<int> CreateAsync(AnnouncementCreateDto dto)
    {
        var announcement = new Announcement
        {
            Title       = dto.Title,
            Description = dto.Description,
            Status      = dto.Status,
            Category    = dto.Category,
            SubCategory = dto.SubCategory
        };
        return _repository.CreateAsync(announcement);
    }

    public Task<bool> UpdateAsync(int id, AnnouncementUpdateDto dto)
    {
        var announcement = new Announcement
        {
            Id          = id,
            Title       = dto.Title,
            Description = dto.Description,
            Status      = dto.Status,
            Category    = dto.Category,
            SubCategory = dto.SubCategory
        };
        return _repository.UpdateAsync(announcement);
    }

    public Task<bool> DeleteAsync(int id) =>
        _repository.DeleteAsync(id);
}
