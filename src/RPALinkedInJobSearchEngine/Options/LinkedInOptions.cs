using RPALinkedInJobSearchEngine.Enums;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RPALinkedInJobSearchEngine.Options;

public class LinkedInOptions
{
    public static string sectionKey = "LinkedIn";

    [Required]
    [Url]
    public string Url { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public LinkedInLoginTypeEnum LoginType { get; set; } = LinkedInLoginTypeEnum.Default;
    [Required]
    public string UserName { get; set; }
    [Required]
    public string Password { get; set; }
}