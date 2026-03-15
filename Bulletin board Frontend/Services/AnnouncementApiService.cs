using Bulletin_board_Frontend.Models;

namespace Bulletin_board_Frontend.Services;

public class AnnouncementApiService : IAnnouncementApiService
{
    private readonly HttpClient _httpClient;

    public AnnouncementApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<AnnouncementViewModel>> GetAllAsync()
    {
        var response = await _httpClient.GetAsync("api/announcements");
        if (!response.IsSuccessStatusCode)
            return Enumerable.Empty<AnnouncementViewModel>();
            
        var announcements = await response.Content.ReadFromJsonAsync<IEnumerable<AnnouncementViewModel>>();
        return announcements ?? Enumerable.Empty<AnnouncementViewModel>();
    }

    public async Task<AnnouncementViewModel?> GetByIdAsync(int id)
    {
        var response = await _httpClient.GetAsync($"api/announcements/{id}");
        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<AnnouncementViewModel>();
    }

    public async Task<bool> CreateAsync(AnnouncementCreateViewModel model)
    {
        var response = await _httpClient.PostAsJsonAsync("api/announcements", model);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateAsync(int id, AnnouncementUpdateViewModel model)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/announcements/{id}", model);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/announcements/{id}");
        return response.IsSuccessStatusCode;
    }
}
