namespace TravelApp.BusinessLogic.DTOs.Locations;

/// <summary> DTO for creating a city </summary>
public class CreateCityDTO
{
    public int Id { get; set; }
    /// <summary> Name of the city</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary> Id of the country </summary>
    public int CountryId { get; set; }
}