using UnityEngine;

public class VehicleDataSimulator : MonoBehaviour
{
    private IBroadcaster _broadcaster;
    
    private float _currentRPM = 1000f;
    private float _currentSpeed = 0f;
    private float _timeAccumulator = 0f;

    public void Initialize(IBroadcaster broadcaster)
    {
        _broadcaster = broadcaster;
    }

    void Update()
    {
        if (_broadcaster == null) return;

        _timeAccumulator += Time.deltaTime;

        _currentRPM = 1000f + Mathf.PingPong(_timeAccumulator * 1500f, 6000f); 
        _currentSpeed = _currentRPM / 35f; 

        var data = new TelemetryDataEvent
        {
            RPM = Mathf.RoundToInt(_currentRPM),
            Speed = Mathf.RoundToInt(_currentSpeed),
            Gear = _currentSpeed > 100 ? "4" : (_currentSpeed > 50 ? "3" : "2")
        };

        _broadcaster.Broadcast(data);
    }
}