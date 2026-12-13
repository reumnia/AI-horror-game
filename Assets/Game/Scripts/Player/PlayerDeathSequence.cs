using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class PlayerDeathSequence : MonoBehaviour
{
    [SerializeField] private Transform _playerRoot;
    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private Transform _entityFocusPoint;
    [SerializeField] private Behaviour[] _disableOnDeath;
    [SerializeField] private CanvasGroup _fadeGroup;
    [SerializeField] private Rigidbody[] _controlledBodies;
    [SerializeField] private Transform[] _controlledTransforms;
    [SerializeField] private LayerMask _groundMask = ~0;
    [SerializeField] private float _holdDuration = 2.4f;
    [SerializeField] private float _liftHeight = 1.8f;
    [SerializeField] private float _liftDelay = 0.2f;
    [SerializeField] private float _liftDuration = 1.4f;
    [SerializeField] private float _floatAmplitude = 0.12f;
    [SerializeField] private float _floatFrequency = 2.4f;
    [SerializeField] private float _driftAmplitude = 0.08f;
    [SerializeField] private float _driftFrequency = 1.5f;
    [SerializeField] private float _tiltAmount = 5f;
    [SerializeField] private float _tiltSpeed = 3.2f;
    [SerializeField] private float _lookSharpness = 3.5f;
    [SerializeField] private float _controlledObjectLiftHeight = 1.2f;
    [SerializeField] private float _controlledObjectFloatAmp = 0.15f;
    [SerializeField] private float _slamSpeed = 18f;
    [SerializeField] private float _slamGroundOffset = 0.15f;
    [SerializeField] private float _slamImpactShake = 0.18f;
    [SerializeField] private float _slamImpactDuration = 0.25f;
    [SerializeField] private float _fadeDuration = 1f;
    [SerializeField] private float _endDelay = 1f;
    [SerializeField] private bool _reloadScene = true;

    public UnityEvent OnDeathFinished;

    private bool _isDead;

    private void Awake()
    {
        if (_playerRoot == null)
        {
            _playerRoot = transform;
        }
    }

    public void PlayDeath()
    {
        if (_isDead)
        {
            return;
        }
        _isDead = true;
        StartCoroutine(DeathRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        for (int i = 0; i < _disableOnDeath.Length; i++)
        {
            if (_disableOnDeath[i] != null)
            {
                _disableOnDeath[i].enabled = false;
            }
        }

        PrepareControlledBodies();
        yield return LiftByEntity();
        yield return SlamToGround();
        yield return Fade();

        OnDeathFinished?.Invoke();
        if (_endDelay > 0f)
        {
            yield return new WaitForSeconds(_endDelay);
        }
        if (_reloadScene)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    private void PrepareControlledBodies()
    {
        if (_controlledBodies == null)
        {
            return;
        }

        for (int i = 0; i < _controlledBodies.Length; i++)
        {
            Rigidbody rb = _controlledBodies[i];
            if (rb == null)
            {
                continue;
            }
            rb.useGravity = false;
            rb.isKinematic = true;
        }
    }

    private IEnumerator LiftByEntity()
    {
        float total = Mathf.Max(_holdDuration, _liftDelay + _liftDuration);
        Vector3 rootOrigin = _playerRoot != null ? _playerRoot.position : transform.position;
        Vector3 camLocalOrigin = _cameraTransform != null ? _cameraTransform.localPosition : Vector3.zero;
        Quaternion camLocalBaseRot = _cameraTransform != null ? _cameraTransform.localRotation : Quaternion.identity;

        Vector3[] bodyOrigins = new Vector3[_controlledBodies != null ? _controlledBodies.Length : 0];
        if (_controlledBodies != null)
        {
            for (int i = 0; i < _controlledBodies.Length; i++)
            {
                if (_controlledBodies[i] != null)
                {
                    bodyOrigins[i] = _controlledBodies[i].position;
                }
            }
        }

        Vector3[] trOrigins = new Vector3[_controlledTransforms != null ? _controlledTransforms.Length : 0];
        if (_controlledTransforms != null)
        {
            for (int i = 0; i < _controlledTransforms.Length; i++)
            {
                if (_controlledTransforms[i] != null)
                {
                    trOrigins[i] = _controlledTransforms[i].position;
                }
            }
        }

        float seedX = Random.value * 100f;
        float seedZ = Random.value * 100f;
        float elapsed = 0f;

        while (elapsed < total)
        {
            elapsed += Time.deltaTime;

            float liftProgress = _liftDuration > 0f ? Mathf.Clamp01((elapsed - _liftDelay) / _liftDuration) : 1f;
            float ease = Mathf.SmoothStep(0f, 1f, liftProgress);

            float floatWave = Mathf.Sin(elapsed * _floatFrequency) * _floatAmplitude * ease;
            float driftX = (Mathf.PerlinNoise(seedX, elapsed * _driftFrequency) - 0.5f) * 2f * _driftAmplitude * ease;
            float driftZ = (Mathf.PerlinNoise(seedZ, elapsed * _driftFrequency) - 0.5f) * 2f * _driftAmplitude * ease;

            if (_playerRoot != null)
            {
                Vector3 targetRootPos = rootOrigin + new Vector3(driftX, (_liftHeight * ease) + floatWave, driftZ);
                _playerRoot.position = targetRootPos;
            }

            if (_cameraTransform != null)
            {
                Vector3 targetCamLocal = camLocalOrigin + new Vector3(0f, floatWave * 0.5f, 0f);
                _cameraTransform.localPosition = targetCamLocal;

                Quaternion targetRot = camLocalBaseRot;
                if (_entityFocusPoint != null)
                {
                    Vector3 toFocus = _entityFocusPoint.position - _cameraTransform.position;
                    if (toFocus.sqrMagnitude > 0.0001f)
                    {
                        Quaternion worldLook = Quaternion.LookRotation(toFocus);
                        targetRot = _cameraTransform.parent != null
                            ? Quaternion.Inverse(_cameraTransform.parent.rotation) * worldLook
                            : worldLook;
                    }
                }

                float tiltX = Mathf.Sin(elapsed * _tiltSpeed) * _tiltAmount * ease;
                float tiltZ = Mathf.Cos(elapsed * (_tiltSpeed * 0.8f)) * _tiltAmount * ease;
                Quaternion sway = Quaternion.Euler(tiltX, 0f, tiltZ);

                float blend = 1f - Mathf.Exp(-_lookSharpness * Time.deltaTime);
                camLocalBaseRot = Quaternion.Slerp(camLocalBaseRot, targetRot, blend);
                _cameraTransform.localRotation = camLocalBaseRot * sway;
            }

            UpdateControlledObjects(elapsed, ease, bodyOrigins, trOrigins);

            yield return null;
        }
    }

    private IEnumerator SlamToGround()
    {
        if (_playerRoot == null)
        {
            yield break;
        }

        Vector3 startPos = _playerRoot.position;
        float targetY = startPos.y - _liftHeight;

        if (Physics.Raycast(startPos + Vector3.up * 0.2f, Vector3.down, out RaycastHit hit, 25f, _groundMask, QueryTriggerInteraction.Ignore))
        {
            targetY = hit.point.y + _slamGroundOffset;
        }

        Vector3 landPos = new Vector3(startPos.x, targetY, startPos.z);

        while (Mathf.Abs(_playerRoot.position.y - landPos.y) > 0.02f)
        {
            Vector3 nextPos = Vector3.MoveTowards(_playerRoot.position, landPos, _slamSpeed * Time.deltaTime);
            _playerRoot.position = nextPos;
            yield return null;
        }

        _playerRoot.position = landPos;

        if (_cameraTransform != null && _slamImpactShake > 0f && _slamImpactDuration > 0f)
        {
            Vector3 camBasePos = _cameraTransform.localPosition;
            float shakeElapsed = 0f;
            while (shakeElapsed < _slamImpactDuration)
            {
                shakeElapsed += Time.deltaTime;
                float strength = (1f - (shakeElapsed / _slamImpactDuration)) * _slamImpactShake;
                _cameraTransform.localPosition = camBasePos + new Vector3(
                    Random.Range(-strength, strength),
                    Random.Range(-strength, strength),
                    Random.Range(-strength, strength));
                yield return null;
            }
            _cameraTransform.localPosition = camBasePos;
        }
    }

    private void UpdateControlledObjects(float elapsed, float ease, Vector3[] bodyOrigins, Vector3[] trOrigins)
    {
        if (_controlledBodies != null)
        {
            for (int i = 0; i < _controlledBodies.Length; i++)
            {
                Rigidbody rb = _controlledBodies[i];
                if (rb == null)
                {
                    continue;
                }
                float wave = Mathf.Sin(elapsed * (_floatFrequency + i * 0.4f) + i) * _controlledObjectFloatAmp * ease;
                Vector3 nextPos = bodyOrigins[i] + new Vector3(0f, (_controlledObjectLiftHeight * ease) + wave, 0f);
                rb.MovePosition(nextPos);
                rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, 35f * Time.deltaTime * ease, 0f));
            }
        }

        if (_controlledTransforms != null)
        {
            for (int i = 0; i < _controlledTransforms.Length; i++)
            {
                Transform tr = _controlledTransforms[i];
                if (tr == null)
                {
                    continue;
                }
                float wave = Mathf.Cos(elapsed * (_floatFrequency + i * 0.35f) + i) * _controlledObjectFloatAmp * ease;
                tr.position = trOrigins[i] + new Vector3(0f, (_controlledObjectLiftHeight * ease) + wave, 0f);
                tr.Rotate(0f, 35f * Time.deltaTime * ease, 0f, Space.World);
            }
        }
    }

    private IEnumerator Fade()
    {
        if (_fadeGroup == null)
        {
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < _fadeDuration)
        {
            elapsed += Time.deltaTime;
            _fadeGroup.alpha = Mathf.Clamp01(elapsed / _fadeDuration);
            yield return null;
        }
        _fadeGroup.alpha = 1f;
    }
}