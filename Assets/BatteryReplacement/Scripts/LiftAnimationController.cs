using UnityEngine;

public class LiftAnimationController : MonoBehaviour
{
    private Animator animator;
    [SerializeField] private AudioSource lift_ses;
    [SerializeField] private BataryaSokTak bataryaSokTak;
    [SerializeField] private LiftTemasKontrol temasKontrol;

    private float animasyon_konumu = 0f;

  
    private int hareket_yonu = 0;

    private const float lift_yukselme_suresi = 7.267f;

    public bool kucukLiftEnYukardaMi = false;

    [Header("Kodla Yükselme (animasyon modeli yoksa)")]
    [SerializeField] private Transform tabla;
    [SerializeField] private Transform makaslar;
    [SerializeField] private BoxCollider liftCollider;
    [SerializeField] private float yukselmeMesafesi = 0.45f;
    [SerializeField] private float makasYuksekligi = 1f;

    private Vector3 tablaBaslangic, colliderBaslangic, makasBaslangic;

    void Start()
    {
        animator = GetComponent<Animator>();

        animator.Play("LiftUp", 0, 0f);
        animator.Update(0);

        animator.speed = 0;

        if (tabla != null) tablaBaslangic = tabla.localPosition;
        if (liftCollider != null) colliderBaslangic = liftCollider.center;
        if (makaslar != null) makasBaslangic = makaslar.localScale;
        TablayiGuncelle();
    }

    // Moves the plate, its "Lift" collider and stretches the scissor arms by world-up distance.
    private void TablayiGuncelle()
    {
        float d = animasyon_konumu * yukselmeMesafesi;

        if (tabla != null)
            tabla.localPosition = tablaBaslangic + tabla.parent.InverseTransformVector(Vector3.up * d);

        if (liftCollider != null)
            liftCollider.center = colliderBaslangic + liftCollider.transform.InverseTransformVector(Vector3.up * d);

        if (makaslar != null)
            makaslar.localScale = new Vector3(makasBaslangic.x, makasBaslangic.y * (1f + d / makasYuksekligi), makasBaslangic.z);
    }

    void Update()
    {
        if (hareket_yonu == 0)
            return;

        animasyon_konumu += (hareket_yonu * Time.deltaTime) / lift_yukselme_suresi;

        animasyon_konumu = Mathf.Clamp01(animasyon_konumu);

        animator.Play("LiftUp", 0, animasyon_konumu);
        animator.Update(0);
        TablayiGuncelle();

        if (animasyon_konumu <= 0f)
        {
            hareket_yonu = 0;

            if (lift_ses != null && lift_ses.isPlaying)
            {
                lift_ses.Stop();
            }
        }

        if (animasyon_konumu >= 1f)
        {
            hareket_yonu = 0;

            if (lift_ses != null && lift_ses.isPlaying)
            {
                lift_ses.Stop();
            }
        }
    }

    public void ButtonUpPressed()
    {
        if (temasKontrol != null &&
            temasKontrol.Bataryaya_temas_ediyormu &&
            !bataryaSokTak.BataryaLiftteMi)
        {
            Debug.Log("Lift en üst noktada yukarı cıkamaz");
            kucukLiftEnYukardaMi = true;
            return;
        }

        hareket_yonu = 1;
        if (lift_ses != null && !lift_ses.isPlaying)
        {
            lift_ses.Play();
        }
    }

    public void ButtonUpReleased()
    {
        hareket_yonu = 0;

        if (lift_ses != null && lift_ses.isPlaying)
        {
            lift_ses.Stop();
        }
    }

    public void ButtonDownPressed()
    {
        hareket_yonu = -1;
        if (lift_ses != null && !lift_ses.isPlaying)
        {
            lift_ses.Play();
        }
            
    }

    public void ButtonDownReleased()
    {
        hareket_yonu = 0;
        
        if (lift_ses != null && lift_ses.isPlaying)
        {
            lift_ses.Stop();
        }
    }

    public void HareketiDurdur()
    {
        hareket_yonu = 0;

        if (lift_ses != null && lift_ses.isPlaying)
        {
            lift_ses.Stop();
        }
    }

    public bool BataryaAlınıpAşağıyaIndiMi()
    {
        if (animasyon_konumu == 0f && temasKontrol.Bataryaya_temas_ediyormu)
        {
            return true;
        }
        return false;
    }
}