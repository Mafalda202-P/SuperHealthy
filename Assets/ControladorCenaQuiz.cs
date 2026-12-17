using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ControladorCenaQuiz : MonoBehaviour
{
    [Header("Ligações aos Scripts e Textos da Cena Quiz")]
    public GestorPerguntas gestorPerguntas;
    public TextMeshProUGUI textoPergunta;
    public TextMeshProUGUI[] textosOpcoes; // Liga aqui os 2 textos dos botões de resposta

    private bool terminou = false;

    void Start()
    {
        string nivel = PlayerPrefs.GetString("NivelQuizAtual", "Nivel 1");
        gestorPerguntas.CarregarPerguntasDoNivel(nivel);

        // Se as perguntas não carregarem, volta ao mapa sem contar a casa como feita
        if (gestorPerguntas.ObterPerguntaAtual() == null)
        {
            terminou = true;
            Debug.LogError("Não há perguntas para o " + nivel);
            SceneManager.LoadScene(PlayerPrefs.GetString("NivelAnterior", "0"));
            return;
        }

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
            // Acabaram as perguntas: mostra só o fundo e volta ao mapa,
            // ou mostra o final se esta for a última casa
            terminou = true;
            SomSaude.NivelTerminado();
        }
    }

    // Ligar aos 2 botões de resposta no Inspector (passando 0 e 1)
    public void Responder(int indice)
    {
        if (terminou) return;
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

        // Muda a saúde e toca "healthy" ou "unhealthy"
        SomSaude.Responder(acertou);

        // Avança para a próxima pergunta do nível
        gestorPerguntas.AvancarPergunta();
        MostrarPerguntaAtual();
    }
}