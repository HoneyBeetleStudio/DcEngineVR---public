using System.Collections;
using TMPro;
using UnityEngine;

public class GorevPaneliUI : MonoBehaviour
{
    public GameObject gorevSatiriPrefab;
    public Transform panel;
    public TextMeshProUGUI baslikText;

    private ChestTrigger chestTrigger;
    private GloveWear gloveTrigger;
    private FeetTrigger feetTrigger;
    private LiftMovement liftMovement;
    private LiftTemasKontrol kucukLiftTemas;
    private SoketTakmaCıkartma soketTakmaCıkartma;
    private BoltRemover boltRemover;
    private LiftAnimationController kucukLiftMovement;
    private FLIRController fLIRController;
    private UIBataryaVeriGirisi uiBataryaVeriGirisi;
    private LiftYuvasi liftYuvası;

    [SerializeField] private NesneGorevVurgulama onluk;
    [SerializeField] private NesneGorevVurgulama eldiven;
    [SerializeField] private NesneGorevVurgulama ayakkabi;
    [SerializeField] private NesneGorevVurgulama büyükLiftUpBtn;
    [SerializeField] private NesneGorevVurgulama kucukLift;
    [SerializeField] private GameObject kucukLiftHolder;
    [SerializeField] private NesneGorevVurgulama kucukLiftUpBtn;
    [SerializeField] private NesneGorevVurgulama kucukLiftDownBtn;
    [SerializeField] private NesneGorevVurgulama soketler;
    [SerializeField] private NesneGorevVurgulama matkap;
    [SerializeField] private NesneGorevVurgulama termalKamera;
    [SerializeField] private NesneGorevVurgulama[] vidalar;

    void Start()
    {
        chestTrigger = FindAnyObjectByType<ChestTrigger>(FindObjectsInactive.Include);
        gloveTrigger = FindAnyObjectByType<GloveWear>(FindObjectsInactive.Include);
        feetTrigger = FindAnyObjectByType<FeetTrigger>(FindObjectsInactive.Include);
        liftMovement = FindAnyObjectByType<LiftMovement>(FindObjectsInactive.Include);
        kucukLiftMovement = FindAnyObjectByType<LiftAnimationController>(FindObjectsInactive.Include);
        liftYuvası = FindAnyObjectByType<LiftYuvasi>(FindObjectsInactive.Include);
        kucukLiftTemas = FindAnyObjectByType<LiftTemasKontrol>(FindObjectsInactive.Include);
        soketTakmaCıkartma = FindAnyObjectByType<SoketTakmaCıkartma>(FindObjectsInactive.Include);
        boltRemover = FindAnyObjectByType<BoltRemover>(FindObjectsInactive.Include);
        fLIRController = FindAnyObjectByType<FLIRController>(FindObjectsInactive.Include);
        uiBataryaVeriGirisi = FindAnyObjectByType<UIBataryaVeriGirisi>(FindObjectsInactive.Include);

        kucukLiftHolder.SetActive(false);

        StartCoroutine(SetGorevGiysiGiy());
        
        //StartCoroutine(SetGorevSoketleriVeVidalariCikartBataryayiIndir());

        /* GÖREV SIRASI
        SetGorevGiysiGiy();
        SetGorevAracıYukarıKaldır();
        SetGorevKucukLiftiGetirYukarıKaldır();
        SetGorevSoketleriVeVidalariCikartBataryayiIndir();
        SetGorevSicaklikKontolEtVerileriGir();
        */
    }

