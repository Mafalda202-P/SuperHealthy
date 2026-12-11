using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Pergunta
{
    public string texto;
    public List<string> opcoes;
    public string correta;
    public string dificuldade;
}

public class GestorPerguntas : MonoBehaviour
{
    [Header("Configuração do Ficheiro")]
    public string nomeFicheiroJson = "questões";

    [Header("Aleatoriamente")]
    public bool baralharPerguntas = true;
    public bool baralharOpcoes = true;

    [Header("Estado Atual")]
    public string nivelAtual;
    public List<Pergunta> perguntasDoNivel = new List <Pergunta>();
    private int indicePerguntaAtual = 0;

    //Este método é chamado pela porta de cada casa!!!//
    public void CarregarPerguntasDoNivel(string nomeNivel)
    {
        nivelAtual = nomeNivel;
        perguntasDoNivel.Clear();
        indicePerguntaAtual = 0;

        TextAsset ficheiro = Resources.Load<TextAsset>(nomeFicheiroJson);
        if (ficheiro == null)
        {
            Debug.LogError("O nivel '" + nomeNivel + "' não foi encontrado no ficheiro JSON.");
            return;
        }

        string json = ficheiro.text;
        string chaveNivel = "\"" + nomeNivel + "\"";
        int inicioChave = json.IndexOf(chaveNivel);

        if(inicioChave == -1)
        {
            Debug.LogError("O nivel '" + nomeNivel + "' não foi encontrado no ficheiro JSON.");
            return;
        }

        int inicioLista = json.IndexOf('[', inicioChave);
        int contadorColchetes = 0;
        int fimLista = -1;

        for (int i = inicioLista; i < json.Length; i++)
        {
            if (json[i] == '[') contadorColchetes++;
            else if(json[i] == ']') contadorColchetes--;

            if (contadorColchetes == 0)
            {
                fimLista = i;
                break;
            }
        }

        if (fimLista != -1)
        {
            string arrayJson = json.Substring(inicioLista, fimLista - inicioLista + 1);
            string jsonFormatado = "{\"lista\":" + arrayJson + "}";
            ListaPerguntasWrapper wrapper = JsonUtility.FromJson<ListaPerguntasWrapper>(jsonFormatado);

            if (wrapper != null && wrapper.lista != null)
            {
                perguntasDoNivel = wrapper.lista;

                if (baralharPerguntas)
                {
                    BaralharLista(perguntasDoNivel);
                }

                if (baralharOpcoes)
                {
                    foreach (Pergunta p in perguntasDoNivel)
                    {
                        BaralharLista(p.opcoes);
                    }
                }

                Debug.Log("Entrou na casa do " + nomeNivel + "! Carregadas " + perguntasDoNivel.Count + " perguntas aleatórias.");
            }
        }
    }
    
    private void BaralharLista<T>(List<T> lista)
    {
        for (int i = lista.Count - 1; i > 0; i--)
        {
            int indiceAleatorio = Random.Range(0, i + 1);
            T temp = lista[i];
            lista[i] = lista[indiceAleatorio];
            lista[indiceAleatorio] = temp;
        }
    }

    public Pergunta ObterPerguntaAtual()
    {
        if (perguntasDoNivel.Count == 0 || indicePerguntaAtual >= perguntasDoNivel.Count)
        return null;

        return perguntasDoNivel[indicePerguntaAtual];
    }

    public bool VerificarResposta(string respostaEscolhida)
    {
        Pergunta atual = ObterPerguntaAtual();
        if (atual == null) return false;

        return atual.correta == respostaEscolhida;
    }

    public void AvancarPergunta()
    {
        indicePerguntaAtual++;
    }

    [System.Serializable]
    private class ListaPerguntasWrapper
    {
        public List<Pergunta> lista;
    }
}