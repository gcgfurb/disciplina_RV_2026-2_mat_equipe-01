using Unity.Netcode;
using UnityEngine;

public class ShipStats : NetworkBehaviour
{
    public static ShipStats instance;
    public Transform asteroidTarget;
    public TextMesh healthText;

    public readonly NetworkVariable<float> maxHealth = new NetworkVariable<float>(
        10.0f,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    public readonly NetworkVariable<float> health = new NetworkVariable<float>(
        10.0f,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    public readonly NetworkVariable<bool> dead = new NetworkVariable<bool>(
        false,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    private void Awake()
    {
        instance = this;
    }

    public override void OnNetworkSpawn()
    {
        if(IsServer || ConnectionManager.instance.isSinglePlayer)
            health.Value = maxHealth.Value;
    }

    public void Damage(float damage)
    {
        health.Value -= damage;
    }

    private void Update()
    {
        if (IsServer || ConnectionManager.instance.isSinglePlayer)
            if (health.Value <= 0.0f)
                dead.Value = true;

        if (!dead.Value) healthText.text = "Health: " + Mathf.CeilToInt(health.Value).ToString();
        else healthText.text = "Dead";
    }
}
