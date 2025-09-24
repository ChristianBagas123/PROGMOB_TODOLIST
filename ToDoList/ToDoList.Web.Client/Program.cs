using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using ToDoList.Shared.Services;
using ToDoList.Web.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Add device-specific services used by the ToDoList.Shared project
builder.Services.AddSingleton<IFormFactor, FormFactor>();

await builder.Build().RunAsync();
