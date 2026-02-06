using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.Events;

public class GetEventsRequest : IRequest<WrappedResult<GetEventsResponse, GetEventsError>>
{
    
};
// This class is empty for now, but will probably use Sieve for filtering