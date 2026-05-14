using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class p2_0 : MonoBehaviour
{
    bool modoCombate = false;
    public float speed = 5f;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    public int maxHealth = 100;
    public int currentHealth;
    public Sprite p2, idleSprite2, attackSprite2, blockSprite2, dieSprite2;
    public GameObject hitbox;
    private bool isAttacking = false, isBlocking = false;
    public Image healthBar;
    public bool puedeControlar = true;
    public bool haAtacado = false, haBloqueado = false, haApretadoTriceps = false;

    [Header("Control Mixto (Teclado + EMG Puertos 3-4)")]
    public float bicepIn, tricepIn;

    [Header("Calibración MVC")]
    public float mvcBiceps = 1f;
    public float mvcTriceps = 1f;

    public float porcentajeActivacion = 0.3f;
    private float ultimoCambio;

    void Start()
    {
        mvcBiceps = PlayerPrefs.GetFloat("P2_MVC_B", 1f);
        mvcTriceps = PlayerPrefs.GetFloat("P2_MVC_T", 1f);

        rb = GetComponent<Rigidbody2D>(); sr = GetComponent<SpriteRenderer>();
        currentHealth = maxHealth; UpdateHealthBar();
        if (hitbox != null) hitbox.SetActive(false);
    }

    public void ActualizarSeñales(float b, float t) { bicepIn = b; tricepIn = t; }

    void Update()
    {
        if (!puedeControlar) return;
        float move = 0;
        float uB = mvcBiceps * porcentajeActivacion;
        float uT = mvcTriceps * porcentajeActivacion;

        // Lógica de detección (Híbrida)
        bool bicepActivo = (bicepIn > uB) || Input.GetKey(KeyCode.LeftArrow); // En P2, Left suele ser acción/ataque
        bool tricepActivo = (tricepIn > uT) || Input.GetKey(KeyCode.RightArrow); // Right suele ser bloqueo/atrás
        bool cambioModoInput = (bicepIn > uB && tricepIn > uT && Time.time > ultimoCambio + 0.5f) || Input.GetKeyDown(KeyCode.UpArrow);

        if (cambioModoInput)
        {
            modoCombate = !modoCombate; ultimoCambio = Time.time;
        }

        if (!modoCombate)
        {
           

            // MODO MOVIMIENTO
            if (Input.GetKey(KeyCode.RightArrow) || (tricepIn > uT && bicepIn < uB))
            {
                move = 1; sr.sprite = p2; sr.flipX = true; haApretadoTriceps = true;
            }
            if (Input.GetKey(KeyCode.LeftArrow) || (bicepIn > uB && tricepIn < uT))
            {
                move = -1; sr.sprite = idleSprite2; sr.flipX = false;
            }
            isBlocking = false;
        }
        else
        {
            // MODO ACCIÓN
            move = 0;
            if ((bicepIn > uB && tricepIn < uT) || Input.GetKeyDown(KeyCode.LeftArrow)) Attack();
            isBlocking = (tricepIn > uT) || Input.GetKey(KeyCode.RightArrow);
            if (isBlocking) { sr.sprite = blockSprite2; haBloqueado = true; }
        }
        rb.linearVelocity = new Vector2(move * speed, rb.linearVelocity.y);
    }

    void Attack()
    {
        if (isAttacking) return; isAttacking = true; haAtacado = true; sr.sprite = attackSprite2; sr.flipX = true;
        if (hitbox != null) hitbox.SetActive(true); Invoke("DesactivarHitbox", 0.2f);
    }

    void DesactivarHitbox()
    {
        if (hitbox != null)
            hitbox.SetActive(false);
        isAttacking = false;
        sr.sprite = idleSprite2;
    }

    public void TakeDamage(int damage)
    {
        if (isBlocking)
        {
            damage /= 2;
            sr.color = Color.blue;
        }
        else
        {
            sr.color = Color.red;
        }
        Invoke(nameof(ResetColor), 0.1f);
        currentHealth -= damage;
        UpdateHealthBar();
        if (currentHealth <= 0) Die();
    }

    void UpdateHealthBar() { if (healthBar != null) healthBar.fillAmount = (float)currentHealth / maxHealth; }

    void Die()
    {
        puedeControlar = false;
        rb.linearVelocity = Vector2.zero;
        sr.sprite = dieSprite2;
        StartCoroutine(EsperarYMorirP2());
    }

    IEnumerator EsperarYMorirP2()
    {
        Debug.Log("Jugador 2 derrotado. Esperando 2 segundos...");

        yield return new WaitForSeconds(2f);

        SceneManager.LoadScene(3); // Cambia a la escena 4
    }
    void ResetColor() { sr.color = Color.white; }
}