using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenySystem: MonoBehaviour 
{
    public void Jugar()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void Tutorial()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 2);
    }
    public void Salir()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }
    public void gana1_0()
    {
        SceneManager.LoadScene(0);
    }
}