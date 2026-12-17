using App.DTOs.Attachments;
using App.Validators;
using Core.DTOs.Assignments;
using Core.DTOs.AssignmentTracks;
using Core.DTOs.Departments;
using Core.DTOs.Inspectors;
using Core.Validators.AssignmentTrackValidators;
using Core.Validators.AssignmentValidator;
using Core.Validators.DepartmentValidators;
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

//validators
builder.Services.AddScoped<IValidator<AssignmentCreateDto>, AssignmentCreateDtoValidator>();
builder.Services.AddScoped<IValidator<AssignmentStatusUpdateDto>, AssignmentStatusUpdateDtoValidator>();
builder.Services.AddScoped<IValidator<AssignmentUpdateDto>, AssignmentUpdateDtoValidator>();

builder.Services.AddScoped<IValidator<InspectorCreateDto>, InspectorCreateDtoValidator>();
builder.Services.AddScoped<IValidator<InspectorStatusUpdateDto>, InspectorStatusUpdateDtoValidator>();
builder.Services.AddScoped<IValidator<InspectorStatusUpdateDto>, InspectorStatusUpdateDtoValidator>();

builder.Services.AddScoped<IValidator<DepartmentCreateDto>, DepartmentCreateDtoValidator>();
builder.Services.AddScoped<IValidator<DepartmentUpdateDto>, DepartmentUpdateDtoValidator>();
builder.Services.AddScoped<IValidator<DepartmentStatusUpdateDto>, DepartmentStatusUpdateDtoValidator>();

builder.Services.AddScoped<IValidator<AssignmentTrackCreateDto>, AssignmentTrackCreateDtoValidator>();
builder.Services.AddScoped<IValidator<AssignmentTrackUpdateDto>, AssignmentTrackUpdateDtoValidator>();
builder.Services.AddScoped<IValidator<AssignmentTrackStatusUpdateDto>, AssignmentTrackStatusUpdateDtoValidator>();

builder.Services.AddScoped<IValidator<AttachmentCreateDto>, AttachmentCreateDtoValidator>();
builder.Services.AddScoped<IValidator<AttachmentUpdateDto>, AttachmentUpdateDtoValidator>();
builder.Services.AddScoped<IValidator<AttachmentStatusUpdateDto>, AttachmentStatusUpdateDtoValidator>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();