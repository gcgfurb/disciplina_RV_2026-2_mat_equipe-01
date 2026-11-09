using UnityEngine;
using Google.XR.Cardboard;

public class VRInputController : MonoBehaviour
{
    [Header("Configurações da Câmara e Visão")]
    [Tooltip("Arraste a Main Camera (se deixado em branco, usa a Camera.main)")]
    public Camera vrCamera;

    [Header("Configurações do Joystick (Shinecon)")]
    [Tooltip("Velocidade de rotação da câmara ao usar o analógico")]
    public float velocidadeRotacao = 100f;

    [Header("Configurações de Interação (Raycast)")]
    [Tooltip("Distância máxima que o raio de interação consegue alcançar no jogo")]
    public float distanciaInteracao = 10f;
    [Tooltip("LayerMask para filtrar o que pode ser interagido no jogo")]
    public LayerMask camadaInteracao;

    private float rotacaoAtualY = 0f;

    void Start()
    {
        if (vrCamera == null)
        {
            vrCamera = Camera.main;
        }

        if (vrCamera != null)
        {
            rotacaoAtualY = vrCamera.transform.eulerAngles.y;
        }
    }

    void Update()
    {
        MoverCameraComJoystick();
        VerificarAcaoJogabilidade();
    }

    /// <summary>
    /// Roda a câmara horizontalmente usando o analógico do controle Bluetooth da Shinecon.
    /// </summary>
    private void MoverCameraComJoystick()
    {
        if (vrCamera == null) return;

        float inputHorizontal = Input.GetAxis("Horizontal");

        if (Mathf.Abs(inputHorizontal) > 0.1f)
        {
            rotacaoAtualY += inputHorizontal * velocidadeRotacao * Time.deltaTime;
            vrCamera.transform.rotation = Quaternion.Euler(vrCamera.transform.eulerAngles.x, rotacaoAtualY, 0f);
        }
    }

    /// <summary>
    /// Dispara um raio a partir do centro da visão para interagir com objetos ou botões 3D no jogo.
    /// </summary>
    private void VerificarAcaoJogabilidade()
    {
        if (vrCamera == null) return;

        // Verifica se o jogador acionou o gatilho, toque ou botão do controle
        bool acaoConfirmada = Api.IsTriggerPressed ||
                              (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began) ||
                              Input.GetKeyDown(KeyCode.Return) ||
                              Input.GetKeyDown(KeyCode.Space) ||
                              Input.GetKeyDown(KeyCode.JoystickButton0) ||
                              Input.GetKeyDown(KeyCode.JoystickButton1);

        if (acaoConfirmada)
        {
            // Cria um raio a partir do centro exato da câmara para a frente
            Ray ray = new Ray(vrCamera.transform.position, vrCamera.transform.forward);
            RaycastHit hit;

            // Dispara o raio no mundo 3D
            if (Physics.Raycast(ray, out hit, distanciaInteracao, camadaInteracao))
            {
                // Exemplo: se o objeto atingido tiver um script de interação, podemos chamá-lo aqui
                // Ex: hit.collider.SendMessage("OnVRInteracted", SendMessageOptions.DontRequireReceiver);

                Debug.Log("Interagiu com o objeto: " + hit.collider.name);
            }
        }
    }
}