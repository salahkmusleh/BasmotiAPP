using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Areas.Admin.ViewModels;
using Restaurant.Models.Repositories;
using Restaurant.Models;
using System.Security.Claims;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;

[Authorize]
[Area("Admin")]
public class SystemSettingsController : Controller
{
    private readonly IRepository<SystemSettings> _systemSettings;
    public IHostingEnvironment Host { get; }

    public SystemSettingsController(IRepository<SystemSettings> systemSettings, IHostingEnvironment host)
    {
        _systemSettings = systemSettings;
        Host = host;
    }

    public IActionResult Index()
    {
        var data = _systemSettings.View();
        return View(data);
    }

    [HttpPost]
    public IActionResult ToggleStatus(int id)
    {
        try
        {

            _systemSettings.Active(id);
            return RedirectToAction(nameof(Index));
        }
        catch
        {
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        var setting = _systemSettings.Find(id);
        if (setting == null) return RedirectToAction(nameof(Index));

        _systemSettings.Delete(id, null);
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(SystemSettingsModel collection)
    {
        if (!ModelState.IsValid)
            return View(collection);

        var newSetting = new SystemSettings
        {
            SystemSettingCopyright = collection.SystemSettingCopyright,
            SystemSettingLogoImageUrl = SaveImage(collection.FileLogo1),
            SystemSettingLogoImageUrl2 = SaveImage(collection.FileLogo2),
            SystemSettingWelcomeNoteTitle = collection.SystemSettingWelcomeNoteTitle,
            SystemSettingWelcomeNoteBreef = collection.SystemSettingWelcomeNoteBreef,
            SystemSettingWelcomeNoteDesc = collection.SystemSettingWelcomeNoteDesc,
            SystemSettingWelcomeNoteUrl = collection.SystemSettingWelcomeNoteUrl,
            SystemSettingWelcomeNoteImageUrl = SaveImage(collection.FileWelcomeImage),
            SystemSettingMapLocation = collection.SystemSettingMapLocation,
            IsActive = true,
            CreateUser = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "Test",
            CreateDate = DateTime.Now
        };

        _systemSettings.Add(newSetting);
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Edit(int id)
    {
        var data = _systemSettings.Find(id);
        if (data == null) return RedirectToAction(nameof(Index));

        var model = new SystemSettingsModel
        {
            SystemSettingsId = data.SystemSettingsId,
            SystemSettingLogoImageUrl = data.SystemSettingLogoImageUrl,
            SystemSettingLogoImageUrl2 = data.SystemSettingLogoImageUrl2,
            SystemSettingWelcomeNoteImageUrl = data.SystemSettingWelcomeNoteImageUrl,
            SystemSettingCopyright = data.SystemSettingCopyright,
            SystemSettingWelcomeNoteTitle = data.SystemSettingWelcomeNoteTitle,
            SystemSettingWelcomeNoteBreef = data.SystemSettingWelcomeNoteBreef,
            SystemSettingWelcomeNoteDesc = data.SystemSettingWelcomeNoteDesc,
            SystemSettingWelcomeNoteUrl = data.SystemSettingWelcomeNoteUrl,
            SystemSettingMapLocation = data.SystemSettingMapLocation,
            IsActive = data.IsActive
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, SystemSettingsModel collection)
    {
        if (!ModelState.IsValid)
            return View(collection);

        var data = _systemSettings.Find(id);
        if (data == null) return RedirectToAction(nameof(Index));

        data.SystemSettingCopyright = collection.SystemSettingCopyright;
        data.SystemSettingLogoImageUrl = collection.FileLogo1 != null ? SaveImage(collection.FileLogo1) : data.SystemSettingLogoImageUrl;
        data.SystemSettingLogoImageUrl2 = collection.FileLogo2 != null ? SaveImage(collection.FileLogo2) : data.SystemSettingLogoImageUrl2;
        data.SystemSettingWelcomeNoteImageUrl = collection.FileWelcomeImage != null ? SaveImage(collection.FileWelcomeImage) : data.SystemSettingWelcomeNoteImageUrl;
        data.SystemSettingWelcomeNoteTitle = collection.SystemSettingWelcomeNoteTitle;
        data.SystemSettingWelcomeNoteBreef = collection.SystemSettingWelcomeNoteBreef;
        data.SystemSettingWelcomeNoteDesc = collection.SystemSettingWelcomeNoteDesc;
        data.SystemSettingWelcomeNoteUrl = collection.SystemSettingWelcomeNoteUrl;
        data.SystemSettingMapLocation = collection.SystemSettingMapLocation;
        data.EditUser = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "Test";
        data.EditDate = DateTime.Now;

        _systemSettings.Update(id, data);
        return RedirectToAction(nameof(Index));
    }

    private string SaveImage(IFormFile uploadedFile)
    {
        if (uploadedFile == null) return null;

        string imagePath = Path.Combine(Host.WebRootPath, "Admin/Images");
        FileInfo f1 = new FileInfo(uploadedFile.FileName);

        string imageName = "Image_" + Guid.NewGuid() + f1.Extension;
        string fullPath = Path.Combine(imagePath, imageName);

        using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            uploadedFile.CopyTo(stream);
        }

        return imageName;
    }
}