    IEnumerator SetGorevGiysiGiy()
    {
        baslikText.text = "Koruyucu Giysileri Giy";
        GameObject yeniPrefebOnluk = Instantiate(gorevSatiriPrefab, panel);
        GorevSatiriRowUI satirKoduOnluk = yeniPrefebOnluk.GetComponent<GorevSatiriRowUI>();
        satirKoduOnluk.gorevYazisi.text = "Önlük Giy.";
        satirKoduOnluk.toggleTamamlandiMi.isOn = false;
        GameObject yeniPrefebEldiven = Instantiate(gorevSatiriPrefab, panel);
        GorevSatiriRowUI satirKoduEldiven = yeniPrefebEldiven.GetComponent<GorevSatiriRowUI>();
        satirKoduEldiven.gorevYazisi.text = "Eldivenleri Giy.";
        satirKoduEldiven.toggleTamamlandiMi.isOn = false;
        GameObject yeniPrefebAyakkabi = Instantiate(gorevSatiriPrefab, panel);
        GorevSatiriRowUI satirKoduAyakkabi = yeniPrefebAyakkabi.GetComponent<GorevSatiriRowUI>();
        satirKoduAyakkabi.gorevYazisi.text = "Ayakkabıları Giy.";
        satirKoduAyakkabi.toggleTamamlandiMi.isOn = false;
        
        onluk.GorevBasladi();
        eldiven.GorevBasladi();
        ayakkabi.GorevBasladi();
        while (!chestTrigger.giysiGiyildiMi || !gloveTrigger.eldivenGiyildiMi || !feetTrigger.ayakkabiGiyildiMi)
        {
            if (chestTrigger.giysiGiyildiMi)
            {
                satirKoduOnluk.toggleTamamlandiMi.isOn = true;
                onluk.GorevBitti();
            }
            if (gloveTrigger.eldivenGiyildiMi)
            {
                satirKoduEldiven.toggleTamamlandiMi.isOn = true;
                eldiven.GorevBitti();
            }
            if (feetTrigger.ayakkabiGiyildiMi)
            {
                satirKoduAyakkabi.toggleTamamlandiMi.isOn = true;
                ayakkabi.GorevBitti();
            }
            yield return null;
        }
        satirKoduOnluk.toggleTamamlandiMi.isOn = true;
        satirKoduEldiven.toggleTamamlandiMi.isOn = true;
        satirKoduAyakkabi.toggleTamamlandiMi.isOn = true;
        ayakkabi.GorevBitti();
        eldiven.GorevBitti();
        onluk.GorevBitti();
        
        yeniPrefebOnluk.SetActive(false);
        yeniPrefebAyakkabi.SetActive(false);
        yeniPrefebEldiven.SetActive(false);

        StartCoroutine(SetGorevAracıYukarıKaldır());
    }

    IEnumerator SetGorevAracıYukarıKaldır()
    {
        baslikText.text = "Aracı Yukarı Kaldır";
        GameObject yeniPrefebAracKaldırma = Instantiate(gorevSatiriPrefab, panel);
        GorevSatiriRowUI satirKoduAracKaldırma = yeniPrefebAracKaldırma.GetComponent<GorevSatiriRowUI>();
        satirKoduAracKaldırma.gorevYazisi.text = "Aracı, tuşları kullanarak yukarı kaldır.";
        satirKoduAracKaldırma.toggleTamamlandiMi.isOn = false;

        büyükLiftUpBtn.GorevBasladi();
        while (!liftMovement.liftEnYukardaMi)
        {
            if (liftMovement.liftEnYukardaMi)
            {
                satirKoduAracKaldırma.toggleTamamlandiMi.isOn = true;
            }
            yield return null;
        }
        satirKoduAracKaldırma.toggleTamamlandiMi.isOn = true;
        büyükLiftUpBtn.GorevBitti();

        yeniPrefebAracKaldırma.SetActive(false);

        StartCoroutine(SetGorevKucukLiftiGetirYukarıKaldır());
    }

    IEnumerator SetGorevKucukLiftiGetirYukarıKaldır()
    {
        baslikText.text = "Lifti Ayarla";
        GameObject yeniPrefebLiftiGetir = Instantiate(gorevSatiriPrefab, panel);
        GorevSatiriRowUI satirKoduLiftiGetir = yeniPrefebLiftiGetir.GetComponent<GorevSatiriRowUI>();
        satirKoduLiftiGetir.gorevYazisi.text = "Lifti bataryanın altına getir.";
        satirKoduLiftiGetir.toggleTamamlandiMi.isOn = false;
        GameObject yeniPrefebLiftiKaldir = Instantiate(gorevSatiriPrefab, panel);
        GorevSatiriRowUI satirKoduLiftiKaldir = yeniPrefebLiftiKaldir.GetComponent<GorevSatiriRowUI>();
        satirKoduLiftiKaldir.gorevYazisi.text = "Lifti yukarı kaldır.";
        satirKoduLiftiKaldir.toggleTamamlandiMi.isOn = false;

        kucukLift.GorevBasladi();
        kucukLiftHolder.SetActive(true);
        while (!liftYuvası.liftAlandaMi)
        {
            if (liftYuvası.liftAlandaMi)
            {
                satirKoduLiftiGetir.toggleTamamlandiMi.isOn = true;
            }
            yield return null;
        }
        satirKoduLiftiGetir.toggleTamamlandiMi.isOn = true;
        kucukLift.GorevBitti();

        kucukLiftUpBtn.GorevBasladi();
        while (!kucukLiftTemas.Bataryaya_temas_ediyormu) 
        {
            if (kucukLiftTemas.Bataryaya_temas_ediyormu)
            {
                satirKoduLiftiKaldir.toggleTamamlandiMi.isOn = true;
            }
            yield return null;
        }
        kucukLiftUpBtn.GorevBitti();
        satirKoduLiftiKaldir.toggleTamamlandiMi.isOn = true;

        yeniPrefebLiftiGetir.SetActive(false);
        yeniPrefebLiftiKaldir.SetActive(false);

        StartCoroutine(SetGorevSoketleriVeVidalariCikartBataryayiIndir());
    }

