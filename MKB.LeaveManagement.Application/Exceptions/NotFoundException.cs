using System;
using System.Collections.Generic;
using System.Text;

namespace MKB.LeaveManagement.Application.Exceptions
{
    public class NotFoundException : ApplicationException
    {
        public NotFoundException(string name, object key) : base($"{name} ({key}) est introuvable...")
        {
        }
    }
}
