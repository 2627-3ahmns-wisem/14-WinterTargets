using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public GameObject powerUpMenu;
    public GameObject targetMenu;
    public GameObject defaultMenu;
    public GameObject backButton;

    public void ShowPowerUpMenu()
    {
        powerUpMenu.SetActive(true);
        targetMenu.SetActive(false);
        defaultMenu.SetActive(false);
        backButton.SetActive(true);
    }

    public void ShowTargetMenu()
    {
        powerUpMenu.SetActive(false);
        targetMenu.SetActive(true);
        defaultMenu.SetActive(false);
        backButton.SetActive(true);
    }

    public void ShowDefaultMenu()
    {
        powerUpMenu.SetActive(false);
        targetMenu.SetActive(false);
        defaultMenu.SetActive(true);
        backButton.SetActive(false);
    }

}
