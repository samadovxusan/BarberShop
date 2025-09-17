namespace Barber.Domain.Common.Queries;

public struct QueryOptions()
{
    public QueryTrackingMode TrackingMode { get; set; }

    public QueryOptions(QueryTrackingMode trackingMode) : this() => TrackingMode = trackingMode;
}