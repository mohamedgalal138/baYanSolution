using baYan.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace baYan.Data.Common
{
    public class EventStore
    {
        public int Id { get; set; } // Auto-increment
        public int AggregateId { get; set; } // ID بتاع العميل أو الفاتورة
        public string AggregateType { get; set; } // "Client", "Invoice", "Payment"
        public EventType EventType { get; set; } // "PaymentCreated", "InvoiceVoided"
        public string Data { get; set; } // الـ Payload نفسه كـ JSON
        public string UserBy { get; set; } // مين الموظف اللي عمل الحركة دي
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
