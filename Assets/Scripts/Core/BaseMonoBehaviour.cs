using UnityEngine;

public abstract class BaseMonoBehaviour<TFeatureInternal> : MonoBehaviour where TFeatureInternal : IFeatureInternal
{
    protected TFeatureInternal _feature;
    protected bool _isInitialized;

    public void Initialize(TFeatureInternal feature)
    {
        _feature = feature;
        _isInitialized = true;
        ManagedAwake();
    }

    protected virtual void ManagedAwake() { }
}