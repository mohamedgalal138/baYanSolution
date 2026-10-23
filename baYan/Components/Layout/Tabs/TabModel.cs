using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Components.Layout.Tabs
{
    public class TabModel
    {
        public Guid Id { get; } = Guid.NewGuid();

        /// <summary>بيتغير عند ForceReload — تغييره = إعادة إنشاء المكون من الصفر</summary>
        public Guid InstanceId { get; set; } = Guid.NewGuid();

        public string Title { get; set; } = string.Empty;
        public Type ComponentType { get; }
        public Dictionary<string, object> Parameters { get; }

        public TabModel(string title, Type componentType, Dictionary<string, object>? parameters)
        {
            Title = title;
            ComponentType = componentType;
            // نسخة — عشان محدش يعدلها من بره بعد الإنشاء
            Parameters = parameters is null
                ? new Dictionary<string, object>()
                : new Dictionary<string, object>(parameters);
        }

    }
}
