using UnityEngine;
using UnityEngine.SceneManagement;

public class PortaCasa : MonoBehaviour
{
    [Header("Nome da cena desta casa, sem acento (ex: Nivel 1, Nivel 2...)")]
    public string nivelDaCasa = "Nivel 1";

    [Header("Distância para o jogador reaparecer fora da porta")]
    public Vector2 deslocamentoSaida = new Vector2(0f, -1.5f);

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Porta trancada: mostra o aviso e não deixa entrar
            if (!SomSaude.PodeEntrar(nivelDaCasa)) return;

            // Guarda a cena do mapa e o nível da casa onde entrou
            PlayerPrefs.SetString("NivelAnterior", SceneManager.GetActiveScene().name);
            PlayerPrefs.SetString("NivelQuizAtual", nivelDaCasa);

            // Guarda a posição fora da porta para quando voltar do Quiz
            Vector3 posSaida = other.transform.position + (Vector3)deslocamentoSaida;
            PlayerPrefs.SetFloat("PosX", posSaida.x);
            PlayerPrefs.SetFloat("PosY", posSaida.y);
            PlayerPrefs.SetInt("TemPosicaoGuardada", 1);
            PlayerPrefs.Save();

            // Muda para a cena do Quiz (o mapa e o jogador desaparecem)
            SceneManager.LoadScene(nivelDaCasa);
        }
    }
}