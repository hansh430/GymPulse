using GymPulse.Application;
using GymPulse.Application.Settings;
using GymPulse.Infrastructure;
using GymPulse.API.ExceptionHandling;

var builder = WebApplication.CreateBuilder(args);

// Register framework services.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Register application services.
builder.Services.AddApplication();

// Register infrastructure services.
builder.Services.AddInfrastructure(builder.Configuration);

// Register strongly typed configuration.
builder.Services.AddOptions<GymSettings>()
    .Bind(builder.Configuration.GetSection(
        GymSettings.SectionName))
    .Validate(
        settings => !string.IsNullOrWhiteSpace(settings.GymName),
        "Gym name is required.")
    .Validate(
        settings => settings.MembershipExpiryReminderDays >= 0,
        "Reminder days cannot be negative.")
    .ValidateOnStart();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();