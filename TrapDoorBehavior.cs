using UnityEngine;
using TMPro;

public class TrapDoorBehavior : MonoBehaviour
{
    public TMP_InputField screenPassword;
    public LevelManager levelManager;
    public Animator animator;
    public AudioSource audioSource;
    public bool passWordCorrect;
    bool doorOpen;
    HintBehavior hintBehavior;

    void Start()
    {
        gameObject.GetComponent<BoxCollider>().enabled = false;
        doorOpen = false;
        passWordCorrect = false;
        hintBehavior = GameObject.FindGameObjectWithTag("Phone").GetComponent<HintBehavior>();

    }
    // Update is called once per frame
    void Update()
    {
        if (screenPassword.text.Equals("iLUVbackstreetboyz5"))
        {
            passWordCorrect = true;
            Debug.Log("password is correct " + passWordCorrect);
        }

        if (TrapDoorAppear())
        {
            OpenTrapDoor();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Entering trapdoor    " + other.tag + "   " + Time.time);

        if (other.CompareTag("Player") && doorOpen)
        {
            //Debug.Log("Entering trapdoor    " + other.tag + "   " + Time.time);
            levelManager.LoadNextLevel();
        }
    }

    bool TrapDoorAppear()
    {
        if (passWordCorrect)
        {
            gameObject.SetActive(true);
            hintBehavior.SetHint("Did something just appear on the floor...?");
        }
        return passWordCorrect;
    }

    void OpenTrapDoor()
    {
        if (passWordCorrect && Input.GetMouseButtonDown(0) && !doorOpen)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider.CompareTag("TrapDoor"))
                {
                    audioSource.Play();
                    animator.SetBool("openDoor", true);
                    doorOpen = true;
                    gameObject.GetComponent<BoxCollider>().enabled = true;

                }
            }
        }
    }
}
