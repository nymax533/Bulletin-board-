using Bulletin_board_Frontend.Models;
using Bulletin_board_Frontend.Services;
using Microsoft.AspNetCore.Mvc;

namespace Bulletin_board_Frontend.Controllers;

public class AnnouncementsController : Controller
{
    private readonly IAnnouncementApiService _apiService;

    public AnnouncementsController(IAnnouncementApiService apiService)
    {
        _apiService = apiService;
    }

  
    public async Task<IActionResult> Index()
    {
        var announcements = await _apiService.GetAllAsync();
        return View(announcements);
    }

   
    public async Task<IActionResult> Details(int id)
    {
        var announcement = await _apiService.GetByIdAsync(id);
        if (announcement == null)
            return NotFound();

        return View(announcement);
    }

    
    public IActionResult Create()
    {
        return View(new AnnouncementCreateViewModel { Status = true });
    }

    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AnnouncementCreateViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var success = await _apiService.CreateAsync(model);
        if (success)
            return RedirectToAction(nameof(Index));

        ModelState.AddModelError(string.Empty, "Помилка при створенні оголошення.");
        return View(model);
    }

    
    public async Task<IActionResult> Edit(int id)
    {
        var announcement = await _apiService.GetByIdAsync(id);
        if (announcement == null)
            return NotFound();

        var model = new AnnouncementUpdateViewModel
        {
            Id = announcement.Id,
            Title = announcement.Title,
            Description = announcement.Description,
            Status = announcement.Status,
            Category = announcement.Category,
            SubCategory = announcement.SubCategory
        };

        return View(model);
    }

    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AnnouncementUpdateViewModel model)
    {
        if (id != model.Id) return BadRequest();

        if (!ModelState.IsValid)
            return View(model);

        var success = await _apiService.UpdateAsync(id, model);
        if (success)
            return RedirectToAction(nameof(Index));

        ModelState.AddModelError(string.Empty, "Помилка при оновленні оголошення.");
        return View(model);
    }

    
    public async Task<IActionResult> Delete(int id)
    {
        var announcement = await _apiService.GetByIdAsync(id);
        if (announcement == null)
            return NotFound();

        return View(announcement);
    }

    
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _apiService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
