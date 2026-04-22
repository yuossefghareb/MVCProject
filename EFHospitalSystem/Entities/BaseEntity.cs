using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace EFHospitalSystem.Entities
{
    
    public abstract class BaseEntity
    {
        public byte[] Version { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime LastModified { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
