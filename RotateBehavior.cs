using UnityEngine;

public class RotateBehavior : MonoBehaviour
{
    public static int correctPlacement = 0;
    int rotationAngle;
    private bool alreadyCounted = false;

    public AudioClip paperSFX;
    void Start()
    {
        SetTiles();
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
                    AudioSource.PlayClipAtPoint(paperSFX, transform.position);
                    gameObject.transform.Rotate(0, 90, 0);
                    if (gameObject.transform.eulerAngles.y == 180 && !alreadyCounted)
                    {
                        correctPlacement++;
                        alreadyCounted = true;
                    }
                    else if (gameObject.transform.eulerAngles.y != 180 && alreadyCounted)
                    {
                        correctPlacement--;
                        alreadyCounted = false;
                    }
                }
            }
        }
    }
    void CheckCorrectPlacements()
    {
        if (correctPlacement > 8)
        {
            Destroy(gameObject);
        }
    }
    void SetTiles()
    {
        rotationAngle = Random.Range(1, 3) * 90;
        transform.Rotate(0, rotationAngle, 0);

    }
}

