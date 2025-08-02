// TEB1043 - OBJECT ORIENTED & PROGRAMMING
// Amirah Nailofar Muhamad Hafidz, 24007510, Computer Science
// Siti Ainna Zahid, 22011144, Information Technology

using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneTransitionManager : MonoBehaviour
{
    [Header("Transition Settings")]
    public float transitionDelay = 2f;
    public bool showTransitionMessage = true;
    
    private static SceneTransitionManager instance;
    public static SceneTransitionManager Instance
    {
        get
        {
            if (instance == null)
                instance = FindFirstObjectByType<SceneTransitionManager>();
            return instance;
        }
    }
    
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }
    
    public void LoadNextLevel()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;
        
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            if (showTransitionMessage)
                Debug.Log("Loading next level...");
                
            StartCoroutine(LoadSceneWithDelay(nextSceneIndex));
        }
        else
        {
            Debug.Log("🎉 All levels completed! Game finished!");
        }
    }
    
    public void LoadLevel(int levelIndex)
    {
        if (levelIndex >= 0 && levelIndex < SceneManager.sceneCountInBuildSettings)
        {
            StartCoroutine(LoadSceneWithDelay(levelIndex));
        }
        else
        {
            Debug.LogError("Invalid level index: " + levelIndex);
        }
    }
    
    public void RestartCurrentLevel()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        StartCoroutine(LoadSceneWithDelay(currentSceneIndex));
    }
    
    public void LoadLevel1()
    {
        LoadLevel(0);
    }
    
    public void LoadLevel2()
    {
        LoadLevel(1);
    }
    
    IEnumerator LoadSceneWithDelay(int sceneIndex)
    {
        yield return new WaitForSeconds(transitionDelay);
        SceneManager.LoadScene(sceneIndex);
    }
    
    // Input handling for quick restart/level selection
    void Update()
    {
        // R key to restart current level
        if (Input.GetKeyDown(KeyCode.R))
        {
            RestartCurrentLevel();
        }
        
        // Number keys for level selection (for testing)
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            LoadLevel1();
        }
        
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            LoadLevel2();
        }
    }
}