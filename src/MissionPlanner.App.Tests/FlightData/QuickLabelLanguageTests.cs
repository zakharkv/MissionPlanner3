using System.Reflection;
using MissionPlanner.App.Core.Localization;
using MissionPlanner.App.Core.ViewModels.FlightData;
using MissionPlanner.Attributes;
using MissionPlanner.Utilities;

namespace MissionPlanner.App.Tests.FlightData;

/// <summary>
/// The Quick tiles' names follow the app's language, not the system's: CurrentState's [DisplayText]
/// translates itself into the system language (L10NU), so the tiles take the English text instead.
/// </summary>
[TestClass]
public class QuickLabelLanguageTests
{
    [TestMethod]
    public void LabelIsTheEnglishTextEvenWhenTheSystemLanguageTranslatesIt()
    {
        // what L10NU holds on a Ukrainian Windows
        var had = L10NU.strings.TryGetValue("Altitude (alt)", out var before);
        L10NU.strings["Altitude (alt)"] = "Висота (alt)";
        try
        {
            var attribute = typeof(CurrentState).GetProperty("alt")!.GetCustomAttribute<DisplayTextAttribute>()!;
            Assert.AreEqual("Висота (alt)", attribute.Text, "the attribute itself follows the system language");

            var field = QuickValueCatalog.Describe("alt");
            Assert.AreEqual("Altitude", field.Label);
            Assert.AreEqual("Altitude (alt)", attribute.EnglishText);
        }
        finally
        {
            if (had)
                L10NU.strings["Altitude (alt)"] = before!;
            else
                L10NU.strings.Remove("Altitude (alt)");
        }
    }

    [TestMethod]
    public void ReadsLabelsWithoutUnitsAndSkipsFieldCaptionsAndComments()
    {
        const string text = "﻿# a comment\r\n" +
                            "roll.Field=(fieldName) (крен)\r\n" +
                            "Roll (deg)=Крен (deg)\r\n" +
                            "\r\n" +
                            "Ground Speed (speed)=Шляхова швидкість (speed)\r\n" +
                            "Untouched (m)=Untouched (m)\r\n" +
                            "a=b=c\r\n" +
                            "No unit=Без одиниць\n";

        var names = DisplayTextTranslations.Read(text);

        Assert.AreEqual(3, names.Count);
        Assert.AreEqual("Крен", names["Roll"]);
        Assert.AreEqual("Шляхова швидкість", names["Ground Speed"]);
        Assert.AreEqual("Без одиниць", names["No unit"]);
    }

    [TestMethod]
    public void UkrainianTableTranslatesTheTileNames()
    {
        var dir = Path.Combine(Repo(), "src", "MissionPlanner.App", "Localization");
        var loc = new Localizer(new DirectoryTranslationSource(dir));
        loc.SetLanguage("uk", save: false);

        // the default tiles, from Mission Planner's own translations (ExtLibs/Utilities/Resources/strings_uk.txt);
        // the sixth, "Dist to MAV", is the app's own name and has no translation yet
        foreach (var name in new[] { "alt", "groundspeed", "wp_dist", "yaw", "verticalspeed" })
        {
            var label = QuickValueCatalog.Describe(name).Label;
            Assert.AreNotEqual(label, loc.Tr(label), $"{name} \"{label}\" has no Ukrainian translation");
        }

        loc.SetLanguage("en-US", save: false);
        Assert.AreEqual("Altitude", loc.Tr(QuickValueCatalog.Describe("alt").Label));
    }

    private static string Repo()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "src", "Directory.Build.props")))
            dir = dir.Parent;
        Assert.IsNotNull(dir, "repository root not found above the test output");
        return dir.FullName;
    }
}
