namespace JobPortal.Application.Interfaces.Shared
{
    public interface IExcelExporter
    {
        byte[] ExportToExcel<T>(List<T> data, string sheetName, Dictionary<string, Func<T, object>> columnMappings);
    }
}
