using FluentValidation.AspNetCore;
using FluentValidation;
using CyberdeckInventory.Extensions.Validators;
using CyberdeckInventory.Configuration;
using CyberdeckInventory.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CreateImplantDtoValidator>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();

builder.Services.Configure<PremiumSettings>(
    builder.Configuration.GetSection("PremiumSettings"));
builder.Services.AddSingleton<IImplantService, ImplantService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.UseExceptionHandler();
app.MapControllers();

app.Run();
