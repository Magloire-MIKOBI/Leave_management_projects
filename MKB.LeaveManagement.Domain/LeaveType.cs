using MKB.LeaveManagement.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace MKB.LeaveManagement.Domain
{
    public class LeaveType : BaseDomainEntity
    {
        public string Name { get; set; }
        public int DefaultDays { get; set; }

        //public LeaveType(string name,
        //                 int defaultDays,
        //                 DateTime dateCreated,
        //                 string createBy)
        //{
        //    Name = name;
        //    DefaultDays = defaultDays;
        //    DateCreated = dateCreated;
        //    CreatedBy = createBy;
        //}

        //public LeaveType(string name,
        //                 int defaultDays,
        //                 DateTime dateCreated,
        //                 string createBy,
        //                 DateTime lastModdifiedDate,
        //                 string lastModdifiedBy)
        //{
        //    Name = name
        //    DefaultDays = defaultDays
        //    DateCreated = DateTime.Now
        //    CreatedBy = createBy
        //    LastModdifiedDate = DateTime.Now
        //    LastModdifiedBy = lastModdifiedBy
        //}

        //public static LeaveType Create(string name,
        //                               int defaultDays,
        //                               DateTime dateCreated,
        //                               string createBy)
        //{
        //    return new LeaveType(name,
        //                         defaultDays,
        //                         dateCreated,
        //                         createBy);


        //}
    }
}