    IEnumerator SetGorevSoketleriVeVidalariCikartBataryayiIndir()
    {
        baslikText.text = "Bataryayı Sök ve İndir";
        GameObject yeniPrefebSoketleriCikart = Instantiate(gorevSatiriPrefab, panel);
        GorevSatiriRowUI satirKoduSoketleriCikart = yeniPrefebSoketleriCikart.GetComponent<GorevSatiriRowUI>();
        satirKoduSoketleriCikart.gorevYazisi.text = "Bataryanın önünde bulunan soketleri çıkart.";
        satirKoduSoketleriCikart.toggleTamamlandiMi.isOn = false;
        GameObject yeniPrefebMatkapiAl = Instantiate(gorevSatiriPrefab, panel);
        GorevSatiriRowUI satirKoduMatkapiAl = yeniPrefebMatkapiAl.GetComponent<GorevSatiriRowUI>();
        satirKoduMatkapiAl.gorevYazisi.text = "Matkapı eline al.";
        satirKoduMatkapiAl.toggleTamamlandiMi.isOn = false;
        GameObject yeniPrefebVidalariCikart = Instantiate(gorevSatiriPrefab, panel);
        GorevSatiriRowUI satirKoduVidalariCikart = yeniPrefebVidalariCikart.GetComponent<GorevSatiriRowUI>();
        satirKoduVidalariCikart.gorevYazisi.text = "Bataryanın etrafında bulunan vidaları sök.  0/13";
        satirKoduVidalariCikart.toggleTamamlandiMi.isOn = false;
        GameObject yeniPrefebBataryayiIndir = Instantiate(gorevSatiriPrefab, panel);
        GorevSatiriRowUI satirKoduBataryayiIndir = yeniPrefebBataryayiIndir.GetComponent<GorevSatiriRowUI>();
        satirKoduBataryayiIndir.gorevYazisi.text = "Lifti indirerek bataryayı aşağıya indir.";
        satirKoduBataryayiIndir.toggleTamamlandiMi.isOn = false;

        soketler.GorevBasladi(); matkap.GorevBasladi();
        foreach(NesneGorevVurgulama vida in vidalar)
        {
            vida.GorevBasladi();
        }
        while (!soketTakmaCıkartma.TumSoketlerSokulduMu || !boltRemover.matkapTutulduMu || !boltRemover.VidalarinHepsiSokulduMu())
        {
            if (soketTakmaCıkartma.TumSoketlerSokulduMu)
            {
                satirKoduSoketleriCikart.toggleTamamlandiMi.isOn = true;
                soketler.GorevBitti();
            }
            if (boltRemover.matkapTutulduMu)
            {
                satirKoduMatkapiAl.toggleTamamlandiMi.isOn = true;
                matkap.GorevBitti();
            }
            satirKoduVidalariCikart.gorevYazisi.text = "Bataryanın etrafında bulunan vidaları sök.  " + boltRemover.GetKacVidaSokuldu() + "/13";
            if (boltRemover.VidalarinHepsiSokulduMu())
            {
                satirKoduVidalariCikart.toggleTamamlandiMi.isOn = true;
                foreach (NesneGorevVurgulama vida in vidalar)
                {
                    vida.GorevBitti();
                }
            }
            yield return null;
        }
        soketler.GorevBitti(); matkap.GorevBitti();
        foreach (NesneGorevVurgulama vida in vidalar)
        {
            vida.GorevBitti();
        }
        satirKoduSoketleriCikart.toggleTamamlandiMi.isOn = true;
        satirKoduMatkapiAl.toggleTamamlandiMi.isOn = true;
        satirKoduVidalariCikart.toggleTamamlandiMi.isOn = true;

        kucukLiftDownBtn.GorevBasladi();
        while (!kucukLiftMovement.BataryaAlınıpAşağıyaIndiMi())
        {
            if (kucukLiftMovement.BataryaAlınıpAşağıyaIndiMi())
            {
                satirKoduBataryayiIndir.toggleTamamlandiMi.isOn = true;
            }
            yield return null;
        }
        satirKoduBataryayiIndir.toggleTamamlandiMi.isOn = true;
        kucukLiftDownBtn.GorevBitti();

        yeniPrefebSoketleriCikart.SetActive(false);
        yeniPrefebMatkapiAl.SetActive(false);
        yeniPrefebVidalariCikart.SetActive(false);
        yeniPrefebBataryayiIndir.SetActive(false);

        StartCoroutine(SetGorevSicaklikKontolEtVerileriGir());
    }

    IEnumerator SetGorevSicaklikKontolEtVerileriGir()
    {
        baslikText.text = "Verileri Not Al";
        GameObject yeniPrefebTermaliAl = Instantiate(gorevSatiriPrefab, panel);
        GorevSatiriRowUI satirKoduTermaliAl = yeniPrefebTermaliAl.GetComponent<GorevSatiriRowUI>();
        satirKoduTermaliAl.gorevYazisi.text = "Termal kamerayı eline al.";
        satirKoduTermaliAl.toggleTamamlandiMi.isOn = false;
        GameObject yeniPrefebGun2Gec = Instantiate(gorevSatiriPrefab, panel);
        GorevSatiriRowUI satirKoduGun2Gec = yeniPrefebGun2Gec.GetComponent<GorevSatiriRowUI>();
        satirKoduGun2Gec.gorevYazisi.text = "Gün 1'in verilerini kaydet ve Gün 2'ye geç.";
        satirKoduGun2Gec.toggleTamamlandiMi.isOn = false;
        GameObject yeniPrefebGun3Gec = Instantiate(gorevSatiriPrefab, panel);
        GorevSatiriRowUI satirKoduGun3Gec = yeniPrefebGun3Gec.GetComponent<GorevSatiriRowUI>();
        satirKoduGun3Gec.gorevYazisi.text = "Gün 2'nin verilerini kaydet ve Gün 3'e geç.";
        satirKoduGun3Gec.toggleTamamlandiMi.isOn = false;
        GameObject yeniPrefebSonucaGec = Instantiate(gorevSatiriPrefab, panel);
        GorevSatiriRowUI satirKoduSonucaGec = yeniPrefebSonucaGec.GetComponent<GorevSatiriRowUI>();
        satirKoduSonucaGec.gorevYazisi.text = "Gün 3'ün verilerini kaydet ve sonuçlarını gör.";
        satirKoduSonucaGec.toggleTamamlandiMi.isOn = false;

        termalKamera.GorevBasladi(); 
        while (!fLIRController.termalTutulduMu || !uiBataryaVeriGirisi.gun2GecildiMi || !uiBataryaVeriGirisi.gun3GecildiMi || !uiBataryaVeriGirisi.sonucGecildiMi)
        {
            if (fLIRController.termalTutulduMu)
            {
                satirKoduTermaliAl.toggleTamamlandiMi.isOn = true;
                termalKamera.GorevBitti();
            }
            if (uiBataryaVeriGirisi.gun2GecildiMi)
            {
                satirKoduGun2Gec.toggleTamamlandiMi.isOn = true;
            }
            if (uiBataryaVeriGirisi.gun3GecildiMi)
            {
                satirKoduGun3Gec.toggleTamamlandiMi.isOn = true;
            }
            if (uiBataryaVeriGirisi.sonucGecildiMi)
            {
                satirKoduSonucaGec.toggleTamamlandiMi.isOn = true;
            }
            yield return null;
        }
        satirKoduTermaliAl.toggleTamamlandiMi.isOn = true;
        satirKoduGun2Gec.toggleTamamlandiMi.isOn = true;
        satirKoduGun3Gec.toggleTamamlandiMi.isOn = true;
        satirKoduSonucaGec.toggleTamamlandiMi.isOn = true;
        termalKamera.GorevBitti();

        yeniPrefebTermaliAl.SetActive(false);
        yeniPrefebGun2Gec.SetActive(false);
        yeniPrefebGun3Gec.SetActive(false);
        yeniPrefebSonucaGec.SetActive(false);

        baslikText.text = "TEBRİKLER!\nEğiticiyi Bitirdin";
    }
}
