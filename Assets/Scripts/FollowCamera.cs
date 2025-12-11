using System.Collections;
using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public GameObject player;
    private Vector3 offset;
    private Controles controles;

    // zoom
    private float zoom = 1f;
    private float zoomMin = 0.5f;
    private float zoomMax = 2f;
    private float suavizado = 10f;

    // camera shake offset
    private Vector3 shakeOffset = Vector3.zero;

    void Start()
    {
        offset = transform.position - player.transform.position;
    }

    private void Awake()
    {
        controles = new Controles();
    }

    private void OnEnable()
    {
        controles.Enable();
    }

    private void OnDisable()
    {
        controles.Disable();
    }

    void LateUpdate()
    {
        // Zoom
        float scrollValue = controles.Camera.Zoom.ReadValue<float>();
        zoom -= scrollValue / suavizado;
        zoom = Mathf.Clamp(zoom, zoomMin, zoomMax);

        Vector3 zoomFinal = offset * zoom;

        // Follow + shake
        transform.position = player.transform.position + zoomFinal + shakeOffset;
    }

    // --- CAMERA SHAKE ---
    public IEnumerator Shake(float duration, float magnitude)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            shakeOffset = new Vector3(x, y, 0);

            elapsed += Time.deltaTime;
            yield return null;
        }

        shakeOffset = Vector3.zero;
    }
}
