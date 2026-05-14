using UnityEngine;
using UnityEngine.SceneManagement;

public class ManejadorEscenas : MonoBehaviour
{
    // Función para el botón "Volver a jugar" y el del Menú inicial
    public void IrAlMenu()
    {
        SceneManager.LoadScene(0);
    }
}