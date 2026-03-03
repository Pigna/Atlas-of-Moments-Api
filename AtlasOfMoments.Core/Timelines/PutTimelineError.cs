﻿namespace AtlasOfMoments.Core.Timelines;

public enum PutTimelineError
{
    TimelineNotFound,
    NameRequired,
    ErrorUpdatingTimeline,
    MapComponentNotFound,
    MapComponentMustBeWorld
}
