using Microsoft.EntityFrameworkCore;
using SlackNet.AspNetCore;
using SlackNet.Blocks;
using SlackNet.Events;
using ThreadedChannels.Core.Config;
using ThreadedChannels.Core.Extensions;
using ThreadedChannels.Data;
using ThreadedChannels.Data.Extensions;
using ThreadedChannels.Web.Commands;
using ThreadedChannels.Web.Handlers;
using ThreadedChannels.Web.Helpers;
using ThreadedChannels.Web.Middleware;
using ThreadedChannels.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddJsonFile("appsettings.local.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables()
    .Build();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();
builder.Services
    .Configure<SlackConfig>(builder.Configuration.GetSection(SlackConfig.Section))
    .Configure<SentryConfig>(builder.Configuration.GetSection(SentryConfig.Section))
    .AddHttpClient()
    .AddScoped<DeleteEphemeral>()
    .AddScoped<OrganizationHelper>()
    .AddScoped<InstallService>()
    .AddScoped<OpenIdApiService>()
    .AddCoreServices(builder.Configuration);

builder.Services.AddMvc();
builder.Services.AddControllers();
builder.Services.AddHealthChecks();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromDays(1);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

{
    var sentryConfig = builder.Configuration.GetSection(SentryConfig.Section).Get<SentryConfig>()
        ?? throw new InvalidOperationException("Sentry configuration not found");
    var slackConfig = builder.Configuration.GetSection(SlackConfig.Section).Get<SlackConfig>()
        ?? throw new InvalidOperationException("Slack configuration not found");

    builder.Services
        .AddSingleton(slackConfig)
        .AddThreadedChannelsDatabase(builder.Configuration)
        .AddSlackNet(c => c
            .UseSigningSecret(slackConfig.SigningSecret)
            .RegisterEventHandler<MessageEvent, MessageEventHandler>()
            .RegisterEventHandler<AppHomeOpened, AppHomeHandler>()
            .RegisterBlockActionHandler<ButtonAction, StartThreadHandler>(StartThreadHandler.ActionId)
            .RegisterBlockActionHandler<ButtonAction, CancelThreadHandler>(CancelThreadHandler.ActionId)
            .RegisterViewSubmissionHandler<StartThreadModalHandler>(StartThreadModalHandler.ModalCallbackId)
            .RegisterSlashCommandHandler<LockChannel>(LockChannel.SlashCommand)
            .RegisterSlashCommandHandler<UnlockChannel>(UnlockChannel.SlashCommand)
            .RegisterBlockActionHandler<CheckboxGroupAction, ConfigurationActionHandler>(ConfigurationActionHandler.ActionId)
        );

    if (string.IsNullOrEmpty(sentryConfig.Dsn) is false)
    {
        builder.WebHost.UseSentry(o =>
        {
            o.Dsn = sentryConfig.Dsn;
            o.Debug = sentryConfig.Debug;
            o.TracesSampleRate = sentryConfig.TracesSampleRate;
        });
    }
}

var app = builder.Build();
app.MapHealthChecks("/health");
app.UseSession();
app.UseMiddleware<TeamIdMiddleware>();
app.UseSlackNet(c => c.UseSocketMode(false));

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

{
    // Database Migrations
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ThreadedChannelsContext>();
    db.Database.Migrate();
}

app.UseRouting();
app.UseStaticFiles();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();