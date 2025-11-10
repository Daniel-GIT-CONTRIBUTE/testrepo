using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class MenuController : MonoBehaviour
{
    public GameObject menuCanvas;
    public GameObject prefab;
    public float speed = 20;
    public Transform leftHandAnchor;
    public bool debugger = true;
    void Update()
    {
        if (OVRInput.GetDown(OVRInput.Button.Two, OVRInput.Controller.LTouch))
        {
            ToggleMenu();
            Debug.Log("button pressed");
        }

        if ((OVRInput.GetActiveController() & OVRInput.Controller.LTouch) != 0 &&
        OVRInput.GetDown(OVRInput.Button.One, OVRInput.Controller.LTouch))
                    //if (OVRInput.GetActiveController() == OVRInput.Controller.LTouch && 
            //OVRInput.GetDown(OVRInput.Button.One, OVRInput.Controller.LTouch))
        {
            if (prefab != null && debugger){ SpawnPrefab(); }
            else { Debug.LogWarning("no prefab assigned for spawning"); }
        }
    }

    private void ToggleMenu()
    {
        menuCanvas.SetActive(!menuCanvas.activeSelf);

        if (menuCanvas.activeSelf)
        {
            PositionMenuInFront();
        }
    }

    private void SpawnPrefab()
    {
        GameObject spawnedObj = Instantiate(prefab, leftHandAnchor.position, leftHandAnchor.rotation);
        Rigidbody spawnedObjRB = spawnedObj.GetComponent<Rigidbody>();
        spawnedObjRB.linearVelocity = leftHandAnchor.forward * speed;
    }


    private void PositionMenuInFront()
    {
        // Transform cam = Camera.main.transform;
        // menuCanvas.transform.position = cam.position + cam.forward * .5f;
        // menuCanvas.transform.rotation = Quaternion.LookRotation(cam.forward);

        Transform cam = Camera.main.transform;
        Vector3 offset = cam.forward * 0.5f - cam.up * 0.4f;
        menuCanvas.transform.position = cam.position + offset;

        // Base look rotation
        Quaternion lookRotation = Quaternion.LookRotation(cam.forward);

        // Add a downward tilt of 40 degrees around the local X axis
        Quaternion tilt = Quaternion.Euler(20f, 0f, 0f);
        menuCanvas.transform.rotation = lookRotation * tilt;
    }

   

}
