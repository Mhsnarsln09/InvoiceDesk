using CoreWCF;
using CoreWCF.Configuration;
using CoreWCF.Description;
using InvoiceDesk.FakeGib.Contracts;
using InvoiceDesk.FakeGib.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddServiceModelServices();
builder.Services.AddServiceModelMetadata();
builder.Services.AddTransient<InvoiceService>();
builder.Services.AddSingleton<IServiceBehavior, UseRequestHeadersForMetadataAddressBehavior>();

var app = builder.Build();

app.UseServiceModel(services =>
{
    services.AddService<InvoiceService>()
        .AddServiceEndpoint<InvoiceService, IInvoiceService>(new BasicHttpBinding(), "/InvoiceService.svc");
});

app.Services.GetRequiredService<ServiceMetadataBehavior>().HttpGetEnabled = true;

app.Run();
