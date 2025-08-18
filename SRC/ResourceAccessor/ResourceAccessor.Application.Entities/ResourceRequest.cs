using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceAccessor.Application.Entities
{
    public class ResourceRequest <T>
    {
        public Guid RequestID { get; set; }
        public string Name { get; set; }
        public T Model { get; set; }
    }
}
