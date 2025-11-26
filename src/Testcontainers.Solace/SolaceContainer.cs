namespace Testcontainers.Solace;

/// <inheritdoc cref="DockerContainer" />
[PublicAPI]
public sealed class SolaceContainer : DockerContainer
{
    private readonly SolaceConfiguration _configuration;

    /// <summary>
    /// Initializes a new instance of the <see cref="SolaceContainer" /> class.
    /// </summary>
    /// <param name="configuration">The container configuration.</param>
    public SolaceContainer(SolaceConfiguration configuration)
        : base(configuration)
    {
        _configuration = configuration;
    }

    /// <summary>
    /// Gets the Solace SMF (Solace Message Format) connection string.
    /// </summary>
    /// <returns>The SMF connection string.</returns>
    public string GetSmfConnectionString()
    {
        var endpoint = new UriBuilder("tcp", Hostname, GetMappedPublicPort(SolaceBuilder.SmfPort));
        return endpoint.ToString();
    }

    /// <summary>
    /// Gets the Solace MQTT connection string.
    /// </summary>
    /// <returns>The MQTT connection string.</returns>
    public string GetMqttConnectionString()
    {
        var endpoint = new UriBuilder("tcp", Hostname, GetMappedPublicPort(SolaceBuilder.MqttPort));
        return endpoint.ToString();
    }

    /// <summary>
    /// Gets the Solace AMQP connection string.
    /// </summary>
    /// <returns>The AMQP connection string.</returns>
    public string GetAmqpConnectionString()
    {
        var endpoint = new UriBuilder("amqp", Hostname, GetMappedPublicPort(SolaceBuilder.AmqpPort));
        endpoint.UserName = Uri.EscapeDataString(_configuration.Username);
        endpoint.Password = Uri.EscapeDataString(_configuration.Password);
        return endpoint.ToString();
    }

    /// <summary>
    /// Gets the Solace REST messaging connection string.
    /// </summary>
    /// <returns>The REST connection string.</returns>
    public string GetRestConnectionString()
    {
        var endpoint = new UriBuilder(Uri.UriSchemeHttp, Hostname, GetMappedPublicPort(SolaceBuilder.RestPort));
        return endpoint.ToString();
    }

    /// <summary>
    /// Gets the Solace PubSub+ Manager endpoint (SEMP).
    /// </summary>
    /// <returns>The management endpoint URL.</returns>
    public string GetManagementEndpoint()
    {
        var endpoint = new UriBuilder(Uri.UriSchemeHttp, Hostname, GetMappedPublicPort(SolaceBuilder.ManagementPort));
        return endpoint.ToString();
    }
}
