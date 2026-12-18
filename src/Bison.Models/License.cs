namespace Bison.Models;

using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

public enum License
{
    // All fields must have a name and description.
    [Name("CC-BY 4.0")]
    [Description("Creative Commons — Attribution")]
    by,
    [Name("CC-BY-NC 4.0")]
    [Description("Creative Commons — Attribution and Non-Commercial")]
    by_nc,
    [Name("CC-BY-NC-ND 4.0")]
    [Description("Creative Commons — Attribution, Non-Commercial, and No Derivatives")]
    by_nc_nd,
    [Name("CC-BY-NC-SA 4.0")]
    [Description("Creative Commons — Attribution, Non-Commercial, and Share Alike")]
    by_nc_sa,
    [Name("CC-BY-ND 4.0")]
    [Description("Creative Commons — Attribution and No Derivatives")]
    by_nd,
    [Name("CC-BY-SA 4.0")]
    [Description("Creative Commons — Attribution and Share Alike")]
    by_sa
}

public static class LicenseExtensions
{
    [return: NotNullIfNotNull(nameof(license))]
    public static string? ToNameString(this License? license)
    {
        return license is License license1 ? license1.ToNameString() : null;
    }
    public static string ToNameString(this License license)
    {
        var licenseString = license.ToString();
        var fi = license.GetType().GetField(licenseString)!;

        var attr = (NameAttribute)fi.GetCustomAttributes(typeof(NameAttribute), false).First();
        return attr.Name;
    }
    [return: NotNullIfNotNull(nameof(license))]
    public static string? ToDescriptionString(this License? license)
    {
        return license is License license1 ? license1.ToDescriptionString() : null;
    }
    public static string ToDescriptionString(this License license)
    {
        var licenseString = license.ToString();
        var fi = license.GetType().GetField(licenseString)!;

        var attr = (DescriptionAttribute)fi.GetCustomAttributes(typeof(DescriptionAttribute), false).First();
        return attr.Description;
    }

    public static IList<string> NameList() =>
        [.. Enum.GetValues<License>().Select(v => v.ToNameString())];
    public static IList<string> DescriptionList() =>
        [.. Enum.GetValues<License>().Select(v => v.ToDescriptionString())];
}

[AttributeUsage(AttributeTargets.All)]
public class NameAttribute(string name) : Attribute
{
    public static readonly NameAttribute Default = new();

    public virtual string Name => NameValue;

    protected string NameValue { get; set; } = name;

    public NameAttribute()
        : this(string.Empty)
    {
    }
    public override bool Equals([NotNullWhen(true)] object? obj)
    {
        return obj is NameAttribute nameAttribute && nameAttribute.Name == Name;
    }

    public override int GetHashCode()
    {
        return Name?.GetHashCode() ?? 0;
    }
    public override bool IsDefaultAttribute()
    {
        return Equals(Default);
    }
}
