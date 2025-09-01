using Restaurant.Models;
namespace Restaurant.Models;
public partial class SystemSettings : BaseEntity
{
    public int SystemSettingsId { get; set; }


    public string? SystemSettingLogoImageUrl { get; set; } = null!;
    public string? SystemSettingLogoImageUrl2 { get; set; } = null!;


    public string SystemSettingWelcomeNoteTitle { get; set; } = null!;
    public string SystemSettingWelcomeNoteBreef { get; set; } = null!;
    public string SystemSettingWelcomeNoteDesc { get; set; } = null!;
    public string SystemSettingWelcomeNoteUrl { get; set; } = null!;
    public string? SystemSettingWelcomeNoteImageUrl { get; set; }


    public string SystemSettingCopyright { get; set; } = null!;
    public string SystemSettingMapLocation { get; set; } = null!;


    public bool IsLogoActive { get; set; } = true;
    public bool IsWelcomeActive { get; set; } = true;
    public bool IsGeneralActive { get; set; } = true;


    public bool IsLogoDeleted { get; set; } = false;
    public bool IsWelcomeDeleted { get; set; } = false;
    public bool IsGeneralDeleted { get; set; } = false;
}
