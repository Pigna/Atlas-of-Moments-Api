using System;
using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.Moments;

public class GetMomentRequest : IRequest<WrappedResult<GetMomentResponse, GetMomentError>>
{
    public Guid Id { get; set; }
}
// Renamed from GetMomentRequest to GetMomentRequest
