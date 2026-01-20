using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using CarAllowedWeb;
using CarAllowedWeb.Services;
// using CarAllowedWeb.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://localhost:5211/") });



builder.Services.AddHttpClient("BackEnd", client =>
{
    // client.BaseAddress = new Uri("http://172.16.200.202:8089/");
    client.BaseAddress = new Uri("http://localhost:5211/");
});
// builder.Services.AddScoped<IJobRequestCarService, JobRequestCarService>();

builder.Services.AddScoped<JobRequestHubService>();
builder.Services.AddScoped<JobDistributeService>();


await builder.Build().RunAsync();
