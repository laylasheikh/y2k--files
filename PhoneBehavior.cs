using System.Collections;
using UnityEngine;

public class phoneBehavior : MonoBehaviour
{
    public static bool active;
    HintBehavior hintBehavior;
    void Start()
    {
        hintBehavior = gameObject.GetComponent<HintBehavior>();
        StartCoroutine(Deactivate());
    }

    IEnumerator Deactivate()
    {
        yield return new WaitForSeconds(0.1f);
        gameObject.SetActive(false);
    }

    public void ActivatePhone()
    {
        if (active)
        {
            gameObject.SetActive(false);
            active = false;
        }
        else
        {
            gameObject.SetActive(true);
            active = true;
            hintBehavior.Idle();
        }
    }
}

