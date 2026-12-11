using UnityEngine;

public class Camara_Segue_Jogador : MonoBehaviour
{
    public float suavidade = 5f;
    private Transform alvoJogador;

    void LateUpdate()
    {
        if (alvoJogador == null)
        {
            GameObject jogador = GameObject.FindGameObjectWithTag("Player");
            if (jogador != null)
            {
                alvoJogador = jogador.transform;
            }
            return;
        }

        Vector3 posicaoDesejada = new Vector3(alvoJogador.position.x, alvoJogador.position.y, -10f);
        transform.position = Vector3.Lerp(transform.position, posicaoDesejada, suavidade * Time.deltaTime);
    }
}