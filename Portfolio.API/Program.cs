using Portfolio.Services;
using Octokit;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

var githubSettings = new GitHubSettings();
builder.Configuration.GetSection("GitHubSettings").Bind(githubSettings);

builder.Services.AddSingleton<IGitHubClient>(sp =>
{
    var client = new GitHubClient(new ProductHeaderValue("MyPortfolioApp"));
    client.Credentials = new Credentials(githubSettings.AccessToken);
    return client;
});

builder.Services.AddMemoryCache();
builder.Services.AddScoped<IGitHubService, GitHubService>();
builder.Services.Decorate<IGitHubService, CachedGitHubService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();