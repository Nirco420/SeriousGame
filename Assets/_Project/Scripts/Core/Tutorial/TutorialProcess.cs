using System.Collections.Generic;
using UnityEngine;

public class TutorialProcess : MonoBehaviour
{
    [SerializeField] List<string> dialogueTexts = new List<string>();

    [SerializeField] private TutorialBuildingRestriction restriction;
    [SerializeField] private TutorialBuildingArea weizenArea;

    private void Start()
    {
        restriction.RestrictBuilding(weizenArea);
    }
}
