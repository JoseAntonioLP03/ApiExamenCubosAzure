using ApiExamenCubosAzure.Helpers;
using ApiExamenCubosAzure.Data;
using ApiExamenCubosAzure.Helpers;
using ApiExamenCubosAzure.Repositories;
using Azure.Security.KeyVault.Secrets;
using Azure.Storage.Blobs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Azure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddAzureClients(factory =>
{
    factory.AddSecretClient(builder.Configuration.GetSection("KeyVault"));
});
SecretClient secretClient = builder.Services.BuildServiceProvider().GetService<SecretClient>();

KeyVaultSecret secretsql = await secretClient.GetSecretAsync("secretoexamenconnectionstring");
string connectionString = secretsql.Value;


KeyVaultSecret secretCifrado = await secretClient.GetSecretAsync("secretoexamenllavesecreta");
string llaveCifrado = secretCifrado.Value;



string azureKeys = builder.Configuration.GetValue<string>("AzureKeys:StoredAccount");//_______

BlobServiceClient blobServiceClient = new BlobServiceClient(azureKeys);
builder.Services.AddTransient<BlobServiceClient>(x => blobServiceClient);

builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<HelperUsuarioToken>();

HelperCifrado.Initialize(llaveCifrado);

HelperActionOAuthService helper = new HelperActionOAuthService(builder.Configuration);//------
builder.Services.AddSingleton<HelperActionOAuthService>(helper);
builder.Services.AddAuthentication(helper.GetAuthenticationSchema()).AddJwtBearer(helper.GetJWtBearerOptions());

builder.Services.AddTransient<RepositoryCubos>();
builder.Services.AddDbContext<CubosContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{

}

app.MapOpenApi();
app.MapScalarApiReference();
app.MapGet("/", context =>
{
    context.Response.Redirect("/scalar");
    return Task.CompletedTask;
});

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
