using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NetCord;
using NetCord.Hosting.Gateway;
using NetCord.Hosting.Services;
using NetCord.Hosting.Services.ApplicationCommands;
using NetCord.Services.ApplicationCommands;
using ORCA.Main.Bosses;
using ORCA.Main.Exceptions;
using ORCA.Main.Extensions;
using ORCA.Main.Models;
using System.Net;

var builder = Host.CreateApplicationBuilder(args);

// Configure Application Preferences
var orcaConfig = builder.Configuration.GetRequiredSection("ORCA");
var envInfo = orcaConfig.GetRequiredSection("NintendoApp").Get<EnvInfo>()
    ?? throw new InvalidOperationException("Configuration 'ORCA:NintendoApp' is required.");
var splatnet3Info = orcaConfig.GetRequiredSection("Splatnet3").Get<Splatnet3Info>()
    ?? throw new InvalidOperationException("Configuration 'ORCA:Splatnet3' is required.");

static void ConfigureNintendoHandler(SocketsHttpHandler handler, IServiceProvider _)
{
    handler.UseCookies = false;
    handler.AutomaticDecompression = DecompressionMethods.GZip;
}

// Add Middleware
builder.Services
    .AddDiscordGateway()
    .AddApplicationCommands<ApplicationCommandInteraction, ApplicationCommandContext>(
        options =>
        {
            options.ResultHandler = new ModuleExceptionHandler();
        });

builder.Services.AddMemoryCache();
builder.Services.AddHybridCache();

// Configure HTTP Clients
builder.Services.AddHttpClient(NetworkingBoss.Http1ClientName, client => client.DefaultRequestVersion = HttpVersion.Version11)
    .UseSocketsHttpHandler(ConfigureNintendoHandler)
    .RemoveAllLoggers();

builder.Services.AddHttpClient(NetworkingBoss.Http2ClientName, client => client.DefaultRequestVersion = HttpVersion.Version20)
    .UseSocketsHttpHandler(ConfigureNintendoHandler)
    .RemoveAllLoggers();

// Add DI Services
builder.Services.AddSingleton(envInfo);
builder.Services.AddSingleton(splatnet3Info);

builder.Services.AddSingleton<DatabaseBoss>();
builder.Services.AddSingleton<NetworkingBoss>();
builder.Services.AddSingleton<SessionBoss>();
builder.Services.AddSingleton<DiscordLinkBoss>();
builder.Services.AddSingleton<TokenBoss>();
builder.Services.AddSingleton<ImageBoss>();

var host = builder.Build();
host.AddModules(typeof(Program).Assembly);

// Register Modules with Discord
const ulong guildId = 920851074116636692;
//await host.Services.ClearCommands(guildId);
await host.Services.RegisterCommands(guildId);


await host.RunAsync();
