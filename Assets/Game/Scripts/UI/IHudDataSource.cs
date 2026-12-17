public interface IHudDataSource
{
    float Stamina01 { get; }
    bool IsStaminaActive { get; }
    bool IsStaminaExhausted { get; }
    bool HasFlashlight { get; }
    float Battery01 { get; }
    bool IsFlashlightOn { get; }
    bool IsHudVisible { get; }
}
