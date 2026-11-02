using UnityEngine;

public class ShipWeapon : MonoBehaviour
{
    public GameObject weaponTrace;
    [Space]

    public Transform barrel;

    public void ShootTrace(Vector3 endPosition, Color color, float time)
    {
        GameObject newGameObject = Instantiate(weaponTrace, barrel.position, Quaternion.identity, transform);
        LineRenderer newLineRenderer = newGameObject.GetComponent<LineRenderer>();
        WeaponTrace newWeaponTrace = newGameObject.GetComponent<WeaponTrace>();

        newLineRenderer.startColor = color;
        newLineRenderer.endColor = color;
        newLineRenderer.SetPosition(1, endPosition - barrel.position);

        newWeaponTrace.life = time;
    }
}
