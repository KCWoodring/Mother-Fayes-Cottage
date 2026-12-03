using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;


public class ShowerSprayer : MonoBehaviour
{
    public float radius = 60f;         
    public LayerMask sudMask;          
    public GameObject flyingSudPrefab; 
    public Canvas canvas;

    public float sprayRinse = 0.25f;   
    public float blastRinse = 0.2f;    
    public float blastInterval = 0.12f;
    public Image ShowerHead;

    public Animator showerAnimator;
    static readonly int BlastHash = Animator.StringToHash("Blast");
    static readonly int RegularHash = Animator.StringToHash("Regular");

    public Sprite ShowerHOn;
    public Sprite ShowerHOff;

    private Vector3 startScale;

    [SerializeField] Showering showeringScript;

    float nextBlast;

    void OnEnable() => Cursor.visible = false;  
    void OnDisable() => Cursor.visible = true;

    void Start()
    {
        startScale = transform.localScale;
    }
    void Update()
    {
        var mouse = Mouse.current;

        transform.position = mouse.position.ReadValue();

        if (showeringScript.isRunning == false) return;

        bool spray = mouse.leftButton.isPressed;
        bool blast = mouse.rightButton.isPressed;

        showerAnimator.enabled = blast || spray;
        showerAnimator.SetBool(BlastHash, blast);
        showerAnimator.SetBool(RegularHash, spray && !blast);

        if (!blast)
            ShowerHead.sprite = spray ? ShowerHOn : ShowerHOff;

        if (!spray && !blast)
        {
            transform.localScale = startScale;
            return;
        }

        var hits = Physics2D.OverlapCircleAll(transform.position, radius, sudMask);

        if (blast && Time.time >= nextBlast)
        {
            ShowerHead.sprite = ShowerHOn;
            nextBlast = Time.time + blastInterval;
            foreach (var h in hits)
            {
                var spot = h.GetComponent<SudSpot>();
                if (spot == null) continue;

                Vector3 pos = spot.transform.position;
                spot.Rinse(blastRinse);

                var sud = Instantiate(flyingSudPrefab, canvas.transform);
                sud.transform.position = pos;
                Destroy(sud, 0.5f);
            }
        }
        else if (spray && !blast)
        {
            foreach (var h in hits)
                h.GetComponent<SudSpot>().Rinse(sprayRinse * Time.deltaTime);
            ShowerHead.sprite = ShowerHOn;

        }
        else if (!spray||!blast)
        {
            ShowerHead.sprite = ShowerHOff;
        }
    }

    void OnDrawGizmosSelected() => Gizmos.DrawWireSphere(transform.position, radius);
}