using System.ComponentModel.DataAnnotations;

namespace Bison.Razor.Validators;

// inspirated by https://stackoverflow.com/a/37638328
// 
// this validator will ensure any uploaded file is of
// at least one of the given content types
// it is an attribute, so we can use it in input models

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
public class ContentHeaderAttribute(string contentTypes) : ValidationAttribute
{
    private List<string> AllowedContentTypes { get; set; } = [.. contentTypes.Split([','], StringSplitOptions.RemoveEmptyEntries)];

    public override bool IsValid(object? value)
    {
        return value is not IFormFile file || AllowedContentTypes.Any(ct => ct == file.ContentType);
    }
}
