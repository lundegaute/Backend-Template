using Backend.Extensions;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddMyServiceExtensions();
builder.Services.AddMySwaggerExtensions();
builder.Services.AddMyDataContextExtensions(builder);
builder.Services.AddMyAuthExtensions(builder);
builder.Services.AddMyRepositoryExtensions();
builder.Services.AddHttpContextAccessor();

// Adding logging to the terminal
builder.Logging.AddConsole();

var app = builder.Build();

// Seed database with required data
await app.SeedFitnessTracker();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwaggerUI();
    app.UseSwagger();
}

app.UseHttpsRedirection();

app.UseCors("FrontendPolicy");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
