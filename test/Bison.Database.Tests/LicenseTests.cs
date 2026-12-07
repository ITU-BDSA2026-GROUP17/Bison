namespace Bison.Database.Tests;

using Bison.Models;

public class LicenseTests
{
    static readonly (License, string, string)[] list = new (License, string, string)[]
    {
        (License.by, "CC-BY 4.0", "Creative Commons — Attribution"),
        (License.by_nc, "CC-BY-NC 4.0", "Creative Commons — Attribution and Non-Commercial"),
        (License.by_nc_nd, "CC-BY-NC-ND 4.0", "Creative Commons — Attribution, Non-Commercial, and No Derivatives"),
        (License.by_nc_sa, "CC-BY-NC-SA 4.0", "Creative Commons — Attribution, Non-Commercial, and Share Alike"),
        (License.by_nd, "CC-BY-ND 4.0", "Creative Commons — Attribution and No Derivatives"),
        (License.by_sa, "CC-BY-SA 4.0", "Creative Commons — Attribution and Share Alike")
    };

    [Fact]
    public static void ToNameDescriptionStringTest()
    {
        foreach (var license in list)
        {
            license.Item1.ToNameString().Should().Be(license.Item2);
            license.Item1.ToDescriptionString().Should().Be(license.Item3);
        }

    }

    [Fact]
    public static void NameListTest()
    {
        var nameList = EnumExtensions.NameList();
        nameList.Count().Should().Be(list.Length);
        for (int i = 0; i < nameList.Count(); i++)
        {
            nameList[i].Should().Be(list[i].Item2);
        }
    }

    [Fact]
    public static void DescriptionListTest()
    {
        var descriptionList = EnumExtensions.DescriptionList();
        descriptionList.Count().Should().Be(list.Length);
        for (int i = 0; i < descriptionList.Count(); i++)
        {
            descriptionList[i].Should().Be(list[i].Item3);
        }
    }

}
