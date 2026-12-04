using UnityEngine;
using UnityEngine.TextCore.Text;

public class Battery : Item
{
    [SerializeField] private float _refillAmount = 80f;
    public override void Pick(PlayerCharacter playerCharacter)
    {
        base.Pick(playerCharacter);
        playerCharacter.Flashlight.SetBatteryLevel(_refillAmount);
    }
}
