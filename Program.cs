using System.Net.Http.Headers;
using NetBoxDashboard.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configure NetBox HttpClient with token authentication
builder.Services.AddHttpClient<INetBoxService, NetBoxService>(client =>
{
    var baseUrl = builder.Configuration["NetBox:BaseUrl"] ?? "https://netbox.jcf.gov.jm/";
    var apiToken = builder.Configuration["NetBox:ApiToken"];

    client.BaseAddress = new Uri(baseUrl);
    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

    if (!string.IsNullOrEmpty(apiToken))
    {
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Token", apiToken);
    }
})
.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
