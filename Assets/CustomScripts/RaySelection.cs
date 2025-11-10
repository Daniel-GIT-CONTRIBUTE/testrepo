using UnityEngine;
using Oculus.Interaction;
using System.Collections.Generic;
public class RaySelection : MonoBehaviour
{
    public RayInteractable _rayInteractable;
    public List<GameObject> icons;
    void Awake()
    {
        _rayInteractable = GetComponent<RayInteractable>();
        if (_rayInteractable == null)
        {
            Debug.LogError("RayInteractable component not found on " + gameObject.name);
        }
    }

    void Update()
    {
        if (_rayInteractable != null && _rayInteractable.State == InteractableState.Select)
        {
            Debug.Log(gameObject.name + " is selected by Ray Interaction.");
        }
    }
}
