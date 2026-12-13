using UnityEngine;
public class PlayerCharacter : MonoBehaviour
{
    [SerializeField] private PlayerCharacterMovement _movement;
    [SerializeField] private PlayerStamina _stamina;
    [SerializeField] private InventoryManager _inventory;
    [SerializeField] private CameraManager _camera;
    [SerializeField] private Flashlight _flashlight;
    [SerializeField] private PlayerDeathSequence _deathSequence;

    public Flashlight Flashlight => _flashlight;
    public PlayerCharacterMovement Movement => _movement;
    public PlayerStamina Stamina => _stamina;
    public InventoryManager Inventory => _inventory;
    public CameraManager Camera => _camera;
    private CharacterController _controller;
    public HideCloset CurrentHideSpot {get; private set;}
    public bool IsHiding { get; private set; }
    public bool IsDead { get; private set; }
    public void Death()
    {
        if (IsDead)
        {
            return;
        }
        IsDead = true;
        SetControlEnabled(false);

        if (_deathSequence != null)
        {
            _deathSequence.PlayDeath();
        }
        else
        {
            Debug.Log("Lose!");
        }
    }
    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
        if (_deathSequence == null)
        {
            _deathSequence = GetComponent<PlayerDeathSequence>();
        }
    }
    private void Update()
    {
        if (!Movement.enabled) Stamina.Tick(false);
    }
    public void SetIsHiding(bool isHiding, HideCloset spot = null)
    {
        IsHiding = isHiding;
        CurrentHideSpot = isHiding ? spot : null;
    }
    public void SetControlEnabled(bool isEnabled)
    {
        Movement.enabled = isEnabled;
        _controller.enabled = isEnabled;
        Camera.SetCameraInputEnabled(isEnabled);
    }
}
