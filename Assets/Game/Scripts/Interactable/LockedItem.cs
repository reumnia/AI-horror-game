using UnityEngine;

public class LockedItem : MonoBehaviour
{
    [SerializeField] private Collider[] _colliders;
    [SerializeField] private bool _startLocked = true;

    private void Awake()
    {
        SetLocked(_startLocked);
    }

    public void Unlock()
    {
        SetLocked(false);
    }

    public void Lock()
    {
        SetLocked(true);
    }

    private void SetLocked(bool locked)
    {
        for (int i = 0; i < _colliders.Length; i++)
        {
            if (_colliders[i] != null)
            {
                _colliders[i].enabled = !locked;
            }
        }
    }
}
