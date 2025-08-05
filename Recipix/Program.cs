using RecipeExtraction.Service;
using RecipeExtraction.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(s =>
{
    var azureOpenAiConfig = builder.Configuration.GetSection("AzureOpenAI");

    var endpoint = azureOpenAiConfig["Endpoint"] ?? throw new Exception("Missing AzureOpenAI:Endpoint");
    var apiKey = azureOpenAiConfig["ApiKey"] ?? throw new Exception("Missing AzureOpenAI:ApiKey");
    var deployment = azureOpenAiConfig["Deployment"] ?? throw new Exception("Missing AzureOpenAI:Deployment");

    return new RecipeExtractorService(endpoint, apiKey, deployment);
});
builder.Services.AddSingleton(s =>
{
    var azureVisionConfig = builder.Configuration.GetSection("AzureVision");
    var endpoint = azureVisionConfig["Endpoint"] ?? throw new Exception("Missing AzureVision:Endpoint");
    var apiKey = azureVisionConfig["ApiKey"] ?? throw new Exception("Missing AzureVision:ApiKey");

    return new ImageRecognitionService(endpoint, apiKey);
});

// Add services to the container.
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
