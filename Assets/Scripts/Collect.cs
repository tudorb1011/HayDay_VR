using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class Collect : MonoBehaviour
{
    public int sellValue = 10;
    private PlayerScript player;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.GetComponent<PlayerScript>();
    }

    public void CollectCrop()
    {
        if (player != null)
            player.AddMoney(sellValue);

        var interactable = GetComponent<XRBaseInteractable>();
        if (interactable != null)
        {
            var interactors = new List<IXRSelectInteractor>(interactable.interactorsSelecting);
            foreach (var interactor in interactors)
            {
                interactable.interactionManager.SelectExit(interactor, interactable);
                if (interactor is XRSocketInteractor socket)
                    socket.recycleDelayTime = 0f;
            }
        }

        Destroy(gameObject);
    }
}
