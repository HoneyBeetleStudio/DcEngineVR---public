using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// Put on the helmet: grabbing it and pulling it close to the player wears it (hides it).
public class BaretGiy : MonoBehaviour
{
    public AudioSource ses_kaynagi;
    public AudioClip giyme_sesi;

    public bool baretGiyildiMi = false;

    private void Start()
    {
        CekinceGiy.Bagla(this, gameObject.tag, Giy);
    }

    private void Giy(XRGrabInteractable grab)
    {
        if (baretGiyildiMi)
            return;

        baretGiyildiMi = true;
        StartCoroutine(Giydir(grab));
    }

    private IEnumerator Giydir(XRGrabInteractable grab)
    {
        if (ses_kaynagi != null && giyme_sesi != null)
        {
            ses_kaynagi.PlayOneShot(giyme_sesi);
            yield return new WaitForSeconds(giyme_sesi.length);
        }

        grab.gameObject.SetActive(false);
    }
}
