using System.Collections;
using UnityEngine;

public class HideCloset : MonoBehaviour, IInteractable
{
    [SerializeField] private string _name;
    public string Name => _name;
    [SerializeField] private Transform _hidePosition;
    [SerializeField] private Transform _unhidePosition;
    [SerializeField] private float _duration;
    [SerializeField] private Door _door;
    private PlayerCharacter _hidingPlayer;
    private Coroutine _routine;
    private void OnDisable() => _routine = null;

    public bool CanInteract(PlayerCharacter playerCharacter)
    {
        return _routine == null && _hidePosition != null && _unhidePosition != null && _door != null;
    }
   
    public void Interact(PlayerCharacter playerCharacter)
    {
        if (_hidePosition == null || _unhidePosition == null || _door == null) return;
        if (_routine != null) return;

        _hidingPlayer = playerCharacter;
        _routine = StartCoroutine(_hidingPlayer.IsHiding ? UnHide() : Hide());
    }

    public IEnumerator Hide()
    {
        _hidingPlayer.SetControlEnabled(false);

        _door.Open();
        yield return new WaitWhile(() => _door.IsAnimating);
        yield return MovePlayer(_hidePosition.position, _hidePosition.eulerAngles.y);
    
        _door.Close();
        yield return new WaitWhile(() => _door.IsAnimating);

        _hidingPlayer.SetIsHiding(true, this);
        _hidingPlayer.Camera.SetCameraInputEnabled(true);
        _routine = null;
    }

    public IEnumerator UnHide()
    {
        _hidingPlayer.Camera.SetCameraInputEnabled(false);

        _door.Open();
        yield return new WaitWhile(() => _door.IsAnimating);
        yield return MovePlayer(_unhidePosition.position, _unhidePosition.eulerAngles.y);
        
        _door.Close();
        yield return new WaitWhile(() => _door.IsAnimating);

        _hidingPlayer.SetIsHiding(false);
        _hidingPlayer.SetControlEnabled(true);
        _routine = null;
    }
    private IEnumerator MovePlayer(Vector3 targetPosition, float targetYaw)
    {
        Transform player = _hidingPlayer.transform;
        CameraManager camera = _hidingPlayer.Camera;

        Vector3 startPosition = player.position;
        float startYaw = camera.CurrentYaw;
        float startPitch = camera.CurrentPitch;
        float time = 0f;

        while (time< _duration)
        {
            time += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(time / _duration));

            player.position = Vector3.Lerp(startPosition, targetPosition, t);
            camera.SetPanAxisValue(Mathf.LerpAngle(startYaw, targetYaw, t));
            camera.SetTiltAxisValue(Mathf.Lerp(startPitch, 0f, t));
            yield return null;
        }
        player.position = targetPosition;
        camera.SetPanAxisValue(targetYaw);
        camera.SetTiltAxisValue(0f);
    }
}
