namespace Testcontainers.Solace;

/// <inheritdoc cref="ContainerBuilder{TBuilderEntity, TContainerEntity, TConfigurationEntity}" />
[PublicAPI]
public sealed class SolaceBuilder : ContainerBuilder<SolaceBuilder, SolaceContainer, SolaceConfiguration>
{
    public const string SolaceImage = "solace/solace-pubsub-standard:latest";

    public const ushort SmfPort = 55555;

    public const ushort ManagementPort = 8080;

    public const ushort MqttPort = 1883;

    public const ushort AmqpPort = 5672;

    public const ushort RestPort = 9000;

    public const string DefaultUsername = "admin";

    public const string DefaultPassword = "admin";

    /// <summary>
    /// Initializes a new instance of the <see cref="SolaceBuilder" /> class.
    /// </summary>
    public SolaceBuilder()
        : this(new SolaceConfiguration())
    {
        DockerResourceConfiguration = Init().DockerResourceConfiguration;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SolaceBuilder" /> class.
    /// </summary>
    /// <param name="resourceConfiguration">The Docker resource configuration.</param>
    private SolaceBuilder(SolaceConfiguration resourceConfiguration)
        : base(resourceConfiguration)
    {
        DockerResourceConfiguration = resourceConfiguration;
    }

    /// <inheritdoc />
    protected override SolaceConfiguration DockerResourceConfiguration { get; }

    /// <summary>
    /// Sets the Solace admin username.
    /// </summary>
    /// <param name="username">The Solace admin username.</param>
    /// <returns>A configured instance of <see cref="SolaceBuilder" />.</returns>
    public SolaceBuilder WithUsername(string username)
    {
        return Merge(DockerResourceConfiguration, new SolaceConfiguration(username: username))
            .WithEnvironment("username_admin_globalaccesslevel", username);
    }

    /// <summary>
    /// Sets the Solace admin password.
    /// </summary>
    /// <param name="password">The Solace admin password.</param>
    /// <returns>A configured instance of <see cref="SolaceBuilder" />.</returns>
    public SolaceBuilder WithPassword(string password)
    {
        return Merge(DockerResourceConfiguration, new SolaceConfiguration(password: password))
            .WithEnvironment("username_admin_password", password);
    }

    /// <summary>
    /// Sets the maximum number of client connections.
    /// </summary>
    /// <param name="maxConnectionCount">The maximum number of client connections.</param>
    /// <returns>A configured instance of <see cref="SolaceBuilder" />.</returns>
    public SolaceBuilder WithMaxConnectionCount(int maxConnectionCount)
    {
        return Merge(DockerResourceConfiguration, new SolaceConfiguration(maxConnectionCount: maxConnectionCount))
            .WithEnvironment("system_scaling_maxconnectioncount", maxConnectionCount.ToString());
    }

    /// <inheritdoc />
    public override SolaceContainer Build()
    {
        Validate();
        return new SolaceContainer(DockerResourceConfiguration);
    }

    /// <inheritdoc />
    protected override SolaceBuilder Init()
    {
        return base.Init()
            .WithImage(SolaceImage)
            .WithPortBinding(SmfPort, true)
            .WithPortBinding(ManagementPort, true)
            .WithPortBinding(MqttPort, true)
            .WithPortBinding(AmqpPort, true)
            .WithPortBinding(RestPort, true)
            .WithUsername(DefaultUsername)
            .WithPassword(DefaultPassword)
            .WithMaxConnectionCount(100)
            .WithCreateParameterModifier(parameters =>
            {
                // Solace requires shared memory of at least 1GB
                parameters.HostConfig.ShmSize = 1073741824; // 1GB in bytes

                // Configure ulimits as per Solace requirements
                parameters.HostConfig.Ulimits = new[]
                {
                    new Ulimit
                    {
                        Name = "nofile",
                        Soft = 2448,
                        Hard = 1048576,
                    },
                };
            })
            .WithWaitStrategy(Wait.ForUnixContainer()
                .UntilHttpRequestIsSucceeded(request =>
                    request.ForPort(ManagementPort).ForPath("/")));
    }

    /// <inheritdoc />
    protected override void Validate()
    {
        base.Validate();

        _ = Guard.Argument(DockerResourceConfiguration.Username, nameof(DockerResourceConfiguration.Username))
            .NotNull()
            .NotEmpty();

        _ = Guard.Argument(DockerResourceConfiguration.Password, nameof(DockerResourceConfiguration.Password))
            .NotNull()
            .NotEmpty();
    }

    /// <inheritdoc />
    protected override SolaceBuilder Clone(IResourceConfiguration<CreateContainerParameters> resourceConfiguration)
    {
        return Merge(DockerResourceConfiguration, new SolaceConfiguration(resourceConfiguration));
    }

    /// <inheritdoc />
    protected override SolaceBuilder Clone(IContainerConfiguration resourceConfiguration)
    {
        return Merge(DockerResourceConfiguration, new SolaceConfiguration(resourceConfiguration));
    }

    /// <inheritdoc />
    protected override SolaceBuilder Merge(SolaceConfiguration oldValue, SolaceConfiguration newValue)
    {
        return new SolaceBuilder(new SolaceConfiguration(oldValue, newValue));
    }
}
