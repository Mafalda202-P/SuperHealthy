using UnityEngine;

public class MovimentoJogador : MonoBehaviour
{
    [Header("Velocidade de Movimento")]
    public float velocidade = 5f;

    private Rigidbody2D rb;
    private Vector2 direcao;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Lê automaticamente as setas (Esquerda/Direita, Cima/Baixo) e as teclas A/D, W/S
        float moverX = Input.GetAxisRaw("Horizontal");
        float moverY = Input.GetAxisRaw("Vertical");

        // .normalized evita que o personagem ande mais depressa na diagonal
        direcao = new Vector2(moverX, moverY).normalized;
    }

    void FixedUpdate()
    {
        // Move o personagem suavemente respeitando as colisões físicas do mapa
        rb.linearVelocity = direcao * velocidade;
    }
}