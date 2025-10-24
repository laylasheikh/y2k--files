using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScreenBehavior : MonoBehaviour
{
    public Material staticMat;
    public Material emptyMat;
    public static bool screenSolved;

    private bool bootUpShown = false;
    private bool bootUpDismissed = false;

    public TMP_InputField question1;
    public TMP_InputField question2;
    public TMP_InputField question3;

    public GameObject winScreen;

    public static bool TVsolved = false;
    public CameraSwitch cameraSwitch;

    public LevelManager levelManager;

    HintBehavior hintBehavior;

    void Start()
    {
        Renderer renderer = GetComponent<Renderer>();
        renderer.material = staticMat;

        screenSolved = false;
        TVsolved = false;


        winScreen.SetActive(false);

        hintBehavior = GameObject.FindGameObjectWithTag("Phone").GetComponent<HintBehavior>();

    }

    void Update()
    {
        Transform bootUpMsg = transform.Find("Canvas/StartupMessage");
        Transform questionMsg = transform.Find("Canvas/SecurityQuestions");

        if (screenSolved && !bootUpShown)
        {
            bootUpMsg.gameObject.SetActive(true);
            bootUpShown = true;
        }

        if (bootUpShown && !bootUpDismissed && Input.GetKeyUp(KeyCode.Return))
        {
            bootUpMsg.gameObject.SetActive(false);
            questionMsg.gameObject.SetActive(true);
            bootUpDismissed = true;
        }

        CountPasswords();
    }

    public static void SwitchScreen(GameObject obj, Material emptyMat)
    {
        Renderer renderer = obj.GetComponent<Renderer>();
        if (renderer)
        {
            renderer.material = emptyMat;
            screenSolved = true;
        }
    }

    public void CountPasswords()
    {
        if (question1.text.Contains("MUSHROOM"))
        {
            //question1.readOnly = true;
            hintBehavior.SetHint("Check out the framed photo and rotate. What can it tell you...?");

            if (question2.text == "1946")
            {
                hintBehavior.SetHint("Zoom in on the mail...");
                if (question3.text == "0146")
                {
                    ScreenBehavior.SwitchScreen(gameObject, emptyMat);
                    if (winScreen)
                    {
                        gameObject.SetActive(false);
                        winScreen.SetActive(true);
                        //levelManager.LevelBeat();
                    }
                    hintBehavior.SetHint("Walk through the green door...");
                    TVsolved = true;
                }
            }
        }
    }
}