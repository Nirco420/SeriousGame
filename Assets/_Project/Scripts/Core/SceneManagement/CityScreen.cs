using System.Collections;
using UnityEngine;
using UnityEngine.Splines;

public class CityScreen : MonoBehaviour
{
    [SerializeField] private InputManager inputManager;
    [SerializeField] private Camera mainCamera;

    [SerializeField] private float speed;
    [SerializeField] private SplineAnimate splineAnimate;
    [SerializeField] private Collider cityCollider;

    [SerializeField] private GameObject leftPanel;
    [SerializeField] private GameObject rightPanel;

    [SerializeField] private Transform startPositionLeft;
    [SerializeField] private Transform startPositionRight;

    [SerializeField] private Transform endPositionLeft;
    [SerializeField] private Transform endPositionRight;

    [SerializeField] private TransportTargetSelection targetSelection;
     

    
    private void OnEnable()
    {
        inputManager.OnTap += IsCityClicked;
    }

    private void IsCityClicked(Vector2 input) //Prüft ob Finger Collider von der Stadt getroffen hat, wenn ja Kamerafahrt und Scenenwechesel einleiten
    {
        if(targetSelection.isSelecting == true || targetSelection.selectionEndFrame == Time.frameCount)
        {
            return;
        }

        Ray ray = mainCamera.ScreenPointToRay(input);

        if (cityCollider.Raycast(ray, out RaycastHit hitInfo, Mathf.Infinity))
        {
            StartCoroutine(StartCamera());
        }
    }

    public IEnumerator StartCamera() // Startet die Camerafahrt, wenn die stadt getippt wurde
    {
        splineAnimate.MaxSpeed = speed;

        while (splineAnimate.NormalizedTime < 1)
        {
            splineAnimate.NormalizedTime = Mathf.MoveTowards(splineAnimate.NormalizedTime, 1f, Time.deltaTime / splineAnimate.Duration);
            yield return null;
        }
        yield return null;

    }

    public IEnumerator SceneTransition()
    {
        // Hier aublauf mit Wolken FadeIn einfügen, für Szenenwechsel
        //Methode für den WolkenFade in wenn StartCamera am Ziel
        //Dann Scene zur CityView wechseln, dort dann ebenfalls wieder Die Wolken einfügen und ausfaden lassen

        if (splineAnimate.NormalizedTime == 1)
        {
            
        }

        yield return null;
    }

    private void OnDisable()
    {
        inputManager.OnTap -= IsCityClicked;
    }
}
