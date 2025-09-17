using MediatR;
using Microsoft.Extensions.DependencyInjection;
using MKB.LeaveManagement.Application.Profiles;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace MKB.LeaveManagement.Application
{
    public static class ApplicationServicesRegistration
    {
        public static IServiceCollection ConfigureApplicationService(this IServiceCollection service)
        {
            service.AddAutoMapper(Assembly.GetExecutingAssembly());
            service.AddMediatR(Assembly.GetExecutingAssembly());

            return service;
        }
    }
}
