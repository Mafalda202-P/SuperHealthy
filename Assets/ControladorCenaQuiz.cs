using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ControladorCenaQuiz : MonoBehaviour
{
    [Header("Ligações aos Scripts e Textos da Cena Quiz")]
    public GestorPerguntas gestorPerguntas;
    public TextMeshProUGUI textoPergunta;
    public TextMeshProUGUI[] textosOpcoes; // Liga aqui os 4 textos dos botões de resposta

    void Start()
    {
        // 1. Lê o nível que a PortaCasa guardou (ex: "Nível 1")
        string nivel = PlayerPrefs.GetString("NivelQuizAtual", "Nível 1");
        gestorPerguntas.CarregarPerguntasDoNivel(nivel);

        // 2. Pede a pergunta ao teu GestorPerguntas e escreve no ecrã
        Pergunta pergunta = gestorPerguntas.ObterPerguntaAtual();
        if (pergunta != null)
        {
            textoPergunta.text = pergunta.texto;

            for (int i = 0; i < textosOpcoes.Length; i++)
            {
                if (i < pergunta.opcoes.Count)
                {
                    textosOpcoes[i].text = pergunta.opcoes[i];
                }
            }
        }
    }

    // Ligar aos 4 botões de resposta no Inspector (passando 0, 1, 2 e 3)
    public void Responder(int indice)
    {
        if (indice < 0 || indice >= textosOpcoes.Length) return;

        string respostaEscolhida = textosOpcoes[indice].text;
        bool acertou = gestorPerguntas.VerificarResposta(respostaEscolhida);

        if (acertou)
        {
            Debug.Log("Resposta certa!");
        }
        else
        {
            Debug.Log("Resposta errada!");
        }

        // Volta para a cena do mapa ("0") onde o SpawnerJogador faz o jogador reaparecer
        string cenaMapa = PlayerPrefs.GetString("NivelAnterior", "0");
        SceneManager.LoadScene(cenaMapa);
    }
}