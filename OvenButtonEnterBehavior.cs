using UnityEngine;

public class OvenButtonEnterBehavior : MonoBehaviour
{
    public GameObject hundredsButton;
    public GameObject tensButton;
    public GameObject onesButton;
    public AudioClip ovenOpen;

    public GameObject ovenDoor;
    private Animator ovenAnimator;
    HintBehavior hintBehavior;

    void Start()
    {
        hintBehavior = GameObject.FindGameObjectWithTag("Phone").GetComponent<HintBehavior>();
        ovenAnimator = ovenDoor.GetComponent<Animator>();
        if (ovenAnimator == null)
        {
            Debug.LogError("Animator not found on ovenDoor!");
        }
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.transform == transform)
                {
                    TrySolveOven();
                }
            }
        }
    }

    void TrySolveOven()
    {
        if (CorrectRotations())
        {
            ovenAnimator.SetBool("OvenPuzzleSolved", true);
            AudioSource.PlayClipAtPoint(ovenOpen, gameObject.transform.position);
        }
        else
        {
            hintBehavior.SetHint("Maybe there's a recipe lying around here somewhere...");
        }
    }

    bool CorrectRotations()
    {
        return hundredsButton.GetComponent<OvenButtonTurnBehavior>().TargetRotationReached()
            && tensButton.GetComponent<OvenButtonTurnBehavior>().TargetRotationReached()
            && onesButton.GetComponent<OvenButtonTurnBehavior>().TargetRotationReached();
    }
}
