using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceAccessor.Application.Entities
{
    public class Parameter
    {
        /// <summary>
        /// Name of the model's parameter.
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// Name of the stored procedure argument.
        /// </summary>
        public string ArgumentName { get; set; }

    }
}
