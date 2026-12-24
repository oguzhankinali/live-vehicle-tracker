using System.Globalization;
using System.Text;

namespace VehicleTracker.Application.Common.Extensions;

public static class SearchTextExtensions
{
    /// <summary>
    /// Lower case without diacritics, so that "bodo" finds "Bodø" on a keyboard without Norwegian letters.
    /// </summary>
    public static string ToSearchText(this string value)
    {
        var letters = value
            .Normalize(NormalizationForm.FormD)
            .Where(letter => CharUnicodeInfo.GetUnicodeCategory(letter) != UnicodeCategory.NonSpacingMark)
            .ToArray();

        // These two are letters of their own and have no decomposed form.
        return new string(letters).ToLowerInvariant().Replace('ø', 'o').Replace("æ", "ae");
    }
}
