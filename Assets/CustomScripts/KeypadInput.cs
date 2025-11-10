using System.Collections.Generic;
using UnityEngine;
using Oculus.Interaction;
using System.Collections;
using TMPro;

public class KeypadInput : MonoBehaviour
{
    [Tooltip("Assign 10 poke buttons here in order 0-9.")]
    public List<PokeInteractable> pokeButtons;
    private string entered;

    public TextMeshPro Display;

    public float forwardDistance = 0.5f;
    public float heightOffset = -0.3f;
    public float downwardTilt = 0f;


    void Start()
    {
        for (int i = 0; i < pokeButtons.Count; i++)
        {
            int index = i; // Capture index locally for closure
            if (pokeButtons[i] != null)
            {
                pokeButtons[i].WhenPointerEventRaised += (evt) => OnPointerEvent(evt, index);
                
            }
        }
    }

    private void Update()
    {
        PositionMenuInFront();
    }



    private void PositionMenuInFront()
    {
        // Transform cam = Camera.main.transform;
        // menuCanvas.transform.position = cam.position + cam.forward * .5f;
        // menuCanvas.transform.rotation = Quaternion.LookRotation(cam.forward);

        Transform cam = Camera.main.transform;
        Vector3 offset = cam.forward * forwardDistance + cam.up * heightOffset;
        transform.position = cam.position + offset;

        //Optional for more smooth
        //Vector3 targetPos = cam.position + cam.forward * 0.5f + cam.up * -0.3f;
        //transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * 5f);


        // Base look rotation
        Quaternion lookRotation = Quaternion.LookRotation(cam.forward);

        // Add a downward tilt of 0 degrees around the local X axis
        Quaternion tilt = Quaternion.Euler(downwardTilt, 0f, 0f);
        transform.rotation = lookRotation * tilt;
    }

    private void OnPointerEvent(PointerEvent evt, int number)
    {



        if ((number < 11) && evt.Type == PointerEventType.Unselect){
            entered += number.ToString();
            Display.text = entered;
        }
        

    }



    private void OnDestroy()
    {
        for (int i = 0; i < pokeButtons.Count; i++)
        {
            int index = i;
            if (pokeButtons[i] != null)
            {
                pokeButtons[i].WhenPointerEventRaised -= (evt) => OnPointerEvent(evt, index);
            }
        }
    }


}
