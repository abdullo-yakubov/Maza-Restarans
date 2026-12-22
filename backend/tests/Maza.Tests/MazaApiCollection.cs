namespace Maza.Tests;

[CollectionDefinition(Name)]
public class MazaApiCollection : ICollectionFixture<MazaApiFactory>
{
    public const string Name = "MazaApi";
}
