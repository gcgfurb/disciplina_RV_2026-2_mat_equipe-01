using Unity.Netcode;
using UnityEngine;

public enum RaycastWeaponType
{
    Bullet,
    Ray
}

[CreateAssetMenu(fileName = "RaycastWeapon", menuName = "Scriptable Objects/Weapon/RaycastWeapon")]
public class RaycastWeapon : Weapon
{
    [Space]
    public float range = 1000.0f;
    public Color color = Color.white;
    public float tracerTime = 0.1f;
    public RaycastWeaponType raycastWeaponType = RaycastWeaponType.Bullet;

    override public void TryShoot(AsteroidObject target)
    {
        if (PlayerStats.instance.currentCooldown > 0.0f) return;
        PlayerStats.instance.currentCooldown = cooldown;

        Transform cam = GameManager.instance.mainCamera.transform;
        int weaponIndex = System.Array.IndexOf(GameManager.instance.weapons, this);

        // Feedback local pro atirador
        PlayerStats.instance.shipWeapon.ShootTrace(target.transform.position, color, tracerTime);

        // A lógica inteira do tiro acontece no host/server
        ShipLauncher.instance.FireRaycastServerRpc(weaponIndex, cam.position, cam.forward, NetworkManager.Singleton.LocalClientId);
    }
}