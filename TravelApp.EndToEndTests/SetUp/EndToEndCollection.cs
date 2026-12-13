namespace TravelApp.EndToEndTests.Setup;
//Definerer en test collection med navnet EndToEnd.
/// <summary>Shares the E2E test environment across test classes.</summary>
[CollectionDefinition("EndToEnd")]

//Fortæller xUnit, at alle testklasser i denne collection skal dele den samme instans af EndToEndFixture.
public class EndToEndCollection : ICollectionFixture<EndToEndFixture>
{

}