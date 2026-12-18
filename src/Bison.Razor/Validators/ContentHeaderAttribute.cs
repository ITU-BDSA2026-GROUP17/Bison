using System.ComponentModel.DataAnnotations;

namespace Bison.Razor.Validators;

/// <summary>
/// Inspired by https://stackoverflow.com/a/37638328.
/// <br/> It is an attribute, so it can be used in input models.
/// </summary>
/// <param name="contentTypes">What content types are allowed</param>

// This validator will ensure any uploaded file is of
// at least one of the given content types.
[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
public class ContentHeaderAttribute(string contentTypes) : ValidationAttribute
{
    private List<string> AllowedContentTypes { get; set; } = [.. contentTypes.Split([','], StringSplitOptions.RemoveEmptyEntries)];

    public override bool IsValid(object? value)
    {
        return value is not IFormFile file || AllowedContentTypes.Any(ct => ct == file.ContentType);
    }
}
