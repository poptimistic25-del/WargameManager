using ResourceAccessor.Application.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceAccessor.Infrastucture.Contracts
{
    public interface IResourceProvider
    {
        ValueResourceResponse <T> GetSingleResource<T>(ResourceRequest<T> request);
        ListResourceResponse<T> GetListResource<T>(ResourceRequest<T> request);
        ResourceResponse GetResource <T> (ResourceRequest <T> request);

    }
}
