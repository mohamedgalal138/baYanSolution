using baYan.Application.Common.Interfaces;
using baYan.Data.Common;
using baYan.Data.Data;
using baYan.Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Data.Services
{
    public class EventStoreService(AppDbContext context) : IEventStoreService
    {
        private readonly AppDbContext _context = context;
        public async Task SaveEventAsync<T>(int aggregateId, T domainEvent, string userId , EventType eventType) where T : INotification
        {
            var eventlog = new EventStore
            {
                AggregateId = aggregateId,
                AggregateType = typeof(T).Name,
                EventType = eventType,
                Data = System.Text.Json.JsonSerializer.Serialize(domainEvent),
                UserBy = userId,
                CreatedAt = DateTime.Now
            };

            _context.EventStores.Add(eventlog);
            await _context.SaveChangesAsync();

        }
    }
}
