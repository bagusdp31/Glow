using System.Collections;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("UI")]
    public TextMeshProUGUI hitText;
    public GameObject endText;

    [Header("Player")]
    public Player playerController;

    [Header("Ending Setting")]
    public float delayBeforeRun = 0.8f;
    public float delayBeforeEndText = 2f;

    private bool isGameEnded = false;

    public bool IsGameEnded
    {
        get { return isGameEnded; }
    }

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        if (endText != null)
        {
            endText.SetActive(false);
        }
    }

    public void UpdateHitText(int currentHit, int maxHit)
    {
        if (hitText != null)
        {
            hitText.text = "Hit: " + currentHit + " / " + maxHit;
        }
    }

    public void WinEnding()
    {
        if (isGameEnded) return;

        isGameEnded = true;
        StartCoroutine(EndingRoutine());
    }

    IEnumerator EndingRoutine()
    {
        yield return new WaitForSeconds(delayBeforeRun);

        if (playerController != null)
        {
            playerController.StartRunLeft();
        }

        yield return new WaitForSeconds(delayBeforeEndText);

        if (endText != null)
        {
            endText.SetActive(true);
        }
    }
}