using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PointsManager : MonoBehaviour
{
    [Header("Points Settings")]
    float points = 0f;
    float HighestPoints;
    float pointsMultiplier = 1f;

    string TextDefault = "Score: ";
    string highestTextDefault = "Highest Score: ";
    public TextMeshProUGUI ScoreText;
    public TextMeshProUGUI highScoreText;

    [Header("Timer Settings")]
    public float timer;
    public float currentTimer;
    public TextMeshProUGUI TimerText;
    bool stopCountdown;
    public MenuSetUp resultsScreen;

    List<ITarget> _targets = new();

    private void Update()
    {
        Countdown();
    }
    private void Start()
    {
        ResetTimer();
        HighestPoints = PlayerPrefs.GetFloat("Highscore");
        DisplayCurrentPoints();
        

    }

    public void GivePoints(float PointsToGive)
    {
        points += (PointsToGive * pointsMultiplier);
        DisplayCurrentPoints();
    }

    public void UpgradeMultiplier(float multiplierIncrease)
    {
        pointsMultiplier += multiplierIncrease;
    }

    void DisplayCurrentPoints()
    {
        ScoreText.text = TextDefault + points;
        highScoreText.text = highestTextDefault + HighestPoints;
        if (points > HighestPoints)
        {
            HighestPoints = points;
            PlayerPrefs.SetFloat("Highscore", HighestPoints);
        }
    }

    public void ResetTimer()
    {
        currentTimer = timer;
        stopCountdown = false;
    }
    void Countdown()
    {
        if (currentTimer > 0 )
        {
            currentTimer -= 1 * Time.deltaTime;
            TimerText.text = currentTimer.ToString("#.00");
        }
        else if (stopCountdown == false && currentTimer <= 0)
        {
            stopCountdown = true;
            //Hide UI, show results, offer restart
            resultsScreen.EnableResultsScreen(true);
            print("ImSHowingTheREsultsScreen");
        }
    }
}
