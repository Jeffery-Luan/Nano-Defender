using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class UIRaycast : MonoBehaviour
{
    PointerEventData ped;
    List<RaycastResult> results = new();

    void Update()
    {
        if (ped == null)
            ped = new PointerEventData(EventSystem.current);

        ped.position = Input.mousePosition;
        results.Clear();
        EventSystem.current.RaycastAll(ped, results);
        if (results.Count > 0)
            Debug.Log("Top UI under mouse: " + results[0].gameObject.name);
    }
}
