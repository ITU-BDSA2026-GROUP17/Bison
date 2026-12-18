using System.ComponentModel.DataAnnotations;

namespace Bison.Razor.Validators;

/// <summary>
/// Inspired by https://stackoverflow.com/a/37638328.
/// <br/> It is an attribute, so it can be used in input models.
/// </summary>
/// <param name="maxFileSize">Max size of a file.</param>

// This validator will ensure any uploaded file is not bigger than
// given max file size.
[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
public class FileSizeAttribute(long maxFileSize) : ValidationAttribute
{
    private readonly long _maxFileSize = maxFileSize;

    public override bool IsValid(object? value)
    {
        return value is not IFormFile file || file.Length <= _maxFileSize;
    }
}
