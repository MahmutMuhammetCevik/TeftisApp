using App.DTOs.Attachments;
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

namespace App.Configurations
{
    public static class ValidatorServiceRegistration
    {
        public static IServiceCollection AddValidatorServices(this IServiceCollection services)
        {
            services.AddScoped<IValidator<AssignmentCreateDto>, AssignmentCreateDtoValidator>();
            services.AddScoped<IValidator<AssignmentStatusUpdateDto>, AssignmentStatusUpdateDtoValidator>();
            services.AddScoped<IValidator<AssignmentUpdateDto>, AssignmentUpdateDtoValidator>();

            services.AddScoped<IValidator<InspectorCreateDto>, InspectorCreateDtoValidator>();
            services.AddScoped<IValidator<InspectorStatusUpdateDto>, InspectorStatusUpdateDtoValidator>();
            services.AddScoped<IValidator<InspectorStatusUpdateDto>, InspectorStatusUpdateDtoValidator>();

            services.AddScoped<IValidator<DepartmentCreateDto>, DepartmentCreateDtoValidator>();
            services.AddScoped<IValidator<DepartmentUpdateDto>, DepartmentUpdateDtoValidator>();
            services.AddScoped<IValidator<DepartmentStatusUpdateDto>, DepartmentStatusUpdateDtoValidator>();

            services.AddScoped<IValidator<AssignmentTrackCreateDto>, AssignmentTrackCreateDtoValidator>();
            services.AddScoped<IValidator<AssignmentTrackUpdateDto>, AssignmentTrackUpdateDtoValidator>();
            services.AddScoped<IValidator<AssignmentTrackStatusUpdateDto>, AssignmentTrackStatusUpdateDtoValidator>();

            services.AddScoped<IValidator<AttachmentCreateDto>, AttachmentCreateDtoValidator>();
            services.AddScoped<IValidator<AttachmentUpdateDto>, AttachmentUpdateDtoValidator>();
            services.AddScoped<IValidator<AttachmentStatusUpdateDto>, AttachmentStatusUpdateDtoValidator>();

            services.AddScoped<IValidator<InformationRequestCreateDto>, InformationRequestCreateDtoValidator>();
            services.AddScoped<IValidator<InformationRequestUpdateDto>, InformationRequestUpdateDtoValidator>();
            services.AddScoped<IValidator<InformationRequestStatusUpdateDto>, InformationRequestStatusUpdateDtoValidator>();

            return services;
        }
    }
}
