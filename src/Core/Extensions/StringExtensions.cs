using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Core.Extensions;

public static class StringExtensions
{
    public static Uri ToUrl(this string url)
    {
        return new Uri(url);
    }

    public static string RemoveNonNumeric(this string numbers)
    {
        return !string.IsNullOrEmpty(numbers)
            ? Regex.Replace(numbers, @"\D", "")
            : String.Empty;
    }

    public static string NormalizeFileName(this string filename, string replacementChar = "")
    {
        foreach (var invalidChar in Path.GetInvalidFileNameChars())
        {
            filename = filename.Replace(invalidChar.ToString(), replacementChar);
        }
        return filename;
    }

    public static string? RemoveMultipleWhiteSpaces(this string text)
    {
        return Regex.Replace(text, @"\s+", " ").Trim();
    }

    public static string RemoveHtmlTags(this string text)
    {
        if (string.IsNullOrEmpty(text))
            return text;
        return Regex.Replace(text, @"<.*?>", String.Empty);
    }

    public static string RemoveMultipleBreackLines(this string text)
    {
        return Regex.Replace(text, @"[\r\n]{2,}", "\n");
    }

    public static DateTime? ExtractFileTime(this string fileName)
    {
        var pattern = @"\d{18}";
        if (Regex.IsMatch(fileName, pattern) && long.TryParse(Regex.Match(fileName, pattern).ToString(), out var timeSpan))
        {
            var fileTime = DateTime.FromFileTime(timeSpan);
            return fileTime;
        }

        return null;
    }

    public static string? FileToBase64(this string filePath)
    {
        if (File.Exists(filePath))
        {
            return Convert.ToBase64String(File.ReadAllBytes(filePath));
        }

        return null;
    }

    public static string RemoveDiacritics(this string text)
    {
        var normalizedString = text.Normalize(NormalizationForm.FormD);
        var stringBuilder = new StringBuilder();

        foreach (var c in normalizedString)
        {
            var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
            if (unicodeCategory != UnicodeCategory.NonSpacingMark)
            {
                stringBuilder.Append(c);
            }
        }

        return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
    }

    public static TData? DeserializeJsonFile<TData>(this string filePath)
    {
        try
        {
            using (StreamReader r = new StreamReader(filePath))
            {
                string json = r.ReadToEnd();
                return JsonSerializer.Deserialize<TData>(json);
            }
        }
        catch (Exception e)
        {
        }
        return default;
    }

    public static IEnumerable<string> SplitMaxLength(this string text, int maxLength, char? orSplitAtCharBeforeMaxLength = null)
    {
        var textLength = text.Length;

        if (textLength > maxLength)
        {
            var splitedText = new List<string>();
            var startIndex = 0;
            var length = maxLength;

            do
            {
                var subStr = text.Substring(startIndex, length);

                if (orSplitAtCharBeforeMaxLength.HasValue)
                {
                    if (subStr.IndexOf(orSplitAtCharBeforeMaxLength.Value) > 0 && (length + startIndex) < textLength)
                    {
                        length = subStr.LastIndexOf(orSplitAtCharBeforeMaxLength.Value) + 1;
                        subStr = text.Substring(startIndex, length);
                    }
                }

                splitedText.Add(subStr);
                startIndex += length;
                length = (startIndex + maxLength) < textLength ? (startIndex + maxLength) : (textLength - startIndex);
            } while (length > 0);

            return splitedText;
        }

        return new List<string>() { text };
    }

    public static string StringTruncateMaxLength(this string text, int maxLength)
    {
        return text.Length < maxLength ? text : text.Substring(0, maxLength);
    }

    public static string RemoveSpecialCharacters(this string text, string by = "")
    {
        return Regex.Replace(text, @"[^\p{L}\p{N}\s]+", by);
    }
}
