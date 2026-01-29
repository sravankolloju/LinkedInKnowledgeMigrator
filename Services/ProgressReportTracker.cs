using ClosedXML.Excel;

using LinkedInKnowledgeMigrator.Configuration;

namespace LinkedInKnowledgeMigrator.Services;

public class ProgressReportTracker
{
    private readonly string _excelPath;
    private readonly AppSettings _config;

    public ProgressReportTracker(string excelPath)
    {
        _excelPath = excelPath;
        _config = ConfigLoader.Current;
    }

    /// <summary>
    /// Mark a row as successfully processed
    /// </summary>
    public void MarkProcessed(int rowNumber)
    {
        try
        {
            using var wb = new XLWorkbook(_excelPath);
            var ws = wb.Worksheet(1);

            // Get header row to find column indexes dynamically
            var headerRow = ws.Row(1);
            int processedCol = 0;
            int systemStatusCol = 0;
            int retryStatusCol = 0;

            foreach (var cell in headerRow.Cells())
            {
                string headerText = cell.GetString();
                if (headerText == (_config.ExcelColumns?.ProcessedColumnName ?? "Processed")) processedCol = cell.Address.ColumnNumber;
                if (headerText == (_config.ExcelColumns?.SystemStatusColumnName ?? "System Status")) systemStatusCol = cell.Address.ColumnNumber;
                if (headerText == (_config.ExcelColumns?.RetryStatusColumnName ?? "Retry Status")) retryStatusCol = cell.Address.ColumnNumber;
            }

            if (processedCol > 0)
                ws.Cell(rowNumber, processedCol).Value = _config.ExcelValues?.ProcessedValue ?? "YES";
            if (systemStatusCol > 0)
                ws.Cell(rowNumber, systemStatusCol).Value = _config.ExcelValues?.CompletedValue ?? "COMPLETED";
            if (retryStatusCol > 0)
                ws.Cell(rowNumber, retryStatusCol).Clear();

            wb.Save();
            Logger.Info($"✅ Row {rowNumber} marked as processed in Excel");
        }
        catch (Exception ex)
        {
            Logger.Error($"❌ Failed to mark row {rowNumber} as processed: {ex.Message}");
        }
    }

    /// <summary>
    /// Mark a row as needing retry
    /// </summary>
    public void MarkRetry(int rowNumber)
    {
        try
        {
            using var wb = new XLWorkbook(_excelPath);
            var ws = wb.Worksheet(1);

            // Get header row to find column indexes dynamically
            var headerRow = ws.Row(1);
            int systemStatusCol = 0;
            int retryStatusCol = 0;

            foreach (var cell in headerRow.Cells())
            {
                string headerText = cell.GetString();
                if (headerText == (_config.ExcelColumns?.SystemStatusColumnName ?? "System Status")) systemStatusCol = cell.Address.ColumnNumber;
                if (headerText == (_config.ExcelColumns?.RetryStatusColumnName ?? "Retry Status")) retryStatusCol = cell.Address.ColumnNumber;
            }

            if (retryStatusCol > 0)
                ws.Cell(rowNumber, retryStatusCol).Value = _config.ExcelValues?.RetryPendingValue ?? "RETRY_PENDING";
            if (systemStatusCol > 0)
                ws.Cell(rowNumber, systemStatusCol).Value = _config.ExcelValues?.RetryQueuedValue ?? "RETRY_QUEUED";

            wb.Save();
            Logger.Info($"⚠️ Row {rowNumber} marked for retry in Excel");
        }
        catch (Exception ex)
        {
            Logger.Error($"❌ Failed to mark row {rowNumber} for retry: {ex.Message}");
        }
    }

    /// <summary>
    /// Mark a row as failed with error message
    /// </summary>
    public void MarkFailed(int rowNumber, string reason)
    {
        try
        {
            using var wb = new XLWorkbook(_excelPath);
            var ws = wb.Worksheet(1);

            // Get header row to find column indexes dynamically
            var headerRow = ws.Row(1);
            int systemStatusCol = 0;

            foreach (var cell in headerRow.Cells())
            {
                string headerText = cell.GetString();
                if (headerText == (_config.ExcelColumns?.SystemStatusColumnName ?? "System Status")) systemStatusCol = cell.Address.ColumnNumber;
            }

            if (systemStatusCol > 0)
                ws.Cell(rowNumber, systemStatusCol).Value = reason;

            wb.Save();
            Logger.Info($"❌ Row {rowNumber} marked as failed: {reason}");
        }
        catch (Exception ex)
        {
            Logger.Error($"❌ Failed to mark row {rowNumber} as failed: {ex.Message}");
        }
    }
}
