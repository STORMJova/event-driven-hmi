using UnityEngine;

public class ConnectivityService : MonoBehaviour
{
    [SerializeField] private bool _isConnected = true;

    public bool isConnected()
    {
        return _isConnected;
    }

    public bool ToggleConnection()
    {
        _isConnected = !_isConnected;
        return _isConnected;
    }
}