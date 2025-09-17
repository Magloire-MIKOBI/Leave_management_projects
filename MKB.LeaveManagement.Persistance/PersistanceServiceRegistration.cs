using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MKB.LeaveManagement.Application.Persistence.Contracts;
using MKB.LeaveManagement.Persistance.Data;
using MKB.LeaveManagement.Persistance.Persistance.Implementations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MKB.LeaveManagement.Persistance
{
    public static class PersistanceServiceRegistration
    {
        public static IServiceCollection ConfigurePersistanceService(this IServiceCollection services,
                                                                     IConfiguration configuration)
        {
            services.AddDbContext<LeaveManagementDbContext>(
                option => option.UseSqlServer(configuration.GetConnectionString("DefaultConnection"))
            );

            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            services.AddScoped<ILeaveTypeRepository, LeaveTypeRepository>();

            services.AddScoped<ILeaveRequestRepository, LeaveRequestRepository>();

            services.AddScoped<ILeaveAllocationRepository, LeaveAllocationRepository>();

            return services;
        }
    }
}
