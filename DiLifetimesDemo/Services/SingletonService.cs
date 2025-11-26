
public class SingletonService : ISampleService
{
    private readonly Guid _id = Guid.NewGuid();
    private readonly IServiceProvider _provider;

    public SingletonService(IServiceProvider provider)
    {
        _provider = provider;
    }

    public Guid GetId() => _id;

    public Guid GetScopedFromTemporaryScope()
    {
        using var scope = _provider.CreateScope();
        var scoped = scope.ServiceProvider.GetRequiredService<ScopedService>();
        return scoped.GetId();
    }
}
