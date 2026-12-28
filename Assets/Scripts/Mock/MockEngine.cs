using UnityEngine;
using System;

public class MockEngine : MonoBehaviour
{
    public static event Action<int, int> OnTelemetryUpdated;

    private float _timer;

    void Update()
    {
        _timer += Time.deltaTime;
        
        int currentSpeed = (int)(Mathf.Abs(Mathf.Sin(_timer * 0.5f)) * 130); 
        
        int currentRpm = 800 + (currentSpeed * 45) + (int)(Mathf.PingPong(_timer * 100, 150)); 

        OnTelemetryUpdated?.Invoke(currentSpeed, currentRpm);
    }
}
