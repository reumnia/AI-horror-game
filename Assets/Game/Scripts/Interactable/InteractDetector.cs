using UnityEngine;

public class InteractDetector : MonoBehaviour
{
    [SerializeField] private PlayerCharacter _owner;
    [SerializeField] private float _detectorDistance;
    [SerializeField] private Vector3 _detectorBoxSize = Vector3.one;
    [SerializeField] private LayerMask _interactableLayer;

    private IInteractable _detectedInteractableObject;
    private bool _isInteracting;

    private void Update()
    {
        UpdateDetection();
    }

    private void UpdateDetection()
    {
        if (_isInteracting)
        {
            _isInteracting = false;
            return;
        }
        Transform cameraTransform = Camera.main.transform;
        bool isDetectingInteractable = Physics.BoxCast(cameraTransform.position,
                                                        _detectorBoxSize * 0.5f, 
                                                        cameraTransform.forward,
                                                        out RaycastHit hitInfo,
                                                        Quaternion.identity,
                                                        _detectorDistance,
                                                        _interactableLayer);
        if (isDetectingInteractable)
        {
            IInteractable interactable = hitInfo.collider.gameObject.GetComponent<IInteractable>();
            if (interactable != null)
            {
                _detectedInteractableObject = interactable;
            }
        }                                                
    }
    public void Interact()
    {
        if (_detectedInteractableObject != null)
        {
            _detectedInteractableObject.Interact(_owner);
            _detectedInteractableObject = null;
            _isInteracting = true;
        }
    }
    private void OnDrawGizmosSelected()
    {
        Transform cameraTransform = Camera.main.transform;
        Gizmos.color = Color.blue;
        bool isDetectingInteractable = Physics.BoxCast(cameraTransform.position, _detectorBoxSize * 0.5f, cameraTransform.forward, out RaycastHit hitInfo, Quaternion.identity, _detectorDistance, _interactableLayer);
        if (isDetectingInteractable)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(cameraTransform.position, cameraTransform.position + cameraTransform.forward * hitInfo.distance);
            Gizmos.DrawWireCube(cameraTransform.position + cameraTransform.forward * hitInfo.distance, _detectorBoxSize); 
        }
        else
        {
            Gizmos.DrawLine(cameraTransform.position, cameraTransform.position + cameraTransform.forward * _detectorDistance);
            Gizmos.DrawWireCube(cameraTransform.position + cameraTransform.forward * _detectorDistance, _detectorBoxSize);
        }
    }
}

