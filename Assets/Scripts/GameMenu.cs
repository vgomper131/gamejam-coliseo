using System.Collections;
using System.Collections.Generic;
using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameMenu : MonoBehaviour
{
    [SerializeField] GameObject pauseMenu, settingsMenu;
    [SerializeField] GameObject ambientSoundCheck, musicCheck;
    [SerializeField] AudioSource ambientAudioSource;
    [SerializeField] AudioSource musicAudioSource;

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
    /// Activar / desactivar la musica.
    /// </summary>
    public void ToggleMusic()
    {
        if (musicCheck.activeInHierarchy)
        {
            musicCheck.SetActive(false);
            MusicOff();
        }
        else
        {
            musicCheck.SetActive(true);
            MusicOn();
        }
    }

    /// <summary>
    /// Activar / desactivar efectos de sonido.
    /// </summary>
    public void ToggleAmbientSound()
    {
        if (ambientSoundCheck.activeInHierarchy)
        {
            ambientSoundCheck.SetActive(false);
            AmbientSoundOff();
        }
        else
        {
            ambientSoundCheck.SetActive(true);
            AmbientSoundOn();
        }
    }
    
    /// <summary>
    /// Poner la musica.
    /// </summary>
    public void MusicOn()
    {
        musicAudioSource.mute = false;
    }
    /// <summary>
    /// Quitar la musica.
    /// </summary>
    public void MusicOff()
    {
        musicAudioSource.mute = true;
    }
    /// <summary>
    /// Activar el sonido ambiente.
    /// </summary>
    public void AmbientSoundOn()
    {
        ambientAudioSource.mute = false;
    }
    /// <summary>
    /// Desctivar el sonido ambiente.
    /// </summary>
    public void AmbientSoundOff()
    {
        ambientAudioSource.mute = true;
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
        pauseMenu.SetActive(false);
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
