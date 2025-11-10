using UnityEngine;
using TMPro;


public class Keypad3Input : MonoBehaviour
{

    // Cam control
    public float forwardDistance = 0.5f;
    public float heightOffset = -0.3f;
    public float downwardTilt = 0f;

    // Entered number so far
    private string entered;

    // The buttons
    public UnityEngine.UI.Toggle[] toggles;

    // display output 
    public TextMeshProUGUI output;

    private int participantID;

    public UIManager uiManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < toggles.Length; i++)
        {
            int index = i; // capture the current index

            toggles[i].onValueChanged.AddListener((_) => OnToggle(index));
        }

    }

    private void Update()
    {
        //PositionMenuInFront();
    }


    private void OnToggle(int number)
    {

        if (number < 10)
        {
            entered += number.ToString();
            output.text = entered;
        }
        else if (number == 10)
        {
            string lastCharDeleted = entered.Substring(0, entered.Length - 1);
            entered = lastCharDeleted;
            output.text = entered;
        }
        else if (number == 11)
        {
            participantID = int.Parse(entered);
            Debug.Log($"from Keypad3Input: participantID is {participantID}");
            uiManager.IDRecievedFromUser(participantID);
            DisableSelf();
        }
    }


    public void DisableSelf()
    {
        gameObject.SetActive(false);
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

    public int getID()
    {
        return participantID;
    }
    
}


