// TEB1043 - OBJECT ORIENTED & PROGRAMMING
// Amirah Nailofar Muhamad Hafidz, 24007510, Computer Science
// Siti Ainna Zahid, 22011144, Information Technology

using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("Score UI")]
    public TextMeshProUGUI appleCountText;
    public TextMeshProUGUI bananaCountText;
    public TextMeshProUGUI objectiveText;
    
    [Header("Victory")]
    public GameObject victoryPanel;
    public ConfettiController confettiController;
    
    private static UIManager instance;
    public static UIManager Instance
    {
        get
        {
            if (instance == null)
                instance = FindFirstObjectByType<UIManager>();
            return instance;
        }
    }
    
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        // Initialize immediately - PlayerMovement will override if needed
        UpdateUI(0, 0, 10, 0);
        if (victoryPanel != null)
            victoryPanel.SetActive(false);
    }
    
    public void UpdateUI(int appleCount, int bananaCount, int applesNeeded, int bananasNeeded)
    {
        if (appleCountText != null)
            appleCountText.text = $"Apples: {appleCount}/{applesNeeded}";
            
        if (bananaCountText != null)
        {
            if (bananasNeeded > 0)
                bananaCountText.text = $"Bananas: {bananaCount}/{bananasNeeded}";
            else
                bananaCountText.text = "";
        }
            
        if (objectiveText != null)
        {
            if (bananasNeeded > 0)
                objectiveText.text = $"Collect {applesNeeded} Apples & {bananasNeeded} Bananas, then reach the finish!";
            else
                objectiveText.text = $"Collect {applesNeeded} Apples, then reach the finish!";
        }
    }
    
    public void ShowVictory()
    {
        if (victoryPanel != null)
            victoryPanel.SetActive(true);
            
        if (confettiController != null)
            confettiController.PlayConfetti();
    }
}