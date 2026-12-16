using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ControladorCenaQuiz : MonoBehaviour
{
    [Header("Ligações aos Scripts e Textos da Cena Quiz")]
    public GestorPerguntas gestorPerguntas;
    public TextMeshProUGUI textoPergunta;
    public TextMeshProUGUI[] textosOpcoes; // Liga aqui os 2 textos dos botões de resposta

    void Start()
    {
        string nivel = PlayerPrefs.GetString("NivelQuizAtual", "Nivel 1");
        gestorPerguntas.CarregarPerguntasDoNivel(nivel);
        MostrarPerguntaAtual();
    }

    void MostrarPerguntaAtual()
    {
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
        else
        {
            // Acabaram as perguntas deste nível: volta para o mapa ("0")
            string cenaMapa = PlayerPrefs.GetString("NivelAnterior", "0");
            SceneManager.LoadScene(cenaMapa);
        }
    }

    // Ligar aos 2 botões de resposta no Inspector (passando 0 e 1)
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

        // Avança para a próxima pergunta do nível
        gestorPerguntas.AvancarPergunta();
        MostrarPerguntaAtual();
    }
}