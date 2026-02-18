using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.Moments;

public record GetMomentsRequest : IRequest<WrappedResult<GetMomentsResponse, GetMomentsError>>
{
};
// Renamed from GetMomentsRequest to GetMomentsRequest
