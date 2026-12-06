using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ShipStats : NetworkBehaviour
{
    public static ShipStats instance;
    public Transform asteroidTarget;
    public TextMesh healthText;
    private bool isReturningToMenu = false;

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
        if(IsServer || ConnectionManager.Instance.isSinglePlayer)
            health.Value = maxHealth.Value;
    }

    public void Damage(float damage)
    {
        health.Value -= damage;
    }

    private void Update()
    {
        if (isReturningToMenu) return;

        if (IsServer || ConnectionManager.Instance.isSinglePlayer)
            if (health.Value <= 0.0f)
                dead.Value = true;

        if (!dead.Value)
        {
            healthText.text = Mathf.CeilToInt(health.Value).ToString();
        }
        else
        {
            healthText.text = "Dead";
            isReturningToMenu = true;

            // Go back to menu
            Destroy(ConfigController.Instance.gameObject);
            ConnectionManager.Instance.SceneManager.LoadScene("Menu", LoadSceneMode.Single);
            ConnectionManager.Instance.ShutdownConnection();
        }
    }
}
