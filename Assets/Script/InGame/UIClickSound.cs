using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using FMODUnity;

public class UIClickSound : MonoBehaviour
{
    [SerializeField] private EventReference clickEvent;  

    void Update()
    {
        if (clickEvent.IsNull) return;
        if (!Input.GetMouseButtonDown(0)) return;
        if (EventSystem.current == null) return;
        // nút nào đang nằm dưới con trỏ?
        PointerEventData data = new PointerEventData(EventSystem.current)
        {
            position = Input.mousePosition
        };
        var results = new System.Collections.Generic.List<RaycastResult>();
        EventSystem.current.RaycastAll(data, results);
        foreach (RaycastResult r in results)
        {
            Button b = r.gameObject.GetComponentInParent<Button>();
            if (b != null)
            {
                if (b.interactable) RuntimeManager.PlayOneShot(clickEvent);
                return;   
            }
        }
    }
}