using baYan.Application.Common.Interfaces;
using Hangfire;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Data.BackgroundJobs
{
    public class HangfireEventPublisher(IBackgroundJobClient backgroundJobClient ) : IBackgroundEventPublisher
    {
        private readonly IBackgroundJobClient _backgroundJobClient = backgroundJobClient;

        public void PublishBackground<TNotification>(TNotification notification) where TNotification : INotification
        {
            _backgroundJobClient.Enqueue<HangfireMediatorBridge>(b =>
            b.PublishNotification(notification));

        }


    }
}
