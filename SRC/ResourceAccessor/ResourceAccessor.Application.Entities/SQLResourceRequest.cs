using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceAccessor.Application.Entities
{
    public class SQLResourceRequest <T>: ResourceRequest<T>
    {
        public List<Parameter> Parameters { get; set; }
    }
}
