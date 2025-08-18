using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceAccessor.Application.Entities
{
    public class ListResourceResponse <T>: ResourceResponse
    {
        public List<T> Response { get; set; } = new List<T>();
    }
    
}
