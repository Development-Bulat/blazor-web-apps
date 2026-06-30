using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using System.Text.Json; 
using Api_Blazor;
using Api_Blazor.ApiRequest;
using Api_Blazor.ApiRequest.Model;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5293/";
if (!apiBaseUrl.EndsWith('/'))
    apiBaseUrl += "/";

var apiSettings = new ApiSettings { ApiBaseUrl = apiBaseUrl };
builder.Services.AddSingleton(apiSettings);
builder.Services.AddScoped<UserSession>();
builder.Services.AddScoped<ChatService>();

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(apiBaseUrl)
});

var jsonOptions = new JsonSerializerOptions
{
    PropertyNameCaseInsensitive = true
};

builder.Services.AddScoped<RequestApi>(sp => 
{
    var httpClient = sp.GetRequiredService<HttpClient>();
    return new RequestApi(httpClient, jsonOptions);
});

await builder.Build().RunAsync();
