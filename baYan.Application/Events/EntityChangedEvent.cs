using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Events
{
    public record  EntityChangedEvent(Guid Id, string EntityName, string Action) : INotification;

}
