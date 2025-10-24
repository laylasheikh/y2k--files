using System.Collections.Generic;
using UnityEngine;

public class PressButtons : MonoBehaviour
{
    public GameObject screen;
    public AudioSource audioSource;
    public Material emptyMat;
    public List<string> inputList;
    private List<string> correctInputList;
    public AudioClip clickSFX;

    private bool complete = false;
    private HintBehavior hintBehavior;

    public GameObject correctLight;
    public Material defaultMat;
    public Material glowMat;

    void Start()
    {
        inputList = new List<string>();
        correctInputList = new List<string>
        { "White", "Yellow", "Cyan", "Green", "Pink", "Red", "Blue"};
        complete = false;

        Renderer renderer = correctLight.GetComponent<Renderer>();
        renderer.material = defaultMat;

        hintBehavior = GameObject.FindGameObjectWithTag("Phone").GetComponent<HintBehavior>();
        hintBehavior.SetHint("The static on the TV screen seems to match the buttons...");
    }

    // Update is called once per frame
    void Update()
    {
        if (!complete)
        {
            Click();
        }
    }

    void RecordButton(Ray ray)
    {
        RaycastHit hit;
        Renderer renderer = correctLight.GetComponent<Renderer>();
        if (Physics.Raycast(ray, out hit))
        {
            Debug.Log("Mouse clicked " + hit.collider.name);
            if (hit.collider.CompareTag("TVButton"))
            {
                AudioSource.PlayClipAtPoint(clickSFX, transform.position);
                hintBehavior.SetHint("The static stripes seem to be communicating a pattern...");
                if (hit.collider.name == correctInputList[inputList.Count])
                {
                    inputList.Add(hit.collider.name);
                    renderer.material = glowMat;
                }
                else
                {
                    inputList.Clear();
                    renderer.material = defaultMat;
                }

            }
        }
    }

    void Click()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RecordButton(ray);
            CheckPattern();
        }
    }

    void CheckPattern()
    {
        if (InputCheck())
        {
            complete = true;
            hintBehavior.SetHint("Check out the pizza on the table...");
            
            if (screen && emptyMat)
            {
                ScreenBehavior.SwitchScreen(screen, emptyMat);
            }
            if (audioSource)
            {
                audioSource.Stop();
            }
        }
    }

    bool InputCheck()
    {
        if (inputList.Count >= correctInputList.Count)
        {
            List<string> subList = inputList.GetRange
            (inputList.Count - correctInputList.Count, correctInputList.Count);
            return System.Linq.Enumerable.SequenceEqual(subList, correctInputList);
        }
        else
        {
            return false;
        }
    }
}
