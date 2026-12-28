using System.Threading.Tasks;

public interface IToastFeature : IFeature 
{
    Task InstantiateToastFeature();
    void ShowToast(string message, float duration = 2.5f);
}