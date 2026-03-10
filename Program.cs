using SortingVisualizerMVC.Services.SortingAlgorithms;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

/* memory caching for API step caching */
builder.Services.AddMemoryCache();

/* registering all sorting algorithms for dependency injection */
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

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();