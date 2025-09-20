using System.ComponentModel.DataAnnotations;

namespace Core.Options;

public class SeleniumOptions
{
    public static string sectionKey = "Selenium";

    [Required]
    public string DefaultDownloadFolder { get; set; } = Path.Combine(Path.GetTempPath(), "SeleniumDownloads");
    public string? FolderPath { get; set; } = Path.GetDirectoryName(Directory.GetCurrentDirectory());
    public string? FolderPicture { get; set; }
}