using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialManager : MonoBehaviour
{
    public TextMeshProUGUI textoUI;

    public aversieslabuena player1;
    public p2_0 player2;

    public AudioSource audioSource;

    public AudioClip vozTutorial;
    public AudioClip genial;
    public AudioClip algosea;

    public float umbralActivacion = 0.1f;

    void Start()
    {
        player2.gameObject.SetActive(false);

        player1.puedeControlar = false;
        player2.puedeControlar = false;

        StartCoroutine(TutorialCalibracion());
    }

    IEnumerator TutorialCalibracion()
    {
        yield return new WaitForSeconds(1f);

        // =========================
        // P1 BÍCEPS
        // =========================
        audioSource.PlayOneShot(vozTutorial);

        yield return StartCoroutine(EscribirTexto("Jugador 1: aprieta el bíceps lo más fuerte posible"));

        yield return StartCoroutine(CalibrarBicepsP1());

        audioSource.PlayOneShot(genial);
        yield return StartCoroutine(EscribirTexto("Bíceps calibrado correctamente"));

        yield return new WaitForSeconds(2f);

        // =========================
        // P1 TRÍCEPS
        // =========================
        audioSource.PlayOneShot(vozTutorial);

        yield return StartCoroutine(EscribirTexto("Ahora aprieta el tríceps lo más fuerte posible"));

        yield return StartCoroutine(CalibrarTricepsP1());

        audioSource.PlayOneShot(genial);
        yield return StartCoroutine(EscribirTexto("Tríceps calibrado correctamente"));

        yield return new WaitForSeconds(2f);

        // =========================
        // P2
        // =========================
        audioSource.PlayOneShot(algosea);
        yield return StartCoroutine(EscribirTexto("Turno del jugador 2"));

        player2.gameObject.SetActive(true);

        yield return new WaitForSeconds(2f);

        audioSource.PlayOneShot(vozTutorial);
        yield return StartCoroutine(EscribirTexto("Jugador 2: aprieta el bíceps lo más fuerte posible"));

        yield return StartCoroutine(CalibrarBicepsP2());

        audioSource.PlayOneShot(genial);
        yield return StartCoroutine(EscribirTexto("Bíceps calibrado correctamente"));

        yield return new WaitForSeconds(2f);

        audioSource.PlayOneShot(vozTutorial);
        yield return StartCoroutine(EscribirTexto("Ahora aprieta el tríceps lo más fuerte posible"));

        yield return StartCoroutine(CalibrarTricepsP2());

        audioSource.PlayOneShot(genial);
        yield return StartCoroutine(EscribirTexto("Tríceps calibrado correctamente"));

        yield return new WaitForSeconds(2f);

        // =========================
        // FINAL
        // =========================
        audioSource.PlayOneShot(algosea);
        yield return StartCoroutine(EscribirTexto("Calibración completada"));

        yield return new WaitForSeconds(2f);

        yield return StartCoroutine(EscribirTexto("Preparados..."));
        yield return new WaitForSeconds(1f);

        yield return StartCoroutine(EscribirTexto("3"));
        yield return new WaitForSeconds(1f);

        yield return StartCoroutine(EscribirTexto("2"));
        yield return new WaitForSeconds(1f);

        yield return StartCoroutine(EscribirTexto("1"));
        yield return new WaitForSeconds(1f);

        player1.puedeControlar = true;
        player2.puedeControlar = true;

        PlayerPrefs.Save();

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
    }

    // =========================
    // ESPERA ACTIVACIÓN EMG
    // =========================
    IEnumerator EsperarActivacion(System.Func<float> lectura)
    {
        textoUI.text = "Esperando activación...";

        while (lectura() < umbralActivacion)
        {
            yield return null;
        }

        textoUI.text = "Señal detectada";
    }

    // =========================
    // P1 BÍCEPS
    // =========================
    IEnumerator CalibrarBicepsP1()
    {
        yield return StartCoroutine(EsperarActivacion(() => player1.bicepIn));

        float maximo = 0f;
        float tiempo = 3f;
        float timer = 0f;

        while (timer < tiempo)
        {
            if (player1.bicepIn > maximo)
                maximo = player1.bicepIn;

            textoUI.text =
                "APRieta FUERTE\n\n" +
                "MVC Bíceps:\n" +
                maximo.ToString("F0");

            PlayerPrefs.SetFloat("P1_MVC_B", maximo);

            timer += Time.deltaTime;
            yield return null;
        }

        player1.mvcBiceps = maximo;
    }

    // =========================
    // P1 TRÍCEPS
    // =========================
    IEnumerator CalibrarTricepsP1()
    {
        yield return StartCoroutine(EsperarActivacion(() => player1.tricepIn));

        float maximo = 0f;
        float tiempo = 3f;
        float timer = 0f;

        while (timer < tiempo)
        {
            if (player1.tricepIn > maximo)
                maximo = player1.tricepIn;

            textoUI.text =
                "APRieta FUERTE\n\n" +
                "MVC Tríceps:\n" +
                maximo.ToString("F0");

            PlayerPrefs.SetFloat("P1_MVC_T", maximo);

            timer += Time.deltaTime;
            yield return null;
        }

        player1.mvcTriceps = maximo;
    }

    // =========================
    // P2 BÍCEPS
    // =========================
    IEnumerator CalibrarBicepsP2()
    {
        yield return StartCoroutine(EsperarActivacion(() => player2.bicepIn));

        float maximo = 0f;
        float tiempo = 3f;
        float timer = 0f;

        while (timer < tiempo)
        {
            if (player2.bicepIn > maximo)
                maximo = player2.bicepIn;

            textoUI.text =
                "APRieta FUERTE\n\n" +
                "MVC Bíceps:\n" +
                maximo.ToString("F0");

            PlayerPrefs.SetFloat("P2_MVC_B", maximo);

            timer += Time.deltaTime;
            yield return null;
        }

        player2.mvcBiceps = maximo;
    }

    // =========================
    // P2 TRÍCEPS
    // =========================
    IEnumerator CalibrarTricepsP2()
    {
        yield return StartCoroutine(EsperarActivacion(() => player2.tricepIn));

        float maximo = 0f;
        float tiempo = 3f;
        float timer = 0f;

        while (timer < tiempo)
        {
            if (player2.tricepIn > maximo)
                maximo = player2.tricepIn;

            textoUI.text =
                "APRieta FUERTE\n\n" +
                "MVC Tríceps:\n" +
                maximo.ToString("F0");

            PlayerPrefs.SetFloat("P2_MVC_T", maximo);

            timer += Time.deltaTime;
            yield return null;
        }

        player2.mvcTriceps = maximo;
    }

    // =========================
    // TEXTO
    // =========================
    IEnumerator EscribirTexto(string mensaje)
    {
        textoUI.text = "";

        foreach (char c in mensaje)
        {
            textoUI.text += c;
            yield return new WaitForSeconds(0.03f);
        }
    }
}