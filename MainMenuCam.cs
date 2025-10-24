using UnityEngine;

public class MainMenuCam : MonoBehaviour
{
    public Transform cursorImg;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (cursorImg)
        {
            cursorImg.position = Input.mousePosition;
        }
    }
}
