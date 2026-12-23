using UnityEngine;
using UnityEngine.Events;

public class OneTimeAction : MonoBehaviour
{
    public UnityEvent onFirstTrigger;
    private bool _triggered = false;

    public void TriggerOnce()
    {
        if (_triggered) return;
        _triggered = true;
        onFirstTrigger?.Invoke();
    }
}