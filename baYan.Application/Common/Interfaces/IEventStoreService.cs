using baYan.Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Common.Interfaces
{
    public interface IEventStoreService
    {
        Task SaveEventAsync<T>(int aggregateId, T domainEvent, string userId , EventType eventType) where T : INotification;
    }
}
