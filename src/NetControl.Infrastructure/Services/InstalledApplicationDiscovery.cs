using Microsoft.Win32;
using NetControl.Core.Abstractions;
using NetControl.Core.Models;

namespace NetControl.Infrastructure.Services;

public sealed class InstalledApplicationDiscovery : IInstalledApplicationDiscovery
{
    private const string UninstallKeyPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall";
    private static readonly RegistryHive[] Hives =
    [
        RegistryHive.LocalMachine,
        RegistryHive.CurrentUser
    ];

    public IReadOnlyList<DiscoveredApplication> Discover()
    {
        var applicationsByPath = new Dictionary<string, DiscoveredApplication>(StringComparer.OrdinalIgnoreCase);
        var registryViews = Environment.Is64BitOperatingSystem
            ? new[] { RegistryView.Registry64, RegistryView.Registry32 }
            : new[] { RegistryView.Registry32 };

        foreach (var hive in Hives)
        {
            foreach (var registryView in registryViews)
            {
                using var hiveKey = RegistryKey.OpenBaseKey(hive, registryView);
                using var uninstallKey = hiveKey.OpenSubKey(UninstallKeyPath, writable: false);
                if (uninstallKey is null)
                {
                    continue;
                }

                foreach (var applicationKeyName in uninstallKey.GetSubKeyNames())
                {
                    using var applicationKey = uninstallKey.OpenSubKey(applicationKeyName, writable: false);
                    if (applicationKey is null)
                    {
                        continue;
                    }

                    var name = applicationKey.GetValue("DisplayName") as string;
                    var displayIcon = applicationKey.GetValue("DisplayIcon") as string;
                    var executablePath = ResolveExecutablePath(displayIcon);
                    if (string.IsNullOrWhiteSpace(name) || executablePath is null)
                    {
                        continue;
                    }

                    applicationsByPath.TryAdd(
                        executablePath,
                        new DiscoveredApplication(name.Trim(), executablePath));
                }
            }
        }

        return applicationsByPath.Values
            .OrderBy(application => application.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToArray();
    }

    private static string? ResolveExecutablePath(string? displayIcon)
    {
        if (string.IsNullOrWhiteSpace(displayIcon))
        {
            return null;
        }

        var expandedValue = Environment.ExpandEnvironmentVariables(displayIcon.Trim());
        string candidate;

        if (expandedValue.StartsWith('"'))
        {
            var closingQuote = expandedValue.IndexOf('"', 1);
            if (closingQuote < 2)
            {
                return null;
            }

            candidate = expandedValue[1..closingQuote];
        }
        else
        {
            var extensionIndex = expandedValue.IndexOf(".exe", StringComparison.OrdinalIgnoreCase);
            if (extensionIndex < 0)
            {
                return null;
            }

            candidate = expandedValue[..(extensionIndex + 4)].Trim();
        }

        var executableExtensionIndex = candidate.IndexOf(".exe", StringComparison.OrdinalIgnoreCase);
        if (executableExtensionIndex >= 0)
        {
            candidate = candidate[..(executableExtensionIndex + 4)];
        }

        try
        {
            if (!Path.IsPathRooted(candidate)
                || !string.Equals(Path.GetExtension(candidate), ".exe", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            var fullPath = Path.GetFullPath(candidate);
            return File.Exists(fullPath) ? fullPath : null;
        }
        catch (Exception exception) when (
            exception is ArgumentException or IOException or NotSupportedException)
        {
            return null;
        }
    }
}
