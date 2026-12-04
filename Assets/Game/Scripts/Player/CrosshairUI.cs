using UnityEngine.UI;
using UnityEngine;

[RequireComponent(typeof(Image))]
public class CrosshairUI : MonoBehaviour
{
    [SerializeField] private InteractDetector _detector;
    [SerializeField] private PlayerCharacter _player;
    [Header("Sprites")]
    [SerializeField] private Sprite _defaultSprite;
    [SerializeField] private Sprite _interactableSprite;
    [SerializeField] private Sprite _blockedSprite;

    private Image _image;
    private void Awake()
    {
        _image = GetComponent<Image>();
        _image.raycastTarget = false;
    }
    private void Update()
    {
        IInteractable target = _detector.Detected;
        Sprite next = _defaultSprite;
        if (target != null)
        {
            next = target.CanInteract(_player) ? _interactableSprite : _blockedSprite;
        }
        if (_image.sprite != next)
            _image.sprite = next;
    }
}
