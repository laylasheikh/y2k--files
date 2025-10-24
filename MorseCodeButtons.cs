using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class MorseCodeButtons : MonoBehaviour
{
    public AudioSource audioSource;

    public AudioClip microwaveDoorSFX;
    public Animator animator;

    List<string> inputList;
    List<string> correctInputList;

    HintBehavior hintBehavior;

    void Start()
    {
        inputList = new List<string>();
        correctInputList = new List<string>
        { "Dash", "Dot", "Dash", "Dot", "Dot", "Dash", "Dash", "Enter"};
        hintBehavior = GameObject.FindGameObjectWithTag("Phone").GetComponent<HintBehavior>();
        hintBehavior.SetHint("There seems to be a connection between the poster and the paper on the counter...");

    }
    public void RecordButton(string str)
    {
        audioSource.Play();
        inputList.Add(str);
        hintBehavior.SetHint("The dash and the dot buttons look familiar...");

        if (InputCheck())
        {
            audioSource.clip = microwaveDoorSFX;
            audioSource.Play();
            animator.SetBool("microwaveSolved", true);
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
