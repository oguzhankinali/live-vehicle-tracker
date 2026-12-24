using System.Globalization;
using System.Reflection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using VehicleTracker.Application.Common.Constants;
using VehicleTracker.Application.Common.Validation;
using VehicleTracker.WebApi.Localization;

namespace VehicleTracker.WebApi.Tests;

public sealed class ApiMessagesTests
{
    private readonly StringLocalizer<ApiMessages> _localizer = new(
        new ResourceManagerStringLocalizerFactory(
            Options.Create(new LocalizationOptions()),
            NullLoggerFactory.Instance));

    public static TheoryData<string, string> CodesInEveryCulture()
    {
        var data = new TheoryData<string, string>();

        foreach (var culture in SupportedCultures.All)
        {
            foreach (var code in GetConstants(typeof(ValidationErrorCodes)).Concat(GetConstants(typeof(ApiMessages))))
            {
                data.Add(culture, code);
            }
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(CodesInEveryCulture))]
    public void EveryCode_HasAMessage(string culture, string code)
    {
        CultureInfo.CurrentUICulture = new CultureInfo(culture);

        Assert.False(_localizer[code].ResourceNotFound);
    }

    [Theory]
    [InlineData("en")]
    [InlineData("tr")]
    public void PageSizeMessage_MentionsTheRealLimit(string culture)
    {
        CultureInfo.CurrentUICulture = new CultureInfo(culture);

        Assert.Contains(PagingLimits.MaxPageSize.ToString(), _localizer[ValidationErrorCodes.InvalidPageSize].Value);
    }

    private static IEnumerable<string> GetConstants(Type type) => type
        .GetFields(BindingFlags.Public | BindingFlags.Static)
        .Where(field => field.IsLiteral)
        .Select(field => (string)field.GetRawConstantValue()!);
}
