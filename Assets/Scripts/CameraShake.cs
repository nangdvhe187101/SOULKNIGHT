using UnityEngine;
using System.Collections;
using Unity.Cinemachine;

public class CameraShake : MonoBehaviour
{
    public CinemachineCamera cinemachineCamera;
    private CinemachineBasicMultiChannelPerlin noise;

    void Start()
    {
        if (cinemachineCamera != null)
            noise = cinemachineCamera
                .GetComponent<CinemachineBasicMultiChannelPerlin>();
    }

    public void Shake(float duration, float amplitude)
    {
        StartCoroutine(ShakeRoutine(duration, amplitude));
    }

    IEnumerator ShakeRoutine(float duration, float amplitude)
    {
        if (noise == null) yield break;
        noise.AmplitudeGain = amplitude;
        yield return new WaitForSeconds(duration);
        noise.AmplitudeGain = 0f;
    }
}