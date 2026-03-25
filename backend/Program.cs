using Sokigo.Notes.Domain.Infrastructure;
using Sokigo.Notes.Infrastructure;
using Sokigo.Notes.Shared.InMemory;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, lc) => lc
    .WriteTo.Console()
    .ReadFrom.Configuration(ctx.Configuration));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

builder.Services.AddScoped<IUnitOfWork, InMemoryUnitOfWork>();
builder.Services.AddScoped<IMaintenanceNoteRepository, InMemoryNoteRepository>();

builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

// Dev-mode: bypass auth with a fake scheme that auto-succeeds
builder.Services.AddAuthentication("Dev")
    .AddScheme<Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions, DevAuthHandler>("Dev", null);
builder.Services.AddAuthorizationBuilder()
    .AddPolicy(Sokigo.Notes.WebApi.Permissions.Administrator, p => p.RequireAssertion(_ => true))
    .AddPolicy(Sokigo.Notes.WebApi.Permissions.Viewer, p => p.RequireAssertion(_ => true))
    .AddPolicy(Sokigo.Notes.WebApi.Permissions.Planner, p => p.RequireAssertion(_ => true))
    .AddPolicy(Sokigo.Notes.WebApi.Permissions.Reporter, p => p.RequireAssertion(_ => true));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
