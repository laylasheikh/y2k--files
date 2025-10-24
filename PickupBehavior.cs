using System.Collections.Generic;
using UnityEngine;

public class PickupBehavior : MonoBehaviour
{
    
    public class Magnet
    {
        public string name;
        public int index;
        public Target target;
    }

    public Dictionary<string, Magnet> magnets = new Dictionary<string, Magnet>();

    public class Target
    {
        public string name;
        public int index;
        public bool targetCorrect;
    }

    public Dictionary<string, Target> targets = new Dictionary<string, Target>();

    bool gameWon = false;
    public Transform handAnchor;
    GameObject heldItem = null;
    GameObject originalObject = null;
    Quaternion originalRotation;
    Magnet pickedUpMagnet = null;

    public Animator animator;
    public AudioClip magnetSFX;
    public AudioClip openDoorSFX;

    HintBehavior hintBehavior;

    void Start()
    {
        hintBehavior = GameObject.FindGameObjectWithTag("Phone").GetComponent<HintBehavior>();
    }
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit))
            {
                //Debug.Log("Mouse Clicked " + hit.collider.name);
                GameObject clickedObj = hit.collider.gameObject;
                //Debug.Log("Object clicked: " +  clickedObj.name);

                /*
                if (clickedObj.CompareTag("Pickup"))
                {
                    Debug.Log("Clicked item is a pickup");
                }*/

                if (pickedUpMagnet == null && clickedObj.CompareTag("Pickup"))
                {
                    pickedUpMagnet = PickupMagnet(clickedObj);
                }
                else if (pickedUpMagnet != null && clickedObj.CompareTag("Surface"))
                {
                    if (originalObject)
                    {
                        PlaceMagnet(hit, clickedObj.transform, pickedUpMagnet);
                    }

                    heldItem = null;
                    originalObject = null;
                    pickedUpMagnet = null;
                }
                else if(pickedUpMagnet != null && clickedObj.CompareTag("PickupTarget"))
                {
                    //Debug.Log("Clicked a target");
                    if (originalObject)
                    {
                        PlaceMagnet(hit, clickedObj.transform, pickedUpMagnet);
                    }

                    CheckTarget(clickedObj);

                    heldItem = null;
                    originalObject = null;
                    pickedUpMagnet = null;
                }
            }
        }
    }
    
    Magnet PickupMagnet(GameObject clickedObj)
    {
        originalObject = clickedObj;
        originalRotation = clickedObj.transform.rotation;
        originalObject.SetActive(true);

        heldItem = Instantiate(clickedObj);
        heldItem.transform.SetParent(handAnchor);
        heldItem.transform.localPosition = Vector3.zero;
        heldItem.transform.rotation = originalRotation;

        originalObject.SetActive(false);

        if (!magnets.TryGetValue(clickedObj.name, out Magnet magnet))
        {
            IndexHolder indexHolder = clickedObj.GetComponent<IndexHolder>();
            Magnet newMagnet = new Magnet
            {
                name = clickedObj.name,
                index = indexHolder != null ? indexHolder.index : -1,
                target = null
            };
            magnets.Add(clickedObj.name, newMagnet);
            magnet = newMagnet;
        }

        return magnet;
    }

    void PlaceMagnet(RaycastHit hit, Transform parentTransform, Magnet magnet)
    {
        hintBehavior.SetHint("Some of these magnets have locations on them...");

        GameObject targetParent = null;

        if (parentTransform.name == "Whiteboard")
        {
            targetParent = GameObject.Find("Whiteboard");
        }
        else
        {
            targetParent = GameObject.Find("FridgeDoorPivot");
        }

        if (magnet.target != null)
        {
            magnet.target.targetCorrect = false;
        }

        Vector3 worldPos = hit.point;
        Quaternion worldRot = originalRotation;

        originalObject.transform.SetParent(targetParent.transform, true);
        originalObject.transform.position = worldPos;
        originalObject.transform.rotation = worldRot;
        
        if (magnetSFX)
            AudioSource.PlayClipAtPoint(magnetSFX, worldPos);

        originalObject.SetActive(true);

        Destroy(heldItem);
    }

    void CheckTarget(GameObject clickedObj)
    {

        if (!targets.TryGetValue(clickedObj.name, out Target target))
        {
            IndexHolder indexHolder = clickedObj.GetComponent<IndexHolder>();
            Target newTarget = new Target
            {
                name = clickedObj.name,
                index = indexHolder != null ? indexHolder.index : -1
            };
            targets.Add(clickedObj.name, newTarget);
            target = newTarget;
        }

        if (magnets.TryGetValue(originalObject.name, out Magnet magnet))
        {
            target.targetCorrect = (target.index == magnet.index);
            magnet.target = target;
            //Debug.Log(target.name + " has magnet " + magnet.index + " on it.");
        }

        if (CheckMagnetSpots() && gameWon == false)
        {
            //Debug.Log("All targets are correctly matched");
            if (openDoorSFX)
                AudioSource.PlayClipAtPoint(openDoorSFX, gameObject.transform.position);
            if (animator)
                animator.SetTrigger("openFridge");
            gameWon = true;
        }
    }
    bool CheckMagnetSpots()
    {
        bool allMagnetsCorrect = true;
        if (targets.Count != 3)
            return false;

        foreach (Target target in targets.Values)
        {
            if (!target.targetCorrect)
            {
                allMagnetsCorrect = false;
            }
        }

        return allMagnetsCorrect;
    }

}
