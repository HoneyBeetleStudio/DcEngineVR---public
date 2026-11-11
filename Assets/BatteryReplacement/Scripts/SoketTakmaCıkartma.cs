using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class SoketTakmaCıkartma : MonoBehaviour
{
    public GameObject conn1Connected;
    public GameObject conn2Connected;
    public GameObject conn3Connected;
    public GameObject conn4Connected;
    public GameObject conn5Connected;
    public GameObject conn1Disconnected;
    public GameObject conn2Disconnected;
    public GameObject conn3Disconnected;
    public GameObject conn4Disconnected;
    public GameObject conn5Disconnected;

    public XRBaseInteractor sagElInteractor;
    public XRBaseInteractor solElInteractor;
    void Update()
    {
        EldenGelenEtkilesimiKontrolEt(sagElInteractor);
        EldenGelenEtkilesimiKontrolEt(solElInteractor);
    }

    // A hand that just toggled a socket must release grip before it can toggle again,
    // otherwise the swapped-in part under the same hand is grabbed at once and flips back.
    // Unlocks after the hand has held nothing for this long (a held grip re-grabs within a frame).
    private const float BirakmaSuresi = 0.3f;
    private readonly System.Collections.Generic.Dictionary<XRBaseInteractor, float> birakmasiBekleniyor = new();

    private void EldenGelenEtkilesimiKontrolEt(XRBaseInteractor elInteractor)
    {
        if (elInteractor == null) return;

        if (birakmasiBekleniyor.TryGetValue(elInteractor, out float bosSure))
        {
            bosSure = (elInteractor.hasSelection || elInteractor.isSelectActive) ? 0f : bosSure + Time.deltaTime;
            if (bosSure >= BirakmaSuresi) birakmasiBekleniyor.Remove(elInteractor);
            else birakmasiBekleniyor[elInteractor] = bosSure;
            return;
        }

        if (!elInteractor.hasSelection) return;

        IXRSelectInteractable tutulanObje = elInteractor.firstInteractableSelected;

        if (tutulanObje != null && tutulanObje.transform.tag.StartsWith("Conn"))
        {
            birakmasiBekleniyor[elInteractor] = 0f;
            if (tutulanObje.transform.CompareTag("Conn1Connected"))
            {
                conn1Connected.SetActive(false);
                conn1Disconnected.SetActive(true);
            }
            else if (tutulanObje.transform.CompareTag("Conn1Disconnected"))
            {
                conn1Disconnected.SetActive(false);
                conn1Connected.SetActive(true);
            }
            else if (tutulanObje.transform.CompareTag("Conn2Connected"))
            {
                conn2Connected.SetActive(false);
                conn2Disconnected.SetActive(true);
            }
            else if (tutulanObje.transform.CompareTag("Conn2Disconnected"))
            {
                conn2Disconnected.SetActive(false);
                conn2Connected.SetActive(true);
            }
            else if (tutulanObje.transform.CompareTag("Conn3Connected"))
            {
                conn3Connected.SetActive(false);
                conn3Disconnected.SetActive(true);
            }
            else if (tutulanObje.transform.CompareTag("Conn3Disconnected"))
            {
                conn3Disconnected.SetActive(false);
                conn3Connected.SetActive(true);
            }
            else if (tutulanObje.transform.CompareTag("Conn4Connected"))
            {
                conn4Connected.SetActive(false);
                conn4Disconnected.SetActive(true);
            }
            else if (tutulanObje.transform.CompareTag("Conn4Disconnected"))
            {
                conn4Disconnected.SetActive(false);
                conn4Connected.SetActive(true);
            }
            else if (tutulanObje.transform.CompareTag("Conn5Connected"))
            {
                conn5Connected.SetActive(false);
                conn5Disconnected.SetActive(true);
            }
            else if (tutulanObje.transform.CompareTag("Conn5Disconnected"))
            {
                conn5Disconnected.SetActive(false);
                conn5Connected.SetActive(true);
            }
        }
    }

    public bool TumSoketlerSokulduMu
    {
        get
        {
            return conn1Disconnected.activeSelf &&
                   conn2Disconnected.activeSelf &&
                   conn3Disconnected.activeSelf &&
                   conn4Disconnected.activeSelf &&
                   conn5Disconnected.activeSelf;
        }
    }
}
