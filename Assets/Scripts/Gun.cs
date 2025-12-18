using UnityEngine;
using UnityEngine.VFX;

public class Gun : MonoBehaviour
{
    public float damage = 10f;
    public float range = 100f;
    public float offsetScale = 0.1f;
    private float recoilTime = .6f;
    private bool canShoot = true;

    public Camera fpsCam;
    public VisualEffect muzzleFlash;
    public GameObject impactEffect;
    public Animator animator;
    public TrailRenderer trail;
    void Update()
    {
        if (Input.GetButtonDown("Fire1") && canShoot)
        {
            canShoot = false;
            Shoot();
        }
        if (recoilTime > 0 && !canShoot)
        {
            recoilTime -= Time.deltaTime;
        }
        else
        {
            canShoot = true;
            recoilTime = .6f;
        }

    }

    void Shoot()
    {
        muzzleFlash.Play();
        Instantiate(trail, fpsCam.transform.position, fpsCam.transform.rotation);
        animator.SetTrigger("HasShoot");
        
        AudioManager.instance.PlayWeaponShot();

        RaycastHit hit;
        if(Physics.Raycast(fpsCam.transform.position, fpsCam.transform.forward, out hit, range))
        {
            
            if(hit.transform.TryGetComponent<Target>(out Target target))
            {
                target.TakeDamage(damage);
                AudioManager.instance.PlayHitmarker();
            }
            else if(hit.transform.TryGetComponent<FlyingTarget>(out FlyingTarget flyingTarget))
            {
                flyingTarget.TakeDamage(damage);
                AudioManager.instance.PlayHitmarker();
            }
            Vector3 normal = hit.normal;
            Vector3 offset = new Vector3(normal.x * offsetScale, normal.y * offsetScale, normal.z * offsetScale);
            GameObject impactGo = Instantiate(impactEffect, hit.point + offset, Quaternion.LookRotation(hit.normal));
            Destroy(impactGo, 2f);
        }
    }
}
