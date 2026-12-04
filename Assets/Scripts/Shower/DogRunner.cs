using UnityEngine;


public class DogRunner : MonoBehaviour
{
    public float speed = 900f;                         
    public Vector2 turnTime = new Vector2(0.4f, 1.5f);  
    public bool spriteFacesRight = false;
    public Minigame4Manager manager;

    public float turnCooldown = 0.4f;

    RectTransform rect, parentRect;
    float dir = 1f, nextTurn;
    float nextAllowedTurn;

    void Awake()
    {
        rect = (RectTransform)transform;
        parentRect = (RectTransform)transform.parent;
    }

    void Update()
    {
        if (manager.dogShaking) return;
        
        float limit = (parentRect.rect.width - rect.rect.width * Mathf.Abs(rect.localScale.x)) / 2f;

        if (Time.time >= nextTurn && Time.time >= nextAllowedTurn)
        {
            float newDir = Random.value < 0.5f ? -1f : 1f;
            if (newDir != dir)
            {
                dir = newDir;
                nextAllowedTurn = Time.time + turnCooldown;
            }
            nextTurn = Time.time + Random.Range(turnTime.x, turnTime.y);
        }

        var p = rect.anchoredPosition;
        p.x += dir * speed * Time.deltaTime;
        if (p.x <= -limit) { p.x = -limit; dir = 1f; nextAllowedTurn = Time.time + turnCooldown; }
        if (p.x >= limit) { p.x = limit; dir = -1f; nextAllowedTurn = Time.time + turnCooldown; }
        rect.anchoredPosition = p;

        var s = rect.localScale;
        s.x = Mathf.Abs(s.x) * dir * (spriteFacesRight ? 1f : -1f);
        rect.localScale = s;
    }
}