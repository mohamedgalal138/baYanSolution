using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Domain.DTO
{
    public class PageResultResponse<T> where T : class
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public double ModelCount {  get; set; }
        public int PageCount 
        {
            get

            {
                return ((int)Math.Ceiling(ModelCount / PageSize));
            }
        }

        public IEnumerable<T> model { get; set; }

    }
}
