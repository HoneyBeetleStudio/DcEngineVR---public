using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// Final stage of the training: after the old battery is lowered and measured, swap it for a new one
// and mount it back (lift up, bolts, HV sockets). Runs after the existing task panel flow finishes.
public class BataryaDegisimi : MonoBehaviour
{
    [Header("Görev paneli")]
    [SerializeField] private GorevPaneliUI panelUI;
    [SerializeField] private UIBataryaVeriGirisi veriGirisi;

    [Header("Eski batarya")]
    [SerializeField] private Transform eskiBatarya;
    [SerializeField] private BataryaSokTak bataryaSokTak;
    [SerializeField] private XRSimpleInteractable eskiBataryaTutamagi;
    [SerializeField] private Transform eskiBataryaPaleti;   // top-centre of the empty pallet

    [Header("Yeni batarya")]
    [SerializeField] private XRGrabInteractable yeniBatarya;
    [SerializeField] private XRSocketInteractor liftYuvasi;   // socket on the scissor-lift plate
    [SerializeField] private Transform aracGovdesi;           // battery mounts under this (car body)
    [SerializeField] private float montajToleransi = 0.06f;

    [Header("Diğer sistemler")]
    [SerializeField] private LiftMovement aracLifti;
    [SerializeField] private LiftAnimationController kucukLift;
    [SerializeField] private BoltRemover boltRemover;
    [SerializeField] private SoketTakmaCıkartma soketler;

    [Header("Vurgulama")]
    [SerializeField] private NesneGorevVurgulama eskiBataryaVurgu;
    [SerializeField] private NesneGorevVurgulama yeniBataryaVurgu;
    [SerializeField] private NesneGorevVurgulama kucukLiftUpVurgu;
    [SerializeField] private NesneGorevVurgulama matkapVurgu;
    [SerializeField] private NesneGorevVurgulama soketVurgu;

    public bool eskiBataryaPaletteMi, yeniBataryaLifteMi, yeniBataryaTakildiMi;

    private Vector3 montajYerel;
    private Quaternion montajYerelDonus;
    private bool eskiBataryaAlinabilir;
    private bool basladi;

    private void Awake()
    {
        // installed pose of the battery relative to the car body; the new one goes back here
        montajYerel = aracGovdesi.InverseTransformPoint(eskiBatarya.position);
        montajYerelDonus = Quaternion.Inverse(aracGovdesi.rotation) * eskiBatarya.rotation;

        if (eskiBataryaTutamagi != null)
        {
            eskiBataryaTutamagi.selectEntered.AddListener(_ => EskiBataryayiPaleteAl());
            eskiBataryaTutamagi.colliders.ForEach(c => c.enabled = false); // keep thermal raycasts on the cells
        }
        liftYuvasi.selectEntered.AddListener(args => { if ((object)args.interactableObject == yeniBatarya) yeniBataryaLifteMi = true; });
        liftYuvasi.selectExited.AddListener(args => { if ((object)args.interactableObject == yeniBatarya && !yeniBataryaTakildiMi) yeniBataryaLifteMi = false; });
        liftYuvasi.socketActive = false;

        // grabbing the new battery (near or far) during step 2 drops it straight onto the lift plate
        yeniBatarya.selectEntered.AddListener(args =>
        {
            if (yeniBataryaAdimi && !(args.interactorObject is XRSocketInteractor))
                StartCoroutine(LifteOtoYerlestir());
        });
    }

    private bool yeniBataryaAdimi;

    private IEnumerator LifteOtoYerlestir()
    {
        yield return null; // don't change selection inside the select event
        var mgr = yeniBatarya.interactionManager;
        if (yeniBatarya.isSelected)
            mgr.SelectExit(yeniBatarya.firstInteractorSelecting, yeniBatarya);
        if (liftYuvasi.socketActive && !liftYuvasi.hasSelection)
            mgr.SelectEnter((IXRSelectInteractor)liftYuvasi, (IXRSelectInteractable)yeniBatarya);
    }

    private IEnumerator Start()
    {
        while (veriGirisi == null || !veriGirisi.sonucGecildiMi)
            yield return null;
        yield return null; // let the previous task finish its last frame
        Baslat();
    }

    public void Baslat()
    {
        if (basladi) return;
        basladi = true;
        StartCoroutine(Akis());
    }

    private GorevSatiriRowUI Satir(string yazi)
    {
        var go = Instantiate(panelUI.gorevSatiriPrefab, panelUI.panel);
        var s = go.GetComponent<GorevSatiriRowUI>();
        s.gorevYazisi.text = yazi;
        s.toggleTamamlandiMi.isOn = false;
        return s;
    }

