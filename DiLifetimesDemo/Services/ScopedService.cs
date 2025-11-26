
public class ScopedService : ISampleService, IDisposable
{
    private readonly Guid _id = Guid.NewGuid();
    public Guid GetId() => _id;
    public void Dispose() {}
}
