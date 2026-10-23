using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Domain.Interfaces
{
    public interface IBaseEntity
    {
        int Id { get; set; }
        string UserId { get; set; }
        DateTime Date { get; set; }
        DateTime CreatedAt { get;  set; }
        bool isAudit { get; set; }
    }
}
