using System.Text.Json;

using LinkedInKnowledgeMigrator.Services;

namespace LinkedInKnowledgeMigrator.Configuration;

public class AppSettings
{
    public PathSettings? Paths { get; set; }
    public FileNameLimitSettings? FileNameLimits { get; set; }
    public FileNamingSettings? FileNaming { get; set; }
    public ExcelColumnSettings? ExcelColumns { get; set; }
    public ExcelValueSettings? ExcelValues { get; set; }
    public DocumentDefaultSettings? DocumentDefaults { get; set; }
}

public class PathSettings
{
    public string? InputExcel { get; set; }
    public string? OutputRoot { get; set; }
    public string? TaxonomyFile { get; set; }
    public string? LogDirectory { get; set; }
    public string? LogFileName { get; set; }
    public string? AssetsFolderName { get; set; }
}

public class FileNameLimitSettings
{
    public int BookNameMaxLength { get; set; }
    public int TopicNameMaxLength { get; set; }
    public int PostTitleMaxLength { get; set; }
    public int DocFilenameMaxLength { get; set; }
    public int DefaultFileNameMaxLength { get; set; }
}

public class FileNamingSettings
{
    public int DocFilenamePadding { get; set; }
    public string? ImageFilePrefix { get; set; }
    public string? PdfFilePrefix { get; set; }
}

public class ExcelColumnSettings
{
    public string? ProcessedColumnName { get; set; }
    public string? SystemStatusColumnName { get; set; }
    public string? RetryStatusColumnName { get; set; }
}

public class ExcelValueSettings
{
    public string? ProcessedValue { get; set; }
    public string? CompletedValue { get; set; }
    public string? RetryPendingValue { get; set; }
    public string? RetryQueuedValue { get; set; }
}

public class DocumentDefaultSettings
{
    public int ImageWidth { get; set; }
    public int ImageHeight { get; set; }
    public int TitleFontSize { get; set; }
    public int SectionHeaderFontSize { get; set; }
    public int DefaultSpacingAfter { get; set; }
    public int TitleSpacingAfter { get; set; }
    public int SeparatorSpacingAfter { get; set; }
    public string? Separator { get; set; }
    public string? ImageSectionTitle { get; set; }
    public string? PdfSectionTitle { get; set; }
    public string? AssetsFolderText { get; set; }
    public double PageMarginTop { get; set; }
    public double PageMarginBottom { get; set; }
    public double PageMarginLeft { get; set; }
    public double PageMarginRight { get; set; }
}

public static class ConfigLoader
{
    private static AppSettings? _instance;

    public static AppSettings Load(string baseDir = "")
    {
        if (_instance != null)
            return _instance;

        string configPath = Path.Combine(
            string.IsNullOrEmpty(baseDir) ? AppContext.BaseDirectory : baseDir,
            "appsettings.json");

        if (!File.Exists(configPath))
        {
            Logger.Warn($"⚠️ Configuration file not found: {configPath}. Using defaults.");
            _instance = new AppSettings();
            return _instance;
        }

        try
        {
            string json = File.ReadAllText(configPath);
            var root = JsonSerializer.Deserialize<JsonElement>(json);

            if (root.TryGetProperty("ApplicationSettings", out var appSettings))
            {
                _instance = JsonSerializer.Deserialize<AppSettings>(appSettings.GetRawText())
                    ?? new AppSettings();
            }
            else
            {
                _instance = new AppSettings();
            }

            // Ensure defaults for any missing values
            _instance = ApplyDefaults(_instance);

            Logger.Info("✅ Configuration loaded successfully");
            return _instance;
        }
        catch (Exception ex)
        {
            Logger.Error($"❌ Failed to load configuration: {ex.Message}");
            _instance = ApplyDefaults(new AppSettings());
            return _instance;
        }
    }

