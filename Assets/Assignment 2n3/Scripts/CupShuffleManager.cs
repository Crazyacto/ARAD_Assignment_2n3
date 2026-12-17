using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;


[Serializable]
public struct DifficultySettings //custom struct to store difficulty info
{
    public string name;
    public int totalRounds;
    public int shuffleCount;
    public float swapDuration; //lower duration = faster swaps
}

public class CupShuffleManager : MonoBehaviour
{
    public Transform[] cups;
    public Transform emoji;

    private DifficultySettings easy = new DifficultySettings { name = "Easy", totalRounds = 2, shuffleCount = 5, swapDuration = 0.5f };
    private DifficultySettings medium = new DifficultySettings { name = "Medium", totalRounds = 3, shuffleCount = 8, swapDuration = 0.35f };
    private DifficultySettings hard = new DifficultySettings { name = "Hard", totalRounds = 4, shuffleCount = 12, swapDuration = 0.2f };

    private MinigameUI minigameUI;
    private DifficultySettings currentDifficulty;
    private int currentRound = 1;
    private int correctCupIndex = 1; //using cup array index 0 to 2
    private bool canGuess = false;
    private Camera arCamera;

    private float cupRevealHeight = 0.25f;
    private float cupOriginalHeight = 0.1f;

    private void Start()
    {
        arCamera = Camera.main;
    }

    //called by MinigameUI 
    public void SetUI(MinigameUI ui)
    {
        minigameUI = ui;
    }

    public void SelectEasy() => SetDifficulty(easy);
    public void SelectMedium() => SetDifficulty(medium);
    public void SelectHard() => SetDifficulty(hard);

    private void SetDifficulty(DifficultySettings setting)
    {
        currentDifficulty = setting;
        currentRound = 1;
    }

    public void onStartButtonPressed()
    {
        StartCoroutine(PlayRoundRoutine());
    }

    private void Update()
    {
        if (!canGuess) return;

        if (WasScreenTapped(out Vector2 screenPos))
        {
            //ray cast using screen tap to get cup
            Ray ray = arCamera.ScreenPointToRay(screenPos);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                for (int i = 0; i < cups.Length; i++)
                {
                    if (hit.transform == cups[i])
                    {
                        StartCoroutine(HandlePlayerGuess(i));
                        break;
                    }
                }
            }
        }
    }

    //core gameplay loop using coroutine
    private IEnumerator PlayRoundRoutine()
    {
        canGuess = false;

        //put emoji under the winning cup and show the player before putting back
        Transform targetCup = cups[correctCupIndex];
        emoji.localPosition = new Vector3(targetCup.localPosition.x, emoji.localPosition.z);
        emoji.gameObject.SetActive(true);

        yield return StartCoroutine(MoveCupVertical(targetCup, cupRevealHeight, 0.35f));
        yield return new WaitForSeconds(1.0f);
        yield return StartCoroutine(MoveCupVertical(targetCup, cupOriginalHeight, 0.35f));

        emoji.gameObject.SetActive(false);

        //Shuffle the cups
        for (int i = 0; i < currentDifficulty.shuffleCount; i++)
        {
            int indexA = UnityEngine.Random.Range(0, cups.Length);
            int indexB = UnityEngine.Random.Range(0, cups.Length);

            while (indexB == indexA) indexB = UnityEngine.Random.Range(0, cups.Length);

            yield return StartCoroutine(SwapCups(indexA, indexB, currentDifficulty.swapDuration));
        }

        //let player guess
        canGuess = true;
    }

    private IEnumerator MoveCupVertical(Transform cup, float targetY, float duration)
    {
        //lerp cup along y axis
        Vector3 startPos = cup.localPosition;
        Vector3 endPos = new Vector3(startPos.x, targetY, startPos.z);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            cup.localPosition = Vector3.Lerp(startPos, endPos, elapsed / duration);
            yield return null;
        }

        cup.localEulerAngles = endPos;
    }

    private IEnumerator SwapCups(int indexA, int indexB, float duration)
    {
        Transform cupA = cups[indexA];
        Transform cupB = cups[indexB];

        Vector3 startA = cupA.localPosition;
        Vector3 startB = cupB.localPosition;

        //lerp both cups along sin curve for to move them along arc
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            float arcOffset = Mathf.Sin(t * Mathf.PI) * 0.15f;
            cupA.localPosition = Vector3.Lerp(startA, startB, t) + Vector3.forward * arcOffset;
            cupB.localPosition = Vector3.Lerp(startB, startA, t) - Vector3.forward * arcOffset;
            yield return null;
        }

        cupA.localPosition = startB;
        cupB.localPosition = startA;
    }

    private IEnumerator HandlePlayerGuess(int guessedIndex)
    {
        canGuess = false;

        Transform correctCup = cups[correctCupIndex];
        emoji.localPosition = new Vector3(correctCup.localPosition.x, emoji.localPosition.y, correctCup.localPosition.z);
        emoji.gameObject.SetActive(true);

        //lift the cup the player selected
        yield return StartCoroutine(MoveCupVertical(cups[guessedIndex], cupRevealHeight, 0.35f));

        //wrong cup = game over
        if (guessedIndex != correctCupIndex)
        {
            yield return StartCoroutine(MoveCupVertical(correctCup, cupRevealHeight, 0.35f));
            yield return new WaitForSeconds(1.5f);

            minigameUI.ShowEndScreen("Game Over! Wrong Cup.");
            yield break;
        }

        yield return new WaitForSeconds(1f);
        yield return StartCoroutine(MoveCupVertical(cups[guessedIndex], cupOriginalHeight, 0.35f));

        //check rounds player played
        if (currentRound >= currentDifficulty.totalRounds)
        {
            minigameUI.ShowEndScreen($"You win! {currentDifficulty.name} mode cleared!");
        }
        else
        {
            currentRound++;
            StartCoroutine(PlayRoundRoutine());
        }
    }

    //check if screen tapped + return position
    private bool WasScreenTapped(out Vector2 screenPos)
    {
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            screenPos = Touchscreen.current.primaryTouch.position.ReadValue();
            return true;
        }

        screenPos = default;
        return false;
    }

    public void ReturnToScannerScene()
    {
        var arSession = FindAnyObjectByType<ARSession>();
        if (arSession != null) arSession.Reset(); //resets planes tracked 

        SceneManager.LoadScene("ScanScene");
    }
}
