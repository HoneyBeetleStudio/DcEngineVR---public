using System;
using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// When a clothing item with the given tag is grabbed (near or far), wear it as soon as it is pulled close to the player.
public static class CekinceGiy
{
    public static void Bagla(MonoBehaviour sahip, string etiket, Action<XRGrabInteractable> giy, float mesafe = 0.7f)
    {
        foreach (var g in UnityEngine.Object.FindObjectsByType<XRGrabInteractable>(FindObjectsInactive.Include))
            if (g.CompareTag(etiket))
                g.selectEntered.AddListener(_ => sahip.StartCoroutine(YaklasinciyaBekle(g, giy, mesafe)));
    }

    private static IEnumerator YaklasinciyaBekle(XRGrabInteractable g, Action<XRGrabInteractable> giy, float mesafe)
    {
        while (g != null && g.isSelected && g.gameObject.activeInHierarchy)
        {
            var cam = Camera.main;
            // model pivots are offset from their visuals, so measure from the collider
            Vector3 merkez = g.colliders.Count > 0 ? g.colliders[0].bounds.center : g.transform.position;
            if (cam != null && Vector3.Distance(merkez, cam.transform.position) <= mesafe)
            {
                giy(g);
                yield break;
            }
            yield return null;
        }
    }
}
