using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameMenu : MonoBehaviour
{
    [SerializeField] GameObject pauseMenu, settingsMenu;
    bool music;
    bool sounds;

    void Awake()
    {
    }

    void Update()
    {
        if (Input.GetButtonDown("Cancel"))
        {
            if (!pauseMenu.activeSelf)
            {
                Pause();
            }
            else
            {
                Unpause();
            }
        }
    }

    /// <summary>
    /// Pausar juego y mostrar el menu de pausa.
    /// </summary>
    public void Pause()
    {
        Time.timeScale = 0;
        pauseMenu.SetActive(true);
    }

    /// <summary>
    /// Reanudar juego y quitar menu de pausa.
    /// </summary>
    public void Unpause()
    {
        Time.timeScale = 1;
        pauseMenu.SetActive(false);
    }

    /// <summary>
    /// Ir al menu principal.
    /// </summary>
    public void GoToMainMenu()
    {
        SceneManager.LoadScene(0);
    }

    /// <summary>
    /// Cargar menu de opciones.
    /// </summary>
    public void LoadSettings()
    {
        settingsMenu.SetActive(true);
    }

    /// <summary>
    /// Volver al menu de pausa.
    /// </summary>
    public void ReturnToMenu()
    {
        settingsMenu.SetActive(false);
        pauseMenu.SetActive(true);
    }
}
