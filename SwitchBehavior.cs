using UnityEngine;

public class SwitchBehavior : MonoBehaviour
{
    public AudioSource audioSourceSwitch;
    public AudioSource audioSourceDoor;
    private Animator animator;
    private HintBehavior hintBehavior;
    private GameObject breakerSwitch;

    public bool breakerSolved = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hintBehavior = GameObject.FindGameObjectWithTag("Phone").GetComponent<HintBehavior>();
        hintBehavior.SetHint("Where can we turn the power on from...?");
    }


    // Update is called once per frame
    void Update()
    {
        Click();
    }

    void Click()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            FlipSwitch(ray);
        }
    }
    void FlipSwitch(Ray ray)
    {
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit))
        {
            if (hit.collider.CompareTag("BreakerDoor") && BreakerBehavior.numSwitchesOn < 6)
            {
                animator = hit.transform.gameObject.GetComponent<Animator>();
                animator.SetBool("Open", true);
                audioSourceDoor.Play();
            }
            else if (hit.collider.CompareTag("BreakerSwitch"))
            {
                audioSourceSwitch.Play();
                breakerSwitch = hit.transform.gameObject;
                BreakerBehavior breakerBehavior = breakerSwitch.GetComponent<BreakerBehavior>();
                breakerBehavior.Flip();
                CheckSwitches();
            }
        }
    }

    void CheckSwitches()
    {
        if (BreakerBehavior.numSwitchesOn >= 6)
        {
            GameObject breakerDoor = GameObject.FindGameObjectWithTag("BreakerDoor");
            animator = breakerDoor.GetComponent<Animator>();
            animator.SetBool("Open", false);
            audioSourceDoor.Play();
            breakerSolved = true;
        }
    }
}
