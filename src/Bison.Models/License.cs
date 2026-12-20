namespace Bison.Models;

using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

/// <summary>
/// Each license must have a name and description.
/// <br/> All licenses are creative commons licenses as described here: https://creativecommons.org/share-your-work/use-remix/cc-licenses/.
/// </summary>
public enum License
{
    /// <summary>
    /// Creative Commons License: Attribution
    /// </summary>
    [Name("CC-BY 4.0")]
    [Description("Creative Commons — Attribution")]
    by,
    /// <summary>
    /// Creative Commons License: Attribution and Non-Commercial
    /// </summary>
    [Name("CC-BY-NC 4.0")]
    [Description("Creative Commons — Attribution and Non-Commercial")]
    by_nc,
    /// <summary>
    /// Creative Commons License: Attribution, Non-Commercial, and No Derivatives
    /// </summary>
    [Name("CC-BY-NC-ND 4.0")]
    [Description("Creative Commons — Attribution, Non-Commercial, and No Derivatives")]
    by_nc_nd,
    /// <summary>
    /// Creative Commons License: Attribution, Non-Commercial, and Share Alike
    /// </summary>
    [Name("CC-BY-NC-SA 4.0")]
    [Description("Creative Commons — Attribution, Non-Commercial, and Share Alike")]
    by_nc_sa,
    /// <summary>
    /// Creative Commons License: Attribution and No Derivatives
    /// </summary>
    [Name("CC-BY-ND 4.0")]
    [Description("Creative Commons — Attribution and No Derivatives")]
    by_nd,
    /// <summary>
    /// Creative Commons License: Attribution and Share Alike
    /// </summary>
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
/// Designed based off of System.ComponentModel.DescriptionAttribute.
/// </summary>
/// <param name="name">The name of the License.</param> 
[AttributeUsage(AttributeTargets.All)]
public class NameAttribute(string name) : Attribute
{
    /// <summary>
    /// Specifies the default value for the System.ComponentModel.DescriptionAttribute,
    /// which is an empty string (""). This static field is read-only.
    /// </summary>
    public static readonly NameAttribute Default = new();

    /// <summary>
    /// Gets the name stored in this attribute.
    /// </summary>
    public virtual string Name => NameValue;

    /// <summary>
    /// Gets or sets the string stored as the name. Always requires a name value.
    /// </summary>
    protected string NameValue { get; set; } = name;

    /// <summary>
    /// Initializes a new instance of the NameAttribute class with no parameters.
    /// </summary>
    public NameAttribute()
        : this(string.Empty)
    {
    }
    /// <summary>
    /// Returns whether the value of the given object is equal to the current NameAttribute.
    /// </summary>
    /// <param name="obj">The object to compare against this NameAttribute.</param>
    /// <returns>True, if equal. False, otherwise.</returns>
    public override bool Equals([NotNullWhen(true)] object? obj)
    {
        return obj is NameAttribute nameAttribute && nameAttribute.Name == Name;
    }

    /// <summary>
    /// Returns the hash code for this instance.
    /// </summary>
    /// <returns>A 32-bit signed integer hash code.</returns>
    public override int GetHashCode()
    {
        return Name?.GetHashCode() ?? 0;
    }
    /// <summary>
    /// Returns a value indicating whether this is the default NameAttribute instance.
    /// </summary>
    /// <returns>True, if this is the default NameAttribute instance. False, otherwise.</returns>
    public override bool IsDefaultAttribute()
    {
        return Equals(Default);
    }
}
