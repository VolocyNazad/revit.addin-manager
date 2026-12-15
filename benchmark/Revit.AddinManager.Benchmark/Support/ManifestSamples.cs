using System.Globalization;
using System.Text;

namespace Revit.AddinManager.Benchmark.Support;

/// <summary>Realistic manifests shared by the benchmarks.</summary>
internal static class ManifestSamples
{
    internal const string SharedAddInId = "11111111-1111-1111-1111-111111111111";

    private const string DuplicateAddInId = "22222222-2222-2222-2222-222222222222";

    internal static string CreateXml(int entryCount)
    {
        var builder = new StringBuilder();
        builder.AppendLine("<RevitAddIns>");
        for (var index = 0; index < entryCount; index++)
        {
            bool command = index % 2 == 1;
            string type = command ? "Command" : "Application";
            string addInId = FormatAddInId(index);

            builder.AppendLine($"""  <AddIn Type="{type}">""");
            if (command)
            {
                builder.AppendLine($"    <Text>Command {index}</Text>");
                builder.AppendLine($"    <Description>Runs action {index}</Description>");
                builder.AppendLine($"    <LongDescription>Runs the configured action for entry {index}</LongDescription>");
            }
            else
            {
                builder.AppendLine($"    <Name>Application {index}</Name>");
            }

            builder.AppendLine($"    <Assembly>Vendor.Plugin{index}.dll</Assembly>");
            builder.AppendLine($"    <AddInId>{addInId}</AddInId>");
            builder.AppendLine($"    <FullClassName>Vendor.Plugin{index}.AddIn</FullClassName>");
            if (command)
            {
                builder.AppendLine($"    <AvailabilityClassName>Vendor.Plugin{index}.Availability</AvailabilityClassName>");
                builder.AppendLine("    <VisibilityMode>AlwaysVisible</VisibilityMode>");
                builder.AppendLine("    <VisibilityMode>NotVisibleInProject</VisibilityMode>");
                builder.AppendLine("    <Discipline>Architecture</Discipline>");
                builder.AppendLine("    <Discipline>Structure</Discipline>");
                builder.AppendLine($"    <LargeImage>Resources\\{index}-large.png</LargeImage>");
                builder.AppendLine($"    <SmallImage>Resources\\{index}-small.png</SmallImage>");
                builder.AppendLine($"    <ToolTipImage>Resources\\{index}-tooltip.png</ToolTipImage>");
            }

            builder.AppendLine($"    <VendorId>Vendor{index % 3}</VendorId>");
            builder.AppendLine($"    <VendorDescription>Vendor description {index % 3}</VendorDescription>");
            builder.AppendLine("  </AddIn>");
        }

        builder.AppendLine("</RevitAddIns>");
        return builder.ToString();
    }

    internal static string CreateCommandXml() => """
        <RevitAddIns>
          <AddIn Type="Command">
            <Text>Open log</Text>
            <Description>Runs the command</Description>
            <LongDescription>Runs the configured command from the manifest</LongDescription>
            <Assembly>Vendor.Plugin.dll</Assembly>
            <AddInId>33333333-3333-3333-3333-333333333333</AddInId>
            <FullClassName>Vendor.Plugin.Command</FullClassName>
            <AvailabilityClassName>Vendor.Plugin.Availability</AvailabilityClassName>
            <VisibilityMode>AlwaysVisible</VisibilityMode>
            <VisibilityMode>NotVisibleInProject</VisibilityMode>
            <Discipline>Architecture</Discipline>
            <Discipline>Structure</Discipline>
            <VendorId>Vendor</VendorId>
            <VendorDescription>Vendor description</VendorDescription>
          </AddIn>
        </RevitAddIns>
        """;

    internal static string CreateDiagnosticXml(int entryCount)
    {
        var builder = new StringBuilder();
        builder.AppendLine("<RevitAddIns>");
        for (var index = 0; index < entryCount; index++)
        {
            string type = index == 4 ? "SomethingNew" : index % 2 == 1 ? "Command" : "Application";
            string? addInId = index switch
            {
                2 => DuplicateAddInId,
                1 => DuplicateAddInId,
                0 => SharedAddInId,
                _ => FormatAddInId(index),
            };
            string assembly = index == 3 ? string.Empty : $"Vendor.Plugin{index}.dll";

            builder.AppendLine($"""  <AddIn Type="{type}">""");
            builder.AppendLine(index % 2 == 1 ? $"    <Text>Command {index}</Text>" : $"    <Name>Application {index}</Name>");
            builder.AppendLine($"    <Assembly>{assembly}</Assembly>");
            builder.AppendLine($"    <AddInId>{addInId}</AddInId>");
            builder.AppendLine($"    <FullClassName>Vendor.Plugin{index}.AddIn</FullClassName>");
            builder.AppendLine("  </AddIn>");
        }

        builder.AppendLine("</RevitAddIns>");
        return builder.ToString();
    }

    internal static string CreateSearchText(int repeats)
    {
        string manifest = CreateXml(entryCount: 10);
        var builder = new StringBuilder(manifest.Length * repeats);
        for (var repeat = 0; repeat < repeats; repeat++)
            builder.Append(manifest);

        return builder.ToString();
    }

    private static string FormatAddInId(int index) =>
        string.Create(CultureInfo.InvariantCulture, $"{10000000 + index:x8}-1111-1111-1111-111111111111");
}
