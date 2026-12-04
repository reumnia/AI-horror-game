using System;
using UnityEngine;

public class InteractDetector : MonoBehaviour
{
    [SerializeField] private PlayerCharacter _owner;
    [SerializeField] private InputManager _input;
    [SerializeField] private float _detectorDistance = 3f;
    [SerializeField] private float _detectorRadius = 0.15f;
    [SerializeField] private LayerMask _blockerLayer;
    [SerializeField] private LayerMask _interactableLayer;
    private Transform _cameraTransform;
    private IInteractable _detectedInteractableObject;
    public IInteractable Detected => _detectedInteractableObject;
    private void Awake()
    {
        if (Camera.main != null)
        _cameraTransform = Camera.main.transform;
    }
    private void OnEnable() => _input.OnInteractInput.AddListener(Interact);
    private void OnDisable() => _input.OnInteractInput.RemoveListener(Interact); 
    private void Update()
    {
        UpdateDetection();
    }

    private void UpdateDetection()
    {
        if (_owner.IsHiding && _owner.CurrentHideSpot != null)
        {
            _detectedInteractableObject = _owner.CurrentHideSpot;
            return;
        }
        _detectedInteractableObject = null;
        if (_cameraTransform == null) return;

        _detectedInteractableObject = Detect(_cameraTransform);
    }
    private IInteractable Detect(Transform camera)
    {
        Vector3 origin = camera.position;
        Vector3 dir = camera.forward;

        if (Physics.Raycast(origin, dir, out RaycastHit rayHit, _detectorDistance,
                           _interactableLayer, QueryTriggerInteraction.Ignore))
        {
            if (!IsBlocked(origin, rayHit.point))
            {
                IInteractable found = rayHit.collider.GetComponentInParent<IInteractable>();
                if (found != null) return found;
            }
        }
        RaycastHit[] hits = Physics.SphereCastAll(origin, _detectorRadius, dir, _detectorDistance,
                                                 _interactableLayer, QueryTriggerInteraction.Ignore);
        Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        IInteractable fallback = null;
        foreach (RaycastHit h in hits)
        {
            Vector3 point = h.distance > 0f ? h.point : h.collider.ClosestPoint(origin);
            if (IsBlocked(origin, point)) continue;

            IInteractable i = h.collider.GetComponentInParent<IInteractable>();
            if (i == null) continue;

            if (i is IPickable) return i;
            if (fallback == null) fallback = i;
        }
        return fallback;
    }
    private bool IsBlocked(Vector3 origin, Vector3 target)
    {
        Vector3 toTarget = target - origin;
        float dist = toTarget.magnitude - 0.02f;
        if (dist <= 0f) return false;

        return Physics.Raycast(origin, toTarget.normalized, dist, _blockerLayer, QueryTriggerInteraction.Ignore);
    } 
    public void Interact()
    {
        if (_detectedInteractableObject == null) return;
        _detectedInteractableObject.Interact(_owner);
    }
    private void OnDrawGizmosSelected()
    {
        Camera camera = Camera.main;
        if (camera == null) return;

        Transform t = camera.transform;
        bool hit = Physics.SphereCast(t.position,
                                   _detectorRadius * 0.5f,
                                   t.forward,
                                   out RaycastHit hitInfo,
                                   _detectorDistance,
                                   _interactableLayer);

        float distance = hit ? hitInfo.distance : _detectorDistance;
        Vector3 center = t.position + t.forward * distance;

        Gizmos.color = hit ? Color.green : Color.blue;
        Gizmos.DrawLine(t.position, center);
        Gizmos.DrawWireSphere(center, _detectorRadius);
    }
}

