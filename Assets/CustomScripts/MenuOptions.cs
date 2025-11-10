using UnityEngine;
using UnityEngine.SceneManagement;
using Oculus.Interaction;
using Meta.XR.ImmersiveDebugger.UserInterface.Generic;
using UnityEngine.Events;
public class MenuOptions : MonoBehaviour
{
    
    private int RenderStyle = 0;

    public void low()
    {
        Debug.Log("registered low");
        if(RenderStyle == 0){
            SceneManager.LoadScene("low");
        } 
        else 
        {
            SceneManager.LoadScene("low_");
        }
    }

    public void medium()
    {
        Debug.Log("registered med");
        if(RenderStyle == 0){
            SceneManager.LoadScene("medium");
        } 
        else 
        {
            SceneManager.LoadScene("medium_");
        }
    }

    public void high()
    {
        Debug.Log("registered high");
        if(RenderStyle == 0){
            SceneManager.LoadScene("high");
        } 
        else 
        {
            SceneManager.LoadScene("high_");
        }
    }


    private void changeScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }


    public void changeStyle()
    {
            // toggle rendering style (0 or 1)
            RenderStyle += 1;
            RenderStyle = RenderStyle % 2;
            // scene name is always XXX or XXX_, so toggle btwn that and change scene
            string scene = ToggleUnderscore(SceneManager.GetActiveScene().name);
            changeScene(scene);

    }

    private string ToggleUnderscore(string input)
    {
        if (input.Contains("_"))
        {
            return input.Replace("_", "");
        }
        else
        {
            return input + "_";
        }
    }


    // public void next()
    // {
    //         if (SceneManager.GetActiveScene().name == "low")
    //         {
    //             SceneManager.LoadScene("medium");
    //         }
    //         else if (SceneManager.GetActiveScene().name == "medium")
    //         {
    //             SceneManager.LoadScene("high");
    //         }
    //         else if (SceneManager.GetActiveScene().name == "high")
    //         {
    //             SceneManager.LoadScene("low");
    //         }
    //         else 
    //         {
    //             print("error!: next scene not found");
    //         };
    // }

}
