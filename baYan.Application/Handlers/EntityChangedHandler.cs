using baYan.Application.Common.Interfaces;
using baYan.Application.Events;
using MediatR;


namespace baYan.Application.Handlers
{
    public class EntityChangedHandler : INotificationHandler<EntityChangedEvent>
    {

        public EntityChangedHandler()
        {
        }
        public async Task Handle(EntityChangedEvent notification, CancellationToken cancellationToken)
        {
        }
    }
}
