using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MKB.LeaveManagement.Application.DTOs.LeaveAllocation;
using MKB.LeaveManagement.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MKB.LeaveManagement.Persistance.Data
{
    public class LeaveManagementDbContext : DbContext
    {
        //public LeaveManagementDbContext() { }

        public LeaveManagementDbContext(DbContextOptions options)
            : base(options)
        {
            
        }

        protected override void OnConfiguring(DbContextOptionsBuilder option)
        {
            //base.OnConfiguring(option.UseSqlServer("Server=DESKTOP-SCPKHHT\\MAGLOIRE;Database=LeaveManagementBD;Trusted_Connection=True;Encrypt=False"));
        }

        protected override void OnModelCreating(ModelBuilder model)
        {
            model.ApplyConfigurationsFromAssembly(typeof(LeaveManagementDbContext).Assembly);
        }

        
        public DbSet<LeaveType> LeaveTypes { get; set; }
        public DbSet<LeaveAllocation> LeaveAllocations { get; set; }
        public DbSet<LeaveRequest> LeaveRequests { get; set; }
    }
}
