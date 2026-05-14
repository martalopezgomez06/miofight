using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class aversieslabuena : MonoBehaviour
{
    bool modoCombate = false;
    public float speed = 5f;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    public int maxHealth = 100;
    public int currentHealth;
    public Sprite p1, idleSprite1, attackSprite1, blockSprite1, dieSprite1;
    public GameObject hitbox;
    private bool isAttacking = false, isBlocking = false;
    public Image healthBar;
    public bool puedeControlar = true;
    public bool haAtacado = false, haBloqueado = false, haApretadoTriceps = false;

    [Header("Control Mixto (Teclado + EMG Puertos 1-2)")]
    public float bicepIn, tricepIn;

    [Header("Calibración MVC")]
    public float mvcBiceps = 1f;
    public float mvcTriceps = 1f;

    public float porcentajeActivacion = 0.3f;
    private float ultimoCambio;

    void Start()
    {
        mvcBiceps = PlayerPrefs.GetFloat("P1_MVC_B", 1f);
        mvcTriceps = PlayerPrefs.GetFloat("P1_MVC_T", 1f);

        rb = GetComponent<Rigidbody2D>(); sr = GetComponent<SpriteRenderer>();
        currentHealth = maxHealth; UpdateHealthBar();
        if (hitbox != null) hitbox.SetActive(false);
    }

    public void ActualizarSeñales(float b, float t) { bicepIn = b; tricepIn = t; }

    void Update()
    {
        if (!puedeControlar) return;
        float move = 0;

        // Lógica de detección (Híbrida)
        float uB = mvcBiceps * porcentajeActivacion;
        float uT = mvcTriceps * porcentajeActivacion;

        bool bicepActivo = (bicepIn > uB) || Input.GetKey(KeyCode.D);
        bool tricepActivo = (tricepIn > uT) || Input.GetKey(KeyCode.A);
        bool cambioModoInput = (bicepIn > uB && tricepIn > uT && Time.time > ultimoCambio + 0.5f) || Input.GetKeyDown(KeyCode.S);

        if (cambioModoInput)
        {
            modoCombate = !modoCombate; ultimoCambio = Time.time;
        }

        if (!modoCombate)
        {
            // MODO MOVIMIENTO

            if (bicepActivo)
            {
                move = 1;
                sr.sprite = idleSprite1;
            }

            if (tricepActivo)
            {
                move = -1;
                sr.sprite = p1;
                haApretadoTriceps = true;
            }

            isBlocking = false;

        }
        else
        {
            // MODO ACCIÓN
            move = 0;
            if ((bicepIn > uB && tricepIn < uT) || Input.GetKeyDown(KeyCode.D)) Attack();
            isBlocking = tricepActivo;
            if (isBlocking) { sr.sprite = blockSprite1; haBloqueado = true; }
        }
        rb.linearVelocity = new Vector2(move * speed, rb.linearVelocity.y);
    }

    void Attack()
    {
        if (isAttacking) return; haAtacado = true;
        isAttacking = true; sr.sprite = attackSprite1;
        if (hitbox != null) hitbox.SetActive(true);
        Invoke("DesactivarHitbox", 0.2f);
    }
    void DesactivarHitbox()
    {

        if (hitbox != null) hitbox.SetActive(false);

        isAttacking = false;

        sr.sprite = idleSprite1;
    }

    public void TakeDamage(int damage)
    {
        if (isBlocking) { damage /= 2; sr.color = Color.blue; }
        else { sr.color = Color.red; }
        Invoke(nameof(ResetColor), 0.1f); currentHealth = Mathf.Clamp(currentHealth - damage, 0, maxHealth);
        UpdateHealthBar(); if (currentHealth <= 0) Die();
    }

    void UpdateHealthBar()
    {
        healthBar.fillAmount = (float)currentHealth / maxHealth;

    }
    void Die()
    {
        puedeControlar = false;
        rb.linearVelocity = Vector2.zero;
        sr.sprite = dieSprite1;
        StartCoroutine(EsperarYMorirP2());
    }

    IEnumerator EsperarYMorirP2()
    {
        Debug.Log("Jugador 2 derrotado. Esperando 2 segundos...");

        yield return new WaitForSeconds(2f);

        SceneManager.LoadScene(4); // Cambia a la escena 3
    }

    void ResetColor()
    {
        sr.color = Color.white;
    }
}