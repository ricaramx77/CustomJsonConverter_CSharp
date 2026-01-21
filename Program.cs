using JsonConverter;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;

string json = "\"my-company\"";

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new CompanyHandlerConverter());
});

var app = builder.Build();

var options = new JsonSerializerOptions();
options.Converters.Add(new CompanyHandlerConverter());

CompanyHandle handle = JsonSerializer.Deserialize<CompanyHandle>(json, options);

string output = JsonSerializer.Serialize(handle, options);

app.MapGet("/Serialized", () => $"Serialized JSON: {output}");

app.MapGet("/Deserialized", () => $"Deserialized company handle: {handle.Value}");

app.Run();
