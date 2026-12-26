using SortingVisualizerMVC.Services.SortingAlgorithms;
using System.Text.Json;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)));

builder.Services.AddScoped<ISortingAlgorithm, BubbleSort>();
builder.Services.AddScoped<ISortingAlgorithm, QuickSort>();
builder.Services.AddScoped<ISortingAlgorithm, MergeSort>();
builder.Services.AddScoped<ISortingAlgorithm, SelectionSort>();
builder.Services.AddScoped<ISortingAlgorithm, InsertionSort>();

builder.Services.AddScoped<SortingAlgorithmFactory>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

public partial class Program { }
