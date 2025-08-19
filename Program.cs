using BrokerMetrics.Gpt.Api.Db;
using BrokerMetrics.Gpt.Api.Services;
using LoneWolf.Api.Client.Extensions;
using LoneWolf.Common.Api.Extensions;
using LoneWolf.Common.AppConfiguration.Extensions;
using LoneWolf.Common.AwsAppConfiguration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using OpenAI.Chat;

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
builder.Configuration.ConfigureApp(builder.Environment.IsDevelopment(), new AwsAppConfigurationProvider(), "brokermetrics", "brokermetrics-api");

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
        builder.AllowAnyOrigin()
        .AllowAnyMethod()
        .AllowAnyHeader());
});

builder.Services.AddOptions<BrokerMetricsApiOptions>()
    .Bind(builder.Configuration)
    .ValidateDataAnnotations().ValidateOnStart();
var config = builder.Configuration.Get<BrokerMetricsApiOptions>();

builder.Services
    .AddApiClientService()
    .AddApiServices(builder.Configuration);


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddScoped<ChatService>();
builder.Services.AddScoped<BrokerMetricsPlugin>();
builder.Services.AddSingleton<MemoryCacheService, MemoryCacheService>();

builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddMvc().AddSessionStateTempDataProvider();
builder.Services.AddSession();

builder.Services.AddSingleton<ChatClient>(serviceProvider =>
{
    var apiKey = builder.Configuration.GetValue<string>("OpenAi:ApiKey");
    return new ChatClient("gpt-3.5-turbo", apiKey);
});

//builder.Services.AddSingleton<IChatCompletionService>(serviceProvider =>
//{
//    var apiKey = builder.Configuration.GetValue<string>("OpenAi:ApiKey");
//    var kernelBuilder = Kernel.CreateBuilder();
//    kernelBuilder.AddOpenAIChatCompletion("gpt-3.5-turbo", apiKey);
//    Kernel kernel = kernelBuilder.Build();
//    return kernel.GetRequiredService<IChatCompletionService>();
//});
//Kernel kernel = new();
//builder.Services.AddSingleton<IChatCompletionService>(sp =>
//{
//    var apiKey = builder.Configuration.GetValue<string>("OpenAi:ApiKey");
//    return new OpenAIChatCompletionService("gpt-3.5.turbo", apiKey);
//});
builder.Services.AddScoped<BrokerMetricsPlugin>();

builder.Services.AddDbContext<ChatContext>(dbContextBuilder =>
{
    dbContextBuilder.UseNpgsql(config.ConnectionStrings.Database).UseSnakeCaseNamingConvention();
}).AddScoped<IChatContext>(x => x.GetService<ChatContext>());

builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ApiExceptionHandlingMiddleware>();

app.UseApi();

app.UseStatusEndpoint();

app.UseSession();

app.Run();
