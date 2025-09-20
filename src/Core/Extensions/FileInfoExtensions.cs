using Microsoft.AspNetCore.StaticFiles;

namespace Core.Extensions;

public static class FileInfoExtensions
{
    public static string GetContentType(this FileInfo file)
    {
        switch (file.Extension.ToUpper())
        {
            case ".JSON":
                return "application/json";
            case ".PDF":
                return "application/pdf";
            case ".PNG":
                return "image/png";
            default:
                if (!new FileExtensionContentTypeProvider().TryGetContentType(file.Name, out var mediaType))
                    throw new NotImplementedException("Unrecognized content type.");
                return mediaType;
        }
    }
}