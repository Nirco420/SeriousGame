using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using System;


public class RoundManager : MonoBehaviour
{
    [SerializeField] private BuildingUI ui;
    [SerializeField] private List<SegmentStorage> storages = new List<SegmentStorage>();
    [SerializeField] private DemendManger demendManger;
    public int currentRound {  get; private set; }

    [SerializeField] private List<TransportManager> transports = new List<TransportManager>();
    private bool isRoundLocked;

    public event Action<int> OnRoundEnded;


    private void OnEnable() //Event von der Ui abonnieren
    {
        ui.OnNextRoundPressed += StartNextRound;
    }

    public void StartNextRound(bool isRoundFinished)
    {
        if (isRoundFinished == false || isRoundLocked == true)
        {
           return;
        }

        isRoundLocked = true;
        ui.SetRoundButtonActive(false);

        

        foreach (TransportManager transport in transports)
        {
            transport.StartTransport();
        }

        foreach (SegmentStorage storage in storages)
        {
            storage.ProducePerRound();
        }

        currentRound++;
        demendManger.CheckDemandsForRound(currentRound);

        OnRoundEnded?.Invoke(currentRound);

        StartCoroutine(WaitForCarts());
    }

    private IEnumerator WaitForCarts()
    {
        while (transports.Exists(transport => transport.HasActiveTrip()))
        {
            yield return null;
        }

        isRoundLocked = false;
        ui.SetRoundButtonActive(true);
    }

    private void OnDisable() //Event wieder deabonnieren
    {
        ui.OnNextRoundPressed -= StartNextRound;
    }

  
}
