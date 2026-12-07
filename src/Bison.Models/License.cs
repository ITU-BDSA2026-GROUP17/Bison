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

public static class EnumExtensions
{
    public static string? ToNameString(this License? license)
    {
        if (license is null)
        {
            return null;
        }

        Type typeOfEnum = license.GetType();
        var licenseString = license.ToString();

        var fi = typeOfEnum.GetField(licenseString!);

        var attr = (NameAttribute?)fi!.GetCustomAttributes(typeof(NameAttribute), false).FirstOrDefault();

        string val = attr!.Name;
        return val!;

    }
    public static string ToNameString(this License license)
    {
        Type typeOfEnum = license.GetType();
        var licenseString = license.ToString();

        var fi = typeOfEnum.GetField(licenseString!);

        var attr = (NameAttribute?)fi!.GetCustomAttributes(typeof(NameAttribute), false).FirstOrDefault();

        string val = attr!.Name;
        return val!;

    }
    public static List<string> NameList()
    {
        List<string> names = [];
        foreach (var value in Enum.GetValues<License>().ToList())
        {
            var name = value.ToNameString();
            if (name is not null)
            {
                names.Add(name);
            }
        }
        return names;
    }
    public static string? ToDescriptionString(this License? license)
    {
        if (license is null)
        {
            return null;
        }

        Type typeOfEnum = license.GetType();
        var licenseString = license.ToString();

        var fi = typeOfEnum.GetField(licenseString!);

        var attr = (DescriptionAttribute?)fi!.GetCustomAttributes(typeof(DescriptionAttribute), false).FirstOrDefault();

        string val = attr!.Description;
        return val!;
    }
    public static string ToDescriptionString(this License license)
    {
        Type typeOfEnum = license.GetType();
        var licenseString = license.ToString();

        var fi = typeOfEnum.GetField(licenseString!);

        var attr = (DescriptionAttribute?)fi!.GetCustomAttributes(typeof(DescriptionAttribute), false).FirstOrDefault();

        string val = attr!.Description;
        return val!;
    }

    public static List<string> DescriptionList()
    {
        List<string> descriptions = [];
        foreach (var value in Enum.GetValues<License>().ToList())
        {
            var description = value.ToDescriptionString();
            if (description is not null)
            {
                descriptions.Add(description);
            }
        }
        return descriptions;
    }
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
        if (obj is NameAttribute nameAttribute)
        {
            return nameAttribute.Name == Name;
        }

        return false;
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




