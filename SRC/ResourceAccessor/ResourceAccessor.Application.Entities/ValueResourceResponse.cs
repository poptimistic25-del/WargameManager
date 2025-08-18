using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceAccessor.Application.Entities
{
    public class ValueResourceResponse <T>: ResourceResponse
    {
        public T Response { get; set; }
    }
}
