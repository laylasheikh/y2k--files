using UnityEngine;

public class RotateWireBehavior : MonoBehaviour
{
    public static int correctWires = 0;
    int rotationAngle;
    private bool alreadyCounted = false;
    public bool puzzleSolved;

    public AudioClip wireSFX;
    HintBehavior hintBehavior;
    void Start()
    {
        SetTiles();
        puzzleSolved = false;
        hintBehavior = GameObject.FindGameObjectWithTag("Phone").GetComponent<HintBehavior>();

    }

    // Update is called once per frame
    void Update()
    {
        RotateTile();
        CheckCorrectPlacements();
    }
    void RotateTile()
    {
        if (Input.GetMouseButtonDown(0))
        {
            RaycastHit hit;
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out hit))
            {
                if (string.Equals(hit.collider.name, GetComponent<Collider>().name))
                {
                    AudioSource.PlayClipAtPoint(wireSFX, transform.position);
                    gameObject.transform.Rotate(0, 0, 90);
                    if (gameObject.transform.eulerAngles.z == 90 && !alreadyCounted)
                    {
                        correctWires++;
                        alreadyCounted = true;
                    }
                    else if (gameObject.transform.eulerAngles.z != 90 && alreadyCounted)
                    {
                        correctWires--;
                        alreadyCounted = false;
                        hintBehavior.SetHint("These wires seem broken...");
                    }
                }
            }
        }
    }
    void CheckCorrectPlacements()
    {
        if (correctWires == 9)
        {
            puzzleSolved = true;
            //Debug.Log("all wires placed correctly");
        }
    }

    void SetTiles()
    {
        rotationAngle = Random.Range(1, 3) * 90;
        transform.Rotate(0, 0, rotationAngle);
    }
}
