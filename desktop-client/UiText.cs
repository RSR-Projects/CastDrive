using System.Globalization;
using System.IO;
using System.Windows;

namespace CastDrivePC;

internal static class UiText
{
    private static readonly string Preference = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "CastDrive", "language.txt");

    private static ResourceDictionary? _languageResources;

    internal static string Language { get; private set; } = "en";
    internal static string LanguagePreference { get; private set; } = "system";

    internal static string ResolveLanguage(string preference, CultureInfo systemLanguage)
    {
        if (preference is "en" or "zh-CN") return preference;

        // The official build currently supports Simplified Chinese, not Traditional Chinese.
        for (var locale = systemLanguage; !string.IsNullOrEmpty(locale.Name); locale = locale.Parent)
        {
            if (locale.Name is "zh-CN" or "zh-SG" or "zh-Hans") return "zh-CN";
        }
        return "en";
    }

    internal static string ReadPreference(string path)
    {
        try
        {
            string value = File.ReadAllText(path).Trim();
            if (value is "en" or "zh-CN" or "system") return value;
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }

        return "system";
    }

    internal static void Initialize()
    {
        LanguagePreference = ReadPreference(Preference);
        ApplyLanguage(ResolveLanguage(LanguagePreference, CultureInfo.CurrentUICulture));
    }

    internal static void ApplyLanguage(string language)
    {
        var dictionary = new ResourceDictionary
        {
            Source = new Uri($"pack://application:,,,/CastDrivePC;component/Languages/{language}.xaml", UriKind.Absolute)
        };
        var resources = Application.Current.Resources;
        if (_languageResources == null)
            resources.MergedDictionaries.Add(dictionary);
        else
            resources.MergedDictionaries[resources.MergedDictionaries.IndexOf(_languageResources)] = dictionary;

        _languageResources = dictionary;
        Language = language;
        resources["WindowLanguage"] = System.Windows.Markup.XmlLanguage.GetLanguage(language);
        resources["WindowFont"] = new System.Windows.Media.FontFamily(
            language == "zh-CN" ? "Segoe UI, Microsoft YaHei UI, Microsoft YaHei" : "Segoe UI");
    }

    internal static string Get(string key, params object?[] args)
    {
        var text = (string)Application.Current.FindResource(key);
        return args.Length == 0 ? text : string.Format(CultureInfo.CurrentCulture, text, args);
    }

    internal static void WritePreference(string path, string language)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, language);
    }

    internal static string? SaveLanguage(string language)
    {
        try
        {
            WritePreference(Preference, language);
            LanguagePreference = language;
            return null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return ex.Message;
        }
    }
}
