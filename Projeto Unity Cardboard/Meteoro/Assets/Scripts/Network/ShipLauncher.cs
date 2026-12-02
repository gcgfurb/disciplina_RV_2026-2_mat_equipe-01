using Unity.Netcode;
using UnityEngine;

public class ShipLauncher : NetworkBehaviour
{
    // As armas chamam os métodos disso aqui para poderem atirar
    public static ShipLauncher instance;

    private void Awake()
    {
        instance = this;
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void FireProjectileServerRpc(int weaponIndex, Vector3 spawnPosition, Vector3 direction, NetworkObjectReference targetRef)
    {
        if (weaponIndex < 0 || weaponIndex >= GameManager.instance.weapons.Length) return;
        if (!targetRef.TryGet(out NetworkObject targetObject)) return;

        AsteroidObject target = targetObject.GetComponent<AsteroidObject>();
        if (target == null) return;

        ProjectileWeapon weapon = GameManager.instance.weapons[weaponIndex] as ProjectileWeapon;
        if (weapon == null) return;

        GameObject spawnedGameObject = Instantiate(weapon.projectile, spawnPosition, Quaternion.identity);
        spawnedGameObject.GetComponent<NetworkObject>().Spawn();

        Projectile spawnedProjectile = spawnedGameObject.GetComponent<Projectile>();
        spawnedProjectile.Setup(weapon, direction, target);
    }

    public void FireProjectileSingleplayer(int weaponIndex, Vector3 spawnPosition, Vector3 direction, NetworkObjectReference targetRef)
    {
        if (weaponIndex < 0 || weaponIndex >= GameManager.instance.weapons.Length) return;
        if (!targetRef.TryGet(out NetworkObject targetObject)) return;

        AsteroidObject target = targetObject.GetComponent<AsteroidObject>();
        if (target == null) return;

        ProjectileWeapon weapon = GameManager.instance.weapons[weaponIndex] as ProjectileWeapon;
        if (weapon == null) return;

        GameObject spawnedGameObject = Instantiate(weapon.projectile, spawnPosition, Quaternion.identity);
        spawnedGameObject.GetComponent<NetworkObject>().Spawn();

        Projectile spawnedProjectile = spawnedGameObject.GetComponent<Projectile>();
        spawnedProjectile.Setup(weapon, direction, target);
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void FireRaycastServerRpc(int weaponIndex, Vector3 origin, Vector3 direction, ulong shooterClientId)
    {
        if (weaponIndex < 0 || weaponIndex >= GameManager.instance.weapons.Length) return;

        RaycastWeapon weapon = GameManager.instance.weapons[weaponIndex] as RaycastWeapon;
        if (weapon == null) return;

        Vector3 normalizedDirection = direction.normalized;
        Vector3 endPoint = origin + normalizedDirection * weapon.range;

        if (Physics.Raycast(origin, normalizedDirection, out RaycastHit hit, weapon.range))
        {
            endPoint = hit.point;

            if (hit.collider.CompareTag("Asteroid"))
            {
                AsteroidObject asteroid = hit.collider.GetComponent<AsteroidObject>();
                asteroid?.Damage(weapon.damage);
            }
        }

        ShowRaycastTraceClientRpc(endPoint, weapon.color, weapon.tracerTime, shooterClientId);
    }

    public void FireRaycastSingleplayer(int weaponIndex, Vector3 origin, Vector3 direction)
    {
        if (weaponIndex < 0 || weaponIndex >= GameManager.instance.weapons.Length) return;

        RaycastWeapon weapon = GameManager.instance.weapons[weaponIndex] as RaycastWeapon;
        if (weapon == null) return;

        Vector3 normalizedDirection = direction.normalized;
        Vector3 endPoint = origin + normalizedDirection * weapon.range;

        if (Physics.Raycast(origin, normalizedDirection, out RaycastHit hit, weapon.range))
        {
            endPoint = hit.point;

            if (hit.collider.CompareTag("Asteroid"))
            {
                AsteroidObject asteroid = hit.collider.GetComponent<AsteroidObject>();
                asteroid?.Damage(weapon.damage);
            }
        }

        PlayerStats.instance.shipWeapon.ShootTrace(endPoint, weapon.color, weapon.tracerTime);
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void ShowRaycastTraceClientRpc(Vector3 endPoint, Color color, float tracerTime, ulong shooterClientId)
    {
        // Pra não renderizar duas vezes o tiro para o atirador, precisa checar o Id do cliente,
        // Já que isso roda tanto no(s) cliente(s) quanto no host.
        if (NetworkManager.Singleton.LocalClientId == shooterClientId) return;

        PlayerStats.instance.shipWeapon.ShootTrace(endPoint, color, tracerTime);
    }
}