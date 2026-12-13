using UnityEngine;

public class DropObjectGameEvent : GameEventBase
{
    [SerializeField] private Rigidbody _dropObjectPhysics;

    public override void Trigger()
    {
        if (_dropObjectPhysics != null)
        {
            _dropObjectPhysics.useGravity = true;
        }
        else
        {
            Debug.LogWarning("Drop Object Physics belum diisi pada " + name, this);
        }
        base.Trigger();
    }
}
