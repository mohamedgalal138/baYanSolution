using MediatR;

namespace baYan.Data.BackgroundJobs
{
    public class HangfireMediatorBridge(IPublisher publisher)
    {
        private readonly IPublisher _publisher = publisher;

        public async Task PublishNotification<TNotification>(TNotification notification) where TNotification : INotification
        {
            await _publisher.Publish(notification);
        }
    }
}
