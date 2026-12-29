using System;
using System.Collections.Generic;
using UnityEngine;

public class DemendManger : MonoBehaviour
{
    public event Action<DemandData, int> OnDemandDisplayRequested;
    public event Action OnDemandCompleted;
    public event Action OnDemandDeferred;

    [SerializeField] private List<DemandData> demands = new List<DemandData>();
    [SerializeField] private MainStorrage mainStorrage;
    [SerializeField] private BarometerManager barometerManager;
    private DemandData currentDemend;
    private int nextDemandIndex;
    private int dueRound;
    private int latestRound;

    private bool tutorialActive;
    private int tutorialEndRound;

    public void StartTutorial()
    {
        tutorialActive = true;
    }

    public void EndTutorial()
    {
        if (tutorialActive == false)
        {
            return;
        }

        tutorialActive = false;
        tutorialEndRound = latestRound;
    }

    // Tutorialforderungen werden direkt im TutorialProcess aufgerufen.
    public void TriggerTutorialDemand(DemandData demand)
    {
        if (tutorialActive == false || currentDemend != null)
        {
            return;
        }

        ShowDemand(demand, latestRound);
    }

    public void TriggerDemand(DemandData demand, int currentRound)
    {
        if (tutorialActive || currentDemend != null)
        {
            return;
        }

        nextDemandIndex++;
        ShowDemand(demand, currentRound);
    }

    private void ShowDemand(DemandData demand, int currentRound)
    {
        currentDemend = demand;
        dueRound = currentRound + demand.deadline;
        OnDemandDisplayRequested?.Invoke(demand, currentRound);
    }

    public void CheckDemandsForRound(int currentRound)
    {
        latestRound = currentRound;

        // Die Frist einer offenen Forderung läuft auch nach dem Tutorial weiter.
        if (currentDemend != null)
        {
            if (currentRound >= dueRound)
            {
                barometerManager.ChangeValue(currentDemend.changeInValueNegative);
                CompleteDemand();
            }

            return;
        }

        CheckNextDemand();
    }

    private void CheckNextDemand()
    {
        if (tutorialActive || nextDemandIndex >= demands.Count)
        {
            return;
        }

        // Nur für den Startzeitpunkt der normalen Forderungen ab Tutorialende zählen.
        int roundsAfterTutorial = latestRound - tutorialEndRound;
        DemandData nextDemand = demands[nextDemandIndex];

        if (roundsAfterTutorial >= nextDemand.triggerRound)
        {
            TriggerDemand(nextDemand, latestRound);
        }
    }

    public void GiveAll()
    {

        if (CanGiveAll() == true)
        {
            mainStorrage.RemoveResource(currentDemend.quantity, currentDemend.resource);
            barometerManager.ChangeValue(currentDemend.changeInValuePositive);
            CompleteDemand();
        }
    }

    public void GiveHalf()
    {
        if (CanGiveHalf() == true)
        {
            mainStorrage.RemoveResource(currentDemend.quantity / 2, currentDemend.resource);
            barometerManager.ChangeValue(currentDemend.changeInValueHalf);
            CompleteDemand();
        }
    }

    public void MoreTime()
    {
        if (currentDemend == null)
        {
            return;
        }

        dueRound += currentDemend.deferralPeriod;
        barometerManager.ChangeValue(currentDemend.changeInDeferalInValue);
        OnDemandDeferred?.Invoke();
    }

    public bool HasActiveDemand()
    {
        return currentDemend != null;
    }

    public bool CanGiveAll()
    {
        return currentDemend != null && mainStorrage.HasResources(currentDemend.quantity, currentDemend.resource);
    }

    public bool CanGiveHalf()
    {
        return currentDemend != null && mainStorrage.HasResources(currentDemend.quantity / 2, currentDemend.resource);
    }

    private void CompleteDemand()
    {
        currentDemend = null;
        OnDemandCompleted?.Invoke();

        // War der Platz noch durch Flachs belegt, die erste fällige Forderung sofort anzeigen.
        if (nextDemandIndex == 0)
        {
            CheckNextDemand();
        }
    }

    public int GetRemainingRounds()
    {
        return Mathf.Max(0, dueRound - latestRound);
    }
}
