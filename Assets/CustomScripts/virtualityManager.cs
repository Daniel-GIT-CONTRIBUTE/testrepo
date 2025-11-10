using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class VirtualityManager : MonoBehaviour
{
    // Clock and other landmarks will be toggled on or off
    public List<GameObject> Landmarks;
    public List<GameObject> Walls;
    public Material InvisibleMaterial; 

    // Given an int 0,1, or 2, changes room prefab to the right virtuality
    public void ChangeVirtuality(int level)
    {
        Debug.Log("in script: virtualityManager");
        Debug.Log("Setting virtuality: "  + level);
        switch (level) 
        { 
            case 0:
                RealReal(); break;
            case 1:
                RealNone(); break;
            case 2:
                VirtualVirtual(); break;
            case 3:
                VirtualNone(); break;
            default:
                Debug.Log($"virtuality level not found");
                break;

        }

    }


    private void RealReal()
    {
        Debug.Log("in Real Real");
        setWallsInvisible();
        setLandmarksInvisible();
        Debug.Log("Real Real success");
    }

    private void RealNone()
    {
        Debug.Log("in Real None");
        setWallsInvisible();
        setLandmarksInvisible();
        Debug.Log("Real None success");
    }

    private void VirtualVirtual() 
    {
        Debug.Log("in Virtual Virtual");
        setWallsVisible();
        setLandmarksVisible();
        Debug.Log("Virtual Virtual success");
    }


    private void VirtualNone() 
    {
        Debug.Log("in Virtual None");
        setWallsVisible();
        setLandmarksInvisible();
        Debug.Log("Virtual None success");
    }

    private void setWallsInvisible()
    {
        foreach (var wall in Walls) 
        {
            wall.SetActive(false);
        }
        
    }

    private void setWallsVisible()
    {
        foreach (var wall in Walls)
        {
            wall.SetActive(true);
        }
    }

    private void setLandmarksVisible()
    {
        foreach (var landmark in Landmarks)
        { 
            landmark.SetActive(true);
        }
    }

    private void setLandmarksInvisible()
    {
        foreach (var landmark in Landmarks)
        {
            landmark.SetActive(false);
        }
    }

}
