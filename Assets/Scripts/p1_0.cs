using UnityEngine;

public class p1_0: MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;

    float move;
    bool isBlocking;

    public GameObject hitbox;

    // SPRITES
    public Sprite idleSprite1;
    public Sprite attackSprite1;
    public Sprite blockSprite1;

    private SpriteRenderer sr;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        move = 0;
        isBlocking = false;

        // MOVIMIENTO
        if (Input.GetKey(KeyCode.D))
            move = 1;

        if (Input.GetKey(KeyCode.A))
            move = -1;

        // BLOQUEO
        if (Input.GetKey(KeyCode.W))
        {
            isBlocking = true;
            sr.sprite = blockSprite1;
        }
        else
        {
            sr.sprite = idleSprite1;
        }

        // ATAQUE
        if (Input.GetKeyDown(KeyCode.S))
        {
            Attack();
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(move * speed, 0);
    }

    void Attack()
    {
        hitbox.SetActive(true);
        sr.sprite = attackSprite1;

        Invoke("EndAttack", 0.2f);
    }

    void EndAttack()
    {
        hitbox.SetActive(false);
        sr.sprite = idleSprite1;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Hitbox"))
        {
            if (isBlocking)
            {
                Debug.Log("BLOQUEADO");
                return;
            }

            Debug.Log("GOLPEADO");
        }
    }
}