using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class GloveWear : MonoBehaviour
{
    public AudioSource ses_kaynagı;
    public AudioClip giyme_sesi;

    [Header("Hand Meshes")]
    public SkinnedMeshRenderer leftHand;
    public SkinnedMeshRenderer rightHand;

    [Header("Glove Material")]
    public Material gloveMaterial;

    [Header("Giyilince kaybolacak diğer eldivenler")]
    public GameObject[] digerEldivenler;

    private bool equipped = false;
    public bool eldivenGiyildiMi = false;

    private void Start()
    {
        CekinceGiy.Bagla(this, "Glove", Giy);
    }

    private void OnTriggerEnter(Collider other)
    {
        XRGrabInteractable grab =
            other.GetComponentInParent<XRGrabInteractable>();

        if (grab == null)
            return;

        if (!grab.CompareTag("Glove"))
            return;

        if (!grab.isSelected)
            return;

        Giy(grab);
    }

    private void Giy(XRGrabInteractable grab)
    {
        if (equipped)
            return;

        equipped = true;
        eldivenGiyildiMi = true;

        foreach (var e in digerEldivenler)
            if (e != null)
                e.SetActive(false);

        leftHand.material = gloveMaterial;
        rightHand.material = gloveMaterial;

        StartCoroutine(EldiveniGiy(grab));
    }

    private IEnumerator EldiveniGiy(XRGrabInteractable grab)
    {
        if (ses_kaynagı != null && giyme_sesi != null)
        {
            ses_kaynagı.PlayOneShot(giyme_sesi);
            yield return new WaitForSeconds(giyme_sesi.length);
        }

        grab.gameObject.SetActive(false);
    }
}