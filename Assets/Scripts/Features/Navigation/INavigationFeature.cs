using System.Threading.Tasks;

public interface INavigationFeature : IFeature 
{
    Task InstantiateNavigationFeature();
}