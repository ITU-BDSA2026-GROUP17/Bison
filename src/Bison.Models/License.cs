namespace Bison.Models;

using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

/// <summary>
/// Each license must have a name and description.
/// <br/> All licenses are creative commons licenses as described here: https://creativecommons.org/share-your-work/use-remix/cc-licenses/.
/// </summary>
public enum License
{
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

/// <summary>
/// Functions to access the name and description attributes of the license enums.
/// </summary>
public static class LicenseExtensions
{
    /// <summary>
    /// For nullable license. 
    /// <br/> If not null, runs <see cref="ToNameString(License)"/>.
    /// </summary>
    /// <returns>Null if the license is null, else the name attribute of the license as a string.</returns>
    [return: NotNullIfNotNull(nameof(license))]
    public static string? ToNameString(this License? license)
    {
        return license is License license1 ? license1.ToNameString() : null;
    }
    /// <summary>
    /// For non-nullable licenses.
    /// </summary>
    /// <returns>The name attribute of the license as a string.</returns>
    public static string ToNameString(this License license)
    {
        var licenseString = license.ToString();
        var fi = license.GetType().GetField(licenseString)!;

        var attr = (NameAttribute)fi.GetCustomAttributes(typeof(NameAttribute), false).First();
        return attr.Name;
    }

    /// <summary>
    /// For nullable license. 
    /// <br/>If not null, runs <see cref="ToDescriptionString(License)"/>.
    /// </summary>
    /// <returns>Null if the license is null, else the description attribute of the license as a string.</returns>
    [return: NotNullIfNotNull(nameof(license))]
    public static string? ToDescriptionString(this License? license)
    {
        return license is License license1 ? license1.ToDescriptionString() : null;
    }
    /// <summary>
    /// For non-nullable licenses.
    /// </summary>
    /// <returns>The description attribute of the license as a string.</returns>
    public static string ToDescriptionString(this License license)
    {
        var licenseString = license.ToString();
        var fi = license.GetType().GetField(licenseString)!;

        var attr = (DescriptionAttribute)fi.GetCustomAttributes(typeof(DescriptionAttribute), false).First();
        return attr.Description;
    }

    /// <returns> A list of all licenses' name attributes as strings.</returns>
    public static IList<string> NameList() =>
        [.. Enum.GetValues<License>().Select(v => v.ToNameString())];
    /// <returns> A list of all licenses' description attributes as strings.</returns>
    public static IList<string> DescriptionList() =>
        [.. Enum.GetValues<License>().Select(v => v.ToDescriptionString())];
}

/// <summary>
/// Custom name attribute for the License enum.
/// Designed based off of the Description attribute provided by System.ComponentModel.
/// </summary>
/// <param name="name">The name of the License.</param> 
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
