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
        // Saat game pertama kali dijalankan:
        // 1. Tampilkan layar utama
        // 2. Pastikan Exit Panel dalam kondisi mati/tersembunyi
        OpenHome();
        if (exitPanel != null)
        {
            exitPanel.SetActive(false); 
        }
    }

    // Fungsi untuk mematikan semua panel agar tidak tumpang tindih
    private void HideAllPanels()
    {
        if (homePanel) homePanel.SetActive(false);
        if (levelPanel) levelPanel.SetActive(false);
        if (mapPanel) mapPanel.SetActive(false);
        if (guidePanel) guidePanel.SetActive(false);
        if (collectionPanel) collectionPanel.SetActive(false);
        if (settingPanel) settingPanel.SetActive(false);
    }

    // Fungsi Navigasi
    public void OpenHome()
    {
        HideAllPanels();
        if (homePanel) homePanel.SetActive(true);
    }

    public void OpenLevel()
    {
        HideAllPanels();
        if (levelPanel) levelPanel.SetActive(true);
    }

    public void OpenMap()
    {
        HideAllPanels();
        if (mapPanel) mapPanel.SetActive(true);
    }

    public void OpenCollection()
    {
        HideAllPanels();
        if (collectionPanel) collectionPanel.SetActive(true);
    }

    public void OpenGuide()
    {
        HideAllPanels();
        if (guidePanel) guidePanel.SetActive(true);
    }
    
    public void OpenSetting()
    {
        HideAllPanels();
        if (settingPanel) settingPanel.SetActive(true);
    }

    // Fungsi untuk Exit Popup
    public void ShowExitPopup()
    {
        if (exitPanel) exitPanel.SetActive(true);
    }

    public void CancelExit()
    {
        if (exitPanel) exitPanel.SetActive(false);
    }

    public void ConfirmExit()
    {
        Debug.Log("Game Keluar!");
        Application.Quit();
    }
}