    private static void Bitti(GorevSatiriRowUI s, NesneGorevVurgulama v = null)
    {
        s.toggleTamamlandiMi.isOn = true;
        if (v != null) v.GorevBitti();
    }

    private IEnumerator Akis()
    {
        panelUI.baslikText.text = "Yeni Bataryayı Tak";
        var s1 = Satir("Eski bataryayı palete al.");
        var s2 = Satir("Yeni bataryayı lifte yerleştir.");
        var s3 = Satir("Lifti kaldırarak bataryayı yerine oturt.");
        var s4 = Satir("Vidaları geri tak.  0/13");
        var s5 = Satir("Soketleri geri bağla.");

        // 1) old battery off the lift
        eskiBataryaAlinabilir = true;
        if (eskiBataryaTutamagi != null) eskiBataryaTutamagi.colliders.ForEach(c => c.enabled = true);
        eskiBataryaVurgu?.GorevBasladi();
        while (!eskiBataryaPaletteMi) yield return null;
        Bitti(s1, eskiBataryaVurgu);

        // 2) new battery onto the lift plate
        liftYuvasi.socketActive = true;
        yeniBataryaAdimi = true;
        yeniBataryaVurgu?.GorevBasladi();
        while (!yeniBataryaLifteMi) yield return null;
        yeniBataryaAdimi = false;
        Bitti(s2, yeniBataryaVurgu);

        // 3) raise it into place (car must be up)
        kucukLiftUpVurgu?.GorevBasladi();
        while (!yeniBataryaTakildiMi)
        {
            if (yeniBataryaLifteMi && aracLifti.liftEnYukardaMi && Vector3.Distance(yeniBatarya.transform.position, aracGovdesi.TransformPoint(montajYerel)) <= montajToleransi)
                YeniBataryayiMonteEt();
            yield return null;
        }
        Bitti(s3, kucukLiftUpVurgu);

        // 4) bolts back in
        boltRemover.geriTakmaAcik = true;
        matkapVurgu?.GorevBasladi();
        while (boltRemover.GetKacVidaSokuldu() > 0)
        {
            s4.gorevYazisi.text = "Vidaları geri tak.  " + (13 - boltRemover.GetKacVidaSokuldu()) + "/13";
            yield return null;
        }
        s4.gorevYazisi.text = "Vidaları geri tak.  13/13";
        Bitti(s4, matkapVurgu);

        // 5) HV sockets back on
        soketVurgu?.GorevBasladi();
        while (!TumSoketlerBagli()) yield return null;
        Bitti(s5, soketVurgu);

        yield return new WaitForSeconds(1f);
        foreach (var s in new[] { s1, s2, s3, s4, s5 }) s.gameObject.SetActive(false);
        panelUI.baslikText.text = "TEBRİKLER!\nBatarya Değişimini Tamamladın";
    }

    private void EskiBataryayiPaleteAl()
    {
        if (!eskiBataryaAlinabilir || eskiBataryaPaletteMi) return;

        // stop it following the lift plate, then set it down on the pallet
        if (bataryaSokTak != null) bataryaSokTak.enabled = false;
        var tutamakCol = eskiBataryaTutamagi.colliders[0];
        // the handle box is padded 2 cm below the case; sit the case itself on the pallet
        Vector3 altMerkez = new Vector3(tutamakCol.bounds.center.x, tutamakCol.bounds.min.y + 0.02f, tutamakCol.bounds.center.z);
        eskiBatarya.SetParent(null, true);
        eskiBatarya.position += eskiBataryaPaleti.position - altMerkez;
        eskiBataryaTutamagi.colliders.ForEach(c => c.enabled = false);
        eskiBataryaPaletteMi = true;
    }

    private void YeniBataryayiMonteEt()
    {
        yeniBataryaTakildiMi = true;
        if (yeniBatarya.isSelected)
            yeniBatarya.interactionManager.SelectExit(yeniBatarya.firstInteractorSelecting, yeniBatarya);
        liftYuvasi.socketActive = false;
        yeniBatarya.enabled = false;
        var t = yeniBatarya.transform;
        t.SetParent(aracGovdesi, true);
        t.localPosition = montajYerel;
        t.localRotation = montajYerelDonus;
        if (kucukLift != null) kucukLift.HareketiDurdur();
    }

    private bool TumSoketlerBagli() =>
        soketler.conn1Connected.activeSelf && soketler.conn2Connected.activeSelf && soketler.conn3Connected.activeSelf &&
        soketler.conn4Connected.activeSelf && soketler.conn5Connected.activeSelf;
}
