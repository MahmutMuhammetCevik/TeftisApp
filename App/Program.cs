using App.Configurations;
using App.DTOs.Attachments;
using App.Exceptions;
using App.Validators;
using Core.DTOs.Assignments;
using Core.DTOs.AssignmentTracks;
using Core.DTOs.Departments;
using Core.DTOs.InformationRequests;
using Core.DTOs.Inspectors;
using Core.Validators.AssignmentTrackValidators;
using Core.Validators.AssignmentValidators;
using Core.Validators.DepartmentValidators;
using Core.Validators.InformationRequestValidators;
using Core.Validators.InspectorValidators;
using FluentValidation;
using Persistence;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//persistence
builder.Services.AddPersistence(builder.Configuration);

//exception handler
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

//validators
builder.Services.AddValidatorServices();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();