
public class TransientService : ISampleService
{
    private readonly Guid _id = Guid.NewGuid();
    public Guid GetId() => _id;
}
