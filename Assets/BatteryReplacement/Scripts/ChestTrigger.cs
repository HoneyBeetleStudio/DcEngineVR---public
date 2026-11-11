using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class ChestTrigger : MonoBehaviour
{
    public bool giysiGiyildiMi = false;

    public AudioSource ses_kaynagı;
    public AudioClip giyme_sesi;

    private void Start()
    {
        CekinceGiy.Bagla(this, "Apron", Giy);
    }

    private void OnTriggerEnter(Collider other)
    {
        XRGrabInteractable grab =
            other.GetComponentInParent<XRGrabInteractable>();

        if (grab == null)
            return;

        if (!grab.CompareTag("Apron"))
            return;

        if (!grab.isSelected)
            return;

        Giy(grab);
    }

    private void Giy(XRGrabInteractable grab)
    {
        if (giysiGiyildiMi)
            return;

        giysiGiyildiMi = true;

        StartCoroutine(Giydir(grab));
    }

    private IEnumerator Giydir(XRGrabInteractable grab)
    {
        if (ses_kaynagı != null && giyme_sesi != null)
        {
            ses_kaynagı.PlayOneShot(giyme_sesi);
            yield return new WaitForSeconds(giyme_sesi.length);
        }

        grab.gameObject.SetActive(false);
    }
}