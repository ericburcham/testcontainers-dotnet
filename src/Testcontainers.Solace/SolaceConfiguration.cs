namespace Testcontainers.Solace;

/// <inheritdoc cref="ContainerConfiguration" />
[PublicAPI]
public sealed class SolaceConfiguration : ContainerConfiguration
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SolaceConfiguration" /> class.
    /// </summary>
    /// <param name="username">The Solace admin username.</param>
    /// <param name="password">The Solace admin password.</param>
    /// <param name="maxConnectionCount">The maximum number of client connections.</param>
    public SolaceConfiguration(
        string username = null,
        string password = null,
        int? maxConnectionCount = null)
    {
        Username = username;
        Password = password;
        MaxConnectionCount = maxConnectionCount;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SolaceConfiguration" /> class.
    /// </summary>
    /// <param name="resourceConfiguration">The Docker resource configuration.</param>
    public SolaceConfiguration(IResourceConfiguration<CreateContainerParameters> resourceConfiguration)
        : base(resourceConfiguration)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SolaceConfiguration" /> class.
    /// </summary>
    /// <param name="resourceConfiguration">The Docker resource configuration.</param>
    public SolaceConfiguration(IContainerConfiguration resourceConfiguration)
        : base(resourceConfiguration)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SolaceConfiguration" /> class.
    /// </summary>
    /// <param name="resourceConfiguration">The Docker resource configuration.</param>
    public SolaceConfiguration(SolaceConfiguration resourceConfiguration)
        : this(new SolaceConfiguration(), resourceConfiguration)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SolaceConfiguration" /> class.
    /// </summary>
    /// <param name="oldValue">The old Docker resource configuration.</param>
    /// <param name="newValue">The new Docker resource configuration.</param>
    public SolaceConfiguration(SolaceConfiguration oldValue, SolaceConfiguration newValue)
        : base(oldValue, newValue)
    {
        Username = BuildConfiguration.Combine(oldValue.Username, newValue.Username);
        Password = BuildConfiguration.Combine(oldValue.Password, newValue.Password);
        MaxConnectionCount = BuildConfiguration.Combine(oldValue.MaxConnectionCount, newValue.MaxConnectionCount);
    }

    /// <summary>
    /// Gets the Solace admin username.
    /// </summary>
    public string Username { get; }

    /// <summary>
    /// Gets the Solace admin password.
    /// </summary>
    public string Password { get; }

    /// <summary>
    /// Gets the maximum number of client connections.
    /// </summary>
    public int? MaxConnectionCount { get; }
}
