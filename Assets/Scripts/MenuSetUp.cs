using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
public class MenuSetUp : MonoBehaviour
{
    public GameObject GameUI;
    public GameObject pauseMenu;
    public GameObject resultsScreen;

    bool canPause;
    void OnCancel()
    {
        if (canPause)
        {
            EnablePauseMenu(true);
            EnableGameUI(false);
        }
    }

    public void EnablePauseMenu(bool active)
    {
        pauseMenu.SetActive(active);
        Cursor.visible = active;
        if(active == false)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Time.timeScale = 1.0f;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Time.timeScale = 0f;
        }
    }

    public void EnableResultsScreen(bool active)
    {
        resultsScreen.SetActive(active);
        canPause = active;
        Cursor.visible = active;
        if (active == false)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Time.timeScale = 1.0f;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Time.timeScale = 0f;
        }
    }

    public void EnableGameUI(bool active)
    {
        
        GameUI.SetActive(active);
        Cursor.visible = !active;
        if (!active == false)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Time.timeScale = 1.0f;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Time.timeScale = 0f;
        }
    }
}
