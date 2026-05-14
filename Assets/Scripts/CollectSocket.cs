using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[RequireComponent(typeof(XRSocketInteractor))]
public class CollectSocket : MonoBehaviour
{
    private XRSocketInteractor socket;

    void Awake()
    {
        socket = GetComponent<XRSocketInteractor>();
        socket.recycleDelayTime = 0f;
        socket.selectEntered.AddListener(OnObjectEntered);
    }

    void OnDestroy()
    {
        socket.selectEntered.RemoveListener(OnObjectEntered);
    }

    void OnObjectEntered(SelectEnterEventArgs args)
    {
        var collect = args.interactableObject.transform.GetComponent<Collect>();
        if (collect == null) return;

        collect.CollectCrop();

        socket.keepSelectedTargetValid = false;
        socket.recycleDelayTime = 0f;
    }
}