    private static AppSettings ApplyDefaults(AppSettings? settings)
    {
        settings ??= new AppSettings();

        settings.Paths ??= new PathSettings();
        settings.Paths.InputExcel ??= "Input/master.xlsx";
        settings.Paths.OutputRoot ??= "Output/LinkedIn Knowledge Library";
        settings.Paths.TaxonomyFile ??= "Taxonomy/taxonomy.json";
        settings.Paths.LogDirectory ??= "Logs";
        settings.Paths.LogFileName ??= "migration.log";
        settings.Paths.AssetsFolderName ??= "Assets";

        settings.FileNameLimits ??= new FileNameLimitSettings();
        if (settings.FileNameLimits.BookNameMaxLength == 0) settings.FileNameLimits.BookNameMaxLength = 15;
        if (settings.FileNameLimits.TopicNameMaxLength == 0) settings.FileNameLimits.TopicNameMaxLength = 15;
        if (settings.FileNameLimits.PostTitleMaxLength == 0) settings.FileNameLimits.PostTitleMaxLength = 20;
        if (settings.FileNameLimits.DocFilenameMaxLength == 0) settings.FileNameLimits.DocFilenameMaxLength = 15;
        if (settings.FileNameLimits.DefaultFileNameMaxLength == 0) settings.FileNameLimits.DefaultFileNameMaxLength = 100;

        settings.FileNaming ??= new FileNamingSettings();
        if (settings.FileNaming.DocFilenamePadding == 0) settings.FileNaming.DocFilenamePadding = 5;
        settings.FileNaming.ImageFilePrefix ??= "img_";
        settings.FileNaming.PdfFilePrefix ??= "doc_";

        settings.ExcelColumns ??= new ExcelColumnSettings();
        settings.ExcelColumns.ProcessedColumnName ??= "Processed";
        settings.ExcelColumns.SystemStatusColumnName ??= "System Status";
        settings.ExcelColumns.RetryStatusColumnName ??= "Retry Status";

        settings.ExcelValues ??= new ExcelValueSettings();
        settings.ExcelValues.ProcessedValue ??= "YES";
        settings.ExcelValues.CompletedValue ??= "COMPLETED";
        settings.ExcelValues.RetryPendingValue ??= "RETRY_PENDING";
        settings.ExcelValues.RetryQueuedValue ??= "RETRY_QUEUED";

        settings.DocumentDefaults ??= new DocumentDefaultSettings();
        if (settings.DocumentDefaults.ImageWidth == 0) settings.DocumentDefaults.ImageWidth = 400;
        if (settings.DocumentDefaults.ImageHeight == 0) settings.DocumentDefaults.ImageHeight = 300;
        if (settings.DocumentDefaults.TitleFontSize == 0) settings.DocumentDefaults.TitleFontSize = 24;
        if (settings.DocumentDefaults.SectionHeaderFontSize == 0) settings.DocumentDefaults.SectionHeaderFontSize = 14;
        if (settings.DocumentDefaults.DefaultSpacingAfter == 0) settings.DocumentDefaults.DefaultSpacingAfter = 0;
        if (settings.DocumentDefaults.TitleSpacingAfter == 0) settings.DocumentDefaults.TitleSpacingAfter = 12;
        if (settings.DocumentDefaults.SeparatorSpacingAfter == 0) settings.DocumentDefaults.SeparatorSpacingAfter = 12;
        settings.DocumentDefaults.Separator ??= "────────────────────────────";
        settings.DocumentDefaults.ImageSectionTitle ??= "Images";
        settings.DocumentDefaults.PdfSectionTitle ??= "PDFs";
        settings.DocumentDefaults.AssetsFolderText ??= "See Assets folder";
        if (settings.DocumentDefaults.PageMarginTop == 0) settings.DocumentDefaults.PageMarginTop = 0.25;
        if (settings.DocumentDefaults.PageMarginBottom == 0) settings.DocumentDefaults.PageMarginBottom = 0.25;
        if (settings.DocumentDefaults.PageMarginLeft == 0) settings.DocumentDefaults.PageMarginLeft = 0.5;
        if (settings.DocumentDefaults.PageMarginRight == 0) settings.DocumentDefaults.PageMarginRight = 0.3;

        return settings;
    }

    public static AppSettings Current
    {
        get
        {
            _instance ??= Load();
            return _instance;
        }
    }
}
