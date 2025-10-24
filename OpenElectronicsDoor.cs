using UnityEditor;
using UnityEngine;

public class OpenElectronicsDoor : MonoBehaviour
{
    public RotateWireBehavior rotateWireBehavior;
    public AudioSource audioSource;

    private Animator animator;
    private bool done = false;

    void Start()
    {
        animator = GetComponent<Animator>();
    }
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.transform == transform && !rotateWireBehavior.puzzleSolved)
                {
                    AnimateDoor();
                }
            }
        }
        if (rotateWireBehavior.puzzleSolved && !done)
        {
            done = true;
            AnimateDoor();
        }

    }

    void AnimateDoor()
    {
        animator.SetTrigger("doorClicked");
        audioSource.Play();
    }
}
