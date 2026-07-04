using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MedicalRecordCleaner.Interfaces;
using MedicalRecordCleaner.Services;
using MedicalRecordCleaner.Readers;
using MedicalRecordCleaner.Exporters;
using MedicalRecordCleaner.UI;

namespace MedicalRecordCleaner;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        ConfigureServices(services);

        using var serviceProvider = services.BuildServiceProvider();
        var form = serviceProvider.GetRequiredService<Form1>();
        Application.Run(form);
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        services.AddLogging(builder =>
        {
            builder.AddConsole();
            builder.SetMinimumLevel(LogLevel.Debug);
        });

        // Readers
        services.AddTransient<PdfDocumentReader>();
        services.AddTransient<DocxDocumentReader>();
        services.AddTransient<DocDocumentReader>();

        // Factory
        services.AddSingleton<IDocumentReaderFactory, DocumentReaderFactory>();

        // Anonymization
        services.AddSingleton<AnonymizationRuleLoader>();
        services.AddSingleton<IAnonymizer, RegexAnonymizer>();

        // Section parsing + structured export
        services.AddSingleton<SectionParser>();
        services.AddSingleton<IFileExporter, StructuredTextExporter>();

        // Processing service
        services.AddSingleton<IDocumentProcessingService, DocumentProcessingService>();

        // UI
        services.AddTransient<Form1>();
    }
}
