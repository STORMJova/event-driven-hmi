using System.Threading.Tasks;

public interface ITelemetryFeature : IFeature 
{
    Task InstantiateTelemetryFeature();
}