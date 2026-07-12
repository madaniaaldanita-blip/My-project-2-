using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    [Header("Menu Panels")]
    public GameObject homePanel;
    public GameObject levelPanel;
    public GameObject mapPanel;
    public GameObject guidePanel;
    public GameObject collectionPanel;
    public GameObject settingPanel;
    
    [Header("Popup")]
    public GameObject exitPanel; 

    void Start()
    {
        // Pastikan saat mulai, layar Home yang terbuka dan Exit tertutup
        OpenHome();
        exitPanel.SetActive(false); 
    }

    private void HideAllPanels()
    {
        homePanel.SetActive(false);
        levelPanel.SetActive(false);
        mapPanel.SetActive(false);
        guidePanel.SetActive(false);
        collectionPanel.SetActive(false);
        settingPanel.SetActive(false);
    }

    public void OpenHome()
    {
        HideAllPanels();
        homePanel.SetActive(true);
    }

    public void OpenLevel()
    {
        HideAllPanels();
        levelPanel.SetActive(true);
    }

    public void OpenMap()
    {
        HideAllPanels();
        mapPanel.SetActive(true);
    }

    public void OpenCollection()
    {
        HideAllPanels();
        collectionPanel.SetActive(true);
    }

    public void OpenGuide()
    {
        HideAllPanels();
        guidePanel.SetActive(true);
    }
    
    public void OpenSetting()
    {
        HideAllPanels();
        settingPanel.SetActive(true);
    }

    // --- FUNGSI UNTUK EXIT POPUP ---
    
    public void ShowExitPopup()
    {
        exitPanel.SetActive(true);
    }

    public void CancelExit()
    {
        exitPanel.SetActive(false);
    }

    public void ConfirmExit()
    {
        Debug.Log("Game Keluar!");
        Application.Quit();
    }
}