using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceAccessor.Application.Entities
{
    public class Config
    {
        public string ConnectionString { get; set; }
        public ResourceProviderType ResourceProviderType { get; set; }
    }

}
