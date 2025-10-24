using System;
using System.Collections.Generic;
using UnityEngine;

public class LockManager : MonoBehaviour
{

    public KeyManager keys;
    private bool ableToUnlock;
    private int unlocked;
    //private string activeKeyColor;
    public LevelManager level;
    public static bool locksUnlocked = false;
    HintBehavior hintBehavior;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ableToUnlock = false;
        unlocked = 0;
        hintBehavior = GameObject.FindGameObjectWithTag("Phone").GetComponent<HintBehavior>();
    }

    // Update is called once per frame
    void Update()
    {

        ableToUnlock = keys.AllKeysCollected();

        if (Input.GetMouseButtonDown(0) && ableToUnlock)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;


            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider.CompareTag("Lock"))
                {
                    if (ableToUnlock)
                    {
                        GameObject hitObject = hit.collider.gameObject;
                        //Debug.Log("hit a lock");
                        Unlocking(hitObject);
                        //Debug.Log("unlocked lock");
                        unlocked++;
                    }
                    else
                    {
                        hintBehavior.SetHint("Looks like we need to find more keys...");
                    }

                }
            }
        }
        AllUnlocked();
        /*
        activeKeyColor = keys.getActiveKeyColor();

        ableToUnlock = !string.IsNullOrEmpty(activeKeyColor);

        if (Input.GetMouseButtonDown(0) && ableToUnlock)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;


            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider.CompareTag("Lock"))
                {
                    GameObject hitObject = hit.collider.gameObject;
                    Material lockMat = hitObject.GetComponent<Renderer>().material;

                    if (lockMat.name == "RedLockMat" && activeKeyColor == "Red")
                    {
                        Unlocking(hitObject);
                        unlocked++;
                    }
                    else if (lockMat.name == "BlueLockMat" && activeKeyColor == "Blue")
                    {
                        Unlocking(hitObject);
                        unlocked++;
                    }
                    else if (lockMat.name == "GreenLockMat" && activeKeyColor == "Green")
                    {
                        Unlocking(hitObject);
                        unlocked++;
                    }
                    else
                    {
                        keys.reactivateKey();
                    }
                }
            }
        }
        AllUnlocked();
        */
    }

    void Unlocking(GameObject toUnlock)
    {
        Animator animator = toUnlock.GetComponent<Animator>();
        animator.SetBool("Unlocked", true);
        /*
        Quaternion currentRotation = Quaternion.Euler(0f, toUnlock.transform.eulerAngles.y, 0f);
        Quaternion additionalRotation = Quaternion.Euler(0f, 90f, 0f);
        toUnlock.transform.rotation = currentRotation * additionalRotation;
        
        Vector3 currentRotation = toUnlock.transform.eulerAngles;
        Vector3 newRotation = new Vector3(currentRotation.x, currentRotation.y + 90f, currentRotation.z);
        toUnlock.transform.eulerAngles = newRotation;*/
    }

    public void AllUnlocked() {
        if (unlocked == 3)
        {
           // level.LevelBeat();
            locksUnlocked = true;
        }
    }
}
