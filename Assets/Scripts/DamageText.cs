using UnityEngine;
using TMPro;

public class DamageText : MonoBehaviour
{
    public float floatSpeed = 2f;
    public float duration = 1f;

    private TextMeshProUGUI textMesh;
    private float elapsed = 0f;

    void Awake()
    {
        textMesh = GetComponent<TextMeshProUGUI>();
    }

    public void SetText(int damage)
    {
        textMesh.text = damage.ToString();
        textMesh.fontSize = 10;
    }

    void Update()
    {
        // Mover hacia arriba
        transform.position += Vector3.up * floatSpeed * Time.deltaTime;

        // Hacer desaparecer
        elapsed += Time.deltaTime;
        if (elapsed >= duration)
        {
            Destroy(gameObject);
        }
        else
        {
            float alpha = Mathf.Lerp(1f, 0f, elapsed / duration);
            textMesh.color = new Color(textMesh.color.r, textMesh.color.g, textMesh.color.b, alpha);
        }
    }
}
