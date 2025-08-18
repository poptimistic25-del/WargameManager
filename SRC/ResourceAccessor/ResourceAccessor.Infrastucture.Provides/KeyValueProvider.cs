using ResourceAccessor.Application.Entities;
using ResourceAccessor.Infrastucture.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceAccessor.Infrastucture.Provides
{
    public class KeyValueProvider : IResourceProvider

    {
        public ListResourceResponse<T> GetListResource<T>(ResourceRequest<T> request)
        {
            throw new NotImplementedException();
        }

        public ResourceResponse GetResource<T>(ResourceRequest<T> request)
        {
            throw new NotImplementedException();
        }

        public ValueResourceResponse<T> GetSingleResource<T>(ResourceRequest<T> request)
        {
            throw new NotImplementedException();
        }
    }
}
