public interface IFeature { }
public interface IFeatureInternal : IFeature { }

public abstract class BaseFeature : IFeature, IFeatureInternal
{
    protected readonly Client _client;

    public BaseFeature(Client client)
    {
        _client = client;
    }
}
