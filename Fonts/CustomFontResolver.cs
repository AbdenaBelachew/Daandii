using PdfSharp.Fonts;
using System.IO;

namespace Daandii.Fonts
{
    public class CustomFontResolver : IFontResolver
    {
        public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
        {
            if (familyName.Equals("Arial", StringComparison.OrdinalIgnoreCase))
            {
                return new FontResolverInfo("Arial", isBold, isItalic);
            }
            return new FontResolverInfo("Arial");
        }

        public byte[] GetFont(string faceName)
        {
            if (faceName.Equals("Arial"))
            {
                var fontPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Fonts", "arial.ttf");
                if (!File.Exists(fontPath))
                {
                    throw new FileNotFoundException($"Font file not found at {fontPath}");
                }
                return File.ReadAllBytes(fontPath);
            }
            throw new ArgumentException($"No font data available for faceName '{faceName}'");
        }
    }
}