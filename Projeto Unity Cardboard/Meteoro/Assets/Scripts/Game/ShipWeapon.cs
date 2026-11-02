using UnityEngine;

public class ShipWeapon : MonoBehaviour
{
    public GameObject weaponTrace;
    public Transform weaponTraceGroup;
    [Space]

    public float rotationSpeed = 1.0f;
    public Transform barrel;

    public void ShootTrace(Vector3 endPosition, Color color, float time)
    {
        GameObject newGameObject = Instantiate(weaponTrace, barrel.position, Quaternion.identity, weaponTraceGroup);
        LineRenderer newLineRenderer = newGameObject.GetComponent<LineRenderer>();
        WeaponTrace newWeaponTrace = newGameObject.GetComponent<WeaponTrace>();

        newLineRenderer.startColor = color;
        newLineRenderer.endColor = color;
        newLineRenderer.SetPosition(1, endPosition - barrel.position);

        newWeaponTrace.life = time;
    }

    private void Update()
    {
        Vector3 direction = (CustomCardboardReticlePointer.instance.GetPointerPosition() - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotationSpeed);
    }
}
