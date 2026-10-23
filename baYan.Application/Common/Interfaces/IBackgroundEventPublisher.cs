using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Common.Interfaces
{
    public interface IBackgroundEventPublisher
    {
        void PublishBackground<TNotification>(TNotification notification) where TNotification : INotification;
    }
}
