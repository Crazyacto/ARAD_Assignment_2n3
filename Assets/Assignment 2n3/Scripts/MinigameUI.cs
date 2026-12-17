using TMPro;
using UnityEngine;

public class MinigameUI : MonoBehaviour
{
    public GameObject difficultySelectionPanel;
    public GameObject startButton;
    public GameObject statusPanel;
    public GameObject tipPanel;
    public TextMeshProUGUI statusText;

    private CupShuffleManager gameManagerScript;

    private void Awake()
    {
        difficultySelectionPanel.SetActive(false);
        startButton.SetActive(false);
        statusPanel.SetActive(false);
        tipPanel.SetActive(false);
    }

    //initialise method called by ARMinigamePlacer
    public void Init(CupShuffleManager spawnedManager)
    {
        gameManagerScript = spawnedManager;
        spawnedManager.SetUI(this);
        tipPanel.SetActive(false);
        difficultySelectionPanel.SetActive(true);
    }

    //difficulty button
    public void OnEasyClicked()
    {
        gameManagerScript.SelectEasy();
        startButton.SetActive(true);
    }
    public void OnMediumClicked()
    {
        gameManagerScript.SelectMedium();
        startButton.SetActive(true);
    }
    public void OnHardClicked()
    {
        gameManagerScript.SelectHard();
        startButton.SetActive(true);
    }

    //start minigame
    public void OnStartClicked()
    {
        difficultySelectionPanel.SetActive(false);
        gameManagerScript.onStartButtonPressed();
    }

    //return back to the main scanner scene
    public void OnReturnedClicked()
    {
        difficultySelectionPanel.SetActive(false);
        startButton.SetActive(false);
        statusPanel.SetActive(false);

        gameManagerScript.ReturnToScannerScene();
    }

    //change message on end screen and show
    public void ShowEndScreen(string message)
    {
        statusText.text = message;
        statusPanel.SetActive(true);
    }

    public void ShowTip()
    {
        tipPanel.SetActive(true);
    }
}
