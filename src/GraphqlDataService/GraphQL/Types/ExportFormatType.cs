using GraphqlDataService.GraphQL.Contracts;

namespace GraphqlDataService.GraphQL.Types;

public sealed class ExportFormatType : EnumType<ExportFormat>
{
    protected override void Configure(IEnumTypeDescriptor<ExportFormat> descriptor)
    {
        descriptor.Description("Supported product export file formats.");
        descriptor.Value(ExportFormat.Excel)
            .Description("Microsoft Excel Open XML workbook format.");
        descriptor.Value(ExportFormat.Csv)
            .Description("Comma-separated values text format.");
    }
}
