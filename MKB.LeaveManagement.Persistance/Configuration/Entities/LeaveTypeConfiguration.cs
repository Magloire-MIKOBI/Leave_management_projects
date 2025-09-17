using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MKB.LeaveManagement.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MKB.LeaveManagement.Persistance.Configuration.Entities
{
    public class LeaveTypeConfiguration : IEntityTypeConfiguration<LeaveType>
    {
        public void Configure(EntityTypeBuilder<LeaveType> builder)
        {
            builder.Property(l => l.Name)
                   .IsRequired()
                   .HasMaxLength(30);


            builder.HasData(
                new LeaveType
                {
                    Id = 1,
                    Name = "Hospitalisation",
                    DefaultDays = 10,
                    DateCreated = DateTime.Now,
                    CreatedBy = "Magloire MIKOBI"
                },
                new LeaveType
                {
                    Id = 2,
                    Name = "Vacances",
                    DefaultDays = 5,
                    DateCreated = DateTime.Now,
                    CreatedBy = "Mavie MIKOBI"
                }
            );
        }
    }
}
