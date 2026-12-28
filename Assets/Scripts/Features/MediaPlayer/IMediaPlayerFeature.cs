using System.Threading.Tasks;

public interface IMediaPlayerFeature : IFeature 
{
    Task InstantiateMediaPlayerFeature();
}