using System.Text.Json.Serialization;

namespace VideoGameLibraryCopilot.Models
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum Platform
    {
        Unknown = 0,
        PC,
        PlayStation,
        Xbox,
        NintendoSwitch,
        Mobile,
        Stadia,
        Other
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum Genre
    {
        Unknown = 0,
        Action,
        Adventure,
        RolePlaying,
        Strategy,
        Simulation,
        Sports,
        Puzzle,
        Racing,
        Shooter,
        Indie,
        Other
    }
}
