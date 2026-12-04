using System.Collections;
using UnityEngine;

public class DrawerContents : MonoBehaviour
{
    private Door _door;
    private Collider[] _itemColliders;
    private int _pendingItems;
    private bool _isOpen;

    private void Awake()
    {
        _door = GetComponent<Door>();
        _itemColliders = GetItemColliders();

        _pendingItems = GetComponentsInChildren<RigidBodyForItem>(true).Length;
    }

    private void OnEnable()
    {
        _door.OnDoorOpen.AddListener(HandleOpen);
        _door.OnDoorClose.AddListener(HandleClose);
    }

    private void OnDisable()
    {
        _door.OnDoorOpen.RemoveListener(HandleOpen);
        _door.OnDoorClose.RemoveListener(HandleClose);
    }

    private IEnumerator Start()
    {
        if (_pendingItems == 0)
        {
            SetItemColliders(false);
            yield break;
        }

        yield return new WaitForSeconds(3f);
        if (_pendingItems > 0)
        {
            _pendingItems = 0;
            if (!_isOpen) SetItemColliders(false);
        }
    }
    private void RigidBodyForItem()
    {
        _pendingItems = Mathf.Max(0, _pendingItems - 1);
        if (_pendingItems == 0 && !_isOpen)
        {
            SetItemColliders(false);
        }
    }
    private void HandleOpen()
    {
        _isOpen = true;
        SetItemColliders(true);
    }

    private void HandleClose()
    {
        _isOpen = false;
        SetItemColliders(false);
    }
    private Collider[] GetItemColliders()
    {
        Collider[] all = GetComponentsInChildren<Collider>(true);
        var result = new System.Collections.Generic.List<Collider>();
        foreach (Collider c in all)
        {
            if (c.GetComponentInParent<IPickable>() != null)
               result.Add(c);
        }
        return result.ToArray();
    }
    private void SetItemColliders(bool value)
    {
        foreach (Collider c in _itemColliders)
        {
            if (c != null) c.enabled = value;
        }
    }
}
