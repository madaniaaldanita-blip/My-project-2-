using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    [Header("Panels Utama")]
    public GameObject guidePanel;
    public GameObject popupExitPanel;

    [Header("Sub Panels Panduan")]
    public GameObject dasarPanel;
    public GameObject kontrolPanel;
    public GameObject itemPanel;
    public GameObject tipsPanel;

    // Fungsi Utama Buka/Tutup Panduan
    public void OpenGuide() { guidePanel.SetActive(true); ShowDasar(); }
    public void CloseGuide() { guidePanel.SetActive(false); }
    
    public void CloseGuidePanel()
    {
        // Ini akan mematikan seluruh GuidePanel
        guidePanel.SetActive(false); 
    }

    // Fungsi Utama Pop-up Exit
    public void ShowExitPopup() { popupExitPanel.SetActive(true); } 
    public void CancelExit() { popupExitPanel.SetActive(false); }

    // Fungsi Navigasi Panduan
    public void ShowDasar() { HideAll(); dasarPanel.SetActive(true); }
    public void ShowKontrol() { HideAll(); kontrolPanel.SetActive(true); }
    public void ShowItem() { HideAll(); itemPanel.SetActive(true); }
    public void ShowTips() 
    { 
        Debug.Log("ShowTips() dipanggil!"); 
        HideAll(); 
        tipsPanel.SetActive(true); 
    }

    private void HideAll()
    {
        dasarPanel.SetActive(false);
        kontrolPanel.SetActive(false);
        itemPanel.SetActive(false);
        tipsPanel.SetActive(false);
    }
}