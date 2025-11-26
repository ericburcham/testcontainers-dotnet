namespace Testcontainers.Solace;

public sealed class SolaceContainerTest : IAsyncLifetime
{
    private readonly SolaceContainer _solaceContainer = new SolaceBuilder().Build();

    public async ValueTask InitializeAsync()
    {
        await _solaceContainer.StartAsync()
            .ConfigureAwait(false);
    }

    public ValueTask DisposeAsync()
    {
        return _solaceContainer.DisposeAsync();
    }

    [Fact]
    [Trait(nameof(DockerCli.DockerPlatform), nameof(DockerCli.DockerPlatform.Linux))]
    public void ConnectionStringIsNotNull()
    {
        // Given
        var smfConnectionString = _solaceContainer.GetSmfConnectionString();
        var mqttConnectionString = _solaceContainer.GetMqttConnectionString();
        var amqpConnectionString = _solaceContainer.GetAmqpConnectionString();
        var restConnectionString = _solaceContainer.GetRestConnectionString();
        var managementEndpoint = _solaceContainer.GetManagementEndpoint();

        // Then
        Assert.NotNull(smfConnectionString);
        Assert.NotNull(mqttConnectionString);
        Assert.NotNull(amqpConnectionString);
        Assert.NotNull(restConnectionString);
        Assert.NotNull(managementEndpoint);
    }

    [Fact]
    [Trait(nameof(DockerCli.DockerPlatform), nameof(DockerCli.DockerPlatform.Linux))]
    public void SmfConnectionStringIsValid()
    {
        // Given
        var connectionString = _solaceContainer.GetSmfConnectionString();

        // Then
        Assert.StartsWith("tcp://", connectionString);
        Assert.Contains(":", connectionString);
    }

    [Fact]
    [Trait(nameof(DockerCli.DockerPlatform), nameof(DockerCli.DockerPlatform.Linux))]
    public void AmqpConnectionStringContainsCredentials()
    {
        // Given
        var connectionString = _solaceContainer.GetAmqpConnectionString();

        // Then
        Assert.StartsWith("amqp://", connectionString);
        Assert.Contains("admin", connectionString);
    }

    [Fact]
    [Trait(nameof(DockerCli.DockerPlatform), nameof(DockerCli.DockerPlatform.Linux))]
    public void ManagementEndpointIsHttpUrl()
    {
        // Given
        var managementEndpoint = _solaceContainer.GetManagementEndpoint();

        // Then
        Assert.StartsWith("http://", managementEndpoint);
    }
}
