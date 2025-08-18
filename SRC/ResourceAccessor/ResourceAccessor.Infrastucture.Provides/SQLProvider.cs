using ResourceAccessor.Application.Entities;
using ResourceAccessor.Infrastucture.Contracts;

namespace ResourceAccessor.Infrastucture.Provides
{
    public class SQLProvider : IResourceProvider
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
