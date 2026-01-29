using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using LinkedInKnowledgeMigrator.Services;
using LinkedInKnowledgeMigrator.Helpers;
using LinkedInKnowledgeMigrator.Models;
using LinkedInKnowledgeMigrator.Configuration;

namespace LinkedInKnowledgeMigrator
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Logger.Info("========================================");
            Logger.Info("LinkedIn Knowledge Migrator started");
            Logger.Info($"Base directory: {AppContext.BaseDirectory}");

            // --------------------------------------------------
            // Load configuration
            // --------------------------------------------------
            var config = ConfigLoader.Load(AppContext.BaseDirectory);
            string baseDir = AppContext.BaseDirectory;

            string excelPath = Path.GetFullPath(Path.Combine(baseDir, config.Paths?.InputExcel ?? "Input/master.xlsx"));
            string outputDir = Path.GetFullPath(Path.Combine(baseDir, config.Paths?.OutputRoot ?? "Output/LinkedIn Knowledge Library"));
            string taxonomyFile = Path.GetFullPath(Path.Combine(baseDir, config.Paths?.TaxonomyFile ?? "Taxonomy/taxonomy.json"));

            if (!File.Exists(excelPath))
            {
                Logger.Error("Excel file not found.");
                Console.WriteLine("❌ Excel file not found.");
                return;
            }

            if (!File.Exists(taxonomyFile))
            {
                Logger.Error("taxonomy.json not found.");
                Console.WriteLine("❌ taxonomy.json not found.");
                return;
            }

            // --------------------------------------------------
            // Load data
            // --------------------------------------------------
            var posts = ExcelReader.Read(excelPath);
            var classifier = new ClassificationService(taxonomyFile);

            // ✅ correct tracker
            var tracker = new ProgressReportTracker(excelPath);

            int total = posts.Count(p => !p.Processed);
            int completed = 0;

            Logger.Info($"Total pending posts: {total}");
            Console.WriteLine($"Total pending posts: {total}");
            Console.WriteLine("----------------------------------");

            // --------------------------------------------------
            // Processing loop
            // --------------------------------------------------
            foreach (var post in posts.Where(p => !p.Processed))
            {
                string safeTitle =
                    FileHelper.SafeName(post.Post ?? "Post", maxLength: config.FileNameLimits?.PostTitleMaxLength ?? 20);

                try
                {
                    Logger.Info($"Row {post.RowNumber} started");

                    // ✅ taxonomy classification
                    ClassificationResult result =
                        classifier.Classify(
                            post.Post,
                            post.Tags,
                            post.PostLink);

                    string book = FileHelper.SafeName(result.Book, maxLength: config.FileNameLimits?.BookNameMaxLength ?? 15);
                    string topic = FileHelper.SafeName(result.PrimaryTopic, maxLength: config.FileNameLimits?.TopicNameMaxLength ?? 15);
                    int confidence = result.Confidence;

                    Logger.Info(
                        $"Classification → {book} / {topic} ({confidence}%)");

                    // --------------------------------------------------
                    // Folder structure
                    // --------------------------------------------------
                    string postFolder =
                        Path.Combine(outputDir, book, topic, safeTitle);

                    Directory.CreateDirectory(postFolder);

                    string assetFolder =
                        Path.Combine(postFolder, config.Paths?.AssetsFolderName ?? "Assets");

                    // --------------------------------------------------
                    // Attachments
                    // --------------------------------------------------
                    var attachments =
                        await AttachmentProcessor.Process(
                            post.PostImage,
                            post.PostDocument,
                            assetFolder);

                    Logger.Info(
                        $"Attachments → Images={attachments.ImageFiles.Count}, PDFs={attachments.PdfFiles.Count}");

                    // --------------------------------------------------
                    // DOCX
                    // --------------------------------------------------
                    // DOCX
                    // --------------------------------------------------
                    string docFilename = safeTitle.Length > (config.FileNameLimits?.DocFilenameMaxLength ?? 15)
                        ? safeTitle.Substring(0, config.FileNameLimits?.DocFilenameMaxLength ?? 15) + "_" + post.RowNumber.ToString($"D{config.FileNaming?.DocFilenamePadding ?? 5}")
                        : $"{safeTitle}_{post.RowNumber.ToString($"D{config.FileNaming?.DocFilenamePadding ?? 5}")}";

                    string docPath =
                        Path.Combine(postFolder, docFilename + ".docx");

                    DocumentBuilder.Create(
                        docPath,
                        docFilename,
                        post.Post ?? string.Empty,
                        attachments,       // ✅ attachments
                        result);           // ✅ full classification object

                    // --------------------------------------------------
                    // Mark success
                    // --------------------------------------------------
                    tracker.MarkProcessed(post.RowNumber);

                    completed++;

                    Logger.Info($"SUCCESS → {safeTitle}");
                    Console.WriteLine($"✔ [{completed}/{total}] {safeTitle}");
                }
                catch (Exception ex)
                {
                    tracker.MarkFailed(post.RowNumber, ex.Message);

                    Logger.Error(
                        $"FAILED Row {post.RowNumber}: {ex.Message}");

                    Console.WriteLine(
                        $"⚠ FAILED Row {post.RowNumber}: {ex.Message}");
                }
            }

            Logger.Info("Migration completed");
            Logger.Info("========================================");

            Console.WriteLine("----------------------------------");
            Console.WriteLine("🎉 Migration completed.");
        }
    }
}
