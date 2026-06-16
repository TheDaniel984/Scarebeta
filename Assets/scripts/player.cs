using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class player : MonoBehaviour
{
    public GameObject prefabPistolaB;
    public Transform canoP;
    public new Transform camera;
    public Rigidbody body;
    public float Velocidade = 15;
    public Vector2 movimentacao;
    public Vector2 olhar;
    private float SenseMouse = 25f;

    float rotacaoVertical = 0f;

    private void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        Vector3 movimentacaofix = new Vector3(movimentacao.x, 0, movimentacao.y);
        transform.Translate(movimentacaofix * Velocidade * Time.deltaTime);

        float rotacaoHorinzontal = olhar.x * SenseMouse * Time.deltaTime;
        transform.Rotate(0,rotacaoHorinzontal,0);

        rotacaoVertical -= olhar.y * SenseMouse * Time.deltaTime;
        rotacaoVertical = Mathf.Clamp(rotacaoVertical, -40, 40);
        camera.localRotation = Quaternion.Euler(rotacaoVertical,0,0);

    }

    void OnMove(InputValue value)
    {
        movimentacao = value.Get<Vector2>();
    }

    void OnLook(InputValue value)
    {
        olhar = value.Get<Vector2>();
    }

    public void OnAttack(InputValue value)
    {
        Debug.Log("atirando");

        Vector3 PosicaoDeDisparo = canoP.position;
        Vector3 DirecaoDeDisparo = canoP.up;

        GameObject novoPistolaB = Instantiate(prefabPistolaB, PosicaoDeDisparo, Quaternion.identity);

        Rigidbody rbPistolaB = novoPistolaB.GetComponent<Rigidbody>();

        rbPistolaB.AddForce(DirecaoDeDisparo * 1000f);

        Destroy(novoPistolaB, 2f);
    }

}
