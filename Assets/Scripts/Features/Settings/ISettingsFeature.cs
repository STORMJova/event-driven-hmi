using System.Threading.Tasks;

public interface ISettingsFeature : IFeature 
{
    Task InstantiateSettingsFeature();
}