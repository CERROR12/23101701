using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class VRGun : MonoBehaviour
{
    [Header("발사 설정")]
    public GameObject bulletPrefab;
    public Transform firePoint;

    [Header("컨트롤러 진동")]
    public float hapticIntensity = 0.5f;
    public float hapticDuration = 0.1f;

    private XRGrabInteractable grabInteractable;

    void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
    }

    void Update()
    {
        // 총을 손에 들고 있을 때 G키를 누르면 발사
        if (grabInteractable != null && grabInteractable.isSelected)
        {
            if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
            {
                Shoot();
            }
        }
    }

    public void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return;

        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        TriggerHaptic();
    }

    private void TriggerHaptic()
    {
        if (grabInteractable != null && grabInteractable.isSelected)
        {
            var interactor = grabInteractable.firstInteractorSelecting as UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInputInteractor;
            if (interactor != null)
            {
                interactor.SendHapticImpulse(hapticIntensity, hapticDuration);
            }
        }
    }
}