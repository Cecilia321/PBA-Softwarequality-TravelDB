using System.Text.Json.Serialization;

namespace TravelApp.BusinessLogic.Models;

/// <summary>The progress of a trip.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<TripStatus>))]
public enum TripStatus : byte
{
    /// <summary>The trip is planned and has not started.</summary>
    Planned = 0,

    /// <summary>The trip has started and is not completed.</summary>
    Started = 1,

    /// <summary>The trip is completed.</summary>
    Completed = 2
}
