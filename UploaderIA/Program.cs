using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using UploaderIA;

IHost host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        services.Configure<AppSettings>(context.Configuration.GetSection("App"));
        services.AddHttpClient<IFileUploader, FileUploader>();
        services.AddSingleton<FileProcessor>();
        services.AddHostedService<Worker>();
    })
    .Build();

await host.RunAsync();