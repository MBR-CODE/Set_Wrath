using TMPro;
using UnityEngine;

public class FloatingText : MonoBehaviour
{
    public TMP_Text text;

    float speed = 1.5f;
    float life = 1f;

    Transform cam;

    void Start()
    {
    }

    void Awake()
    {
        text = GetComponentInChildren<TMP_Text>();
    }

    void Update()
    {
        transform.position += Vector3.up * speed * Time.deltaTime;

        life -= Time.deltaTime;

        Color c = text.color;
        c.a = life;
        text.color = c;

        if (life <= 0)
            Destroy(gameObject);
    }

    void LateUpdate()
    {
    }

    public void SetText(string value, Color color)
    {
        if (text == null)
        {
            text = GetComponentInChildren<TMP_Text>();

            Debug.Log(text);
        }

        text.text = value;
        text.color = color;
    }
}
