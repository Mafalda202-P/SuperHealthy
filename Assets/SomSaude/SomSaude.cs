using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Música, efeitos, saúde, barra, fundos e final do jogo.
// NÃO é preciso pôr este script em nenhum objeto: ele cria-se sozinho quando o jogo começa.
//
// No vosso código usem:
//   SomSaude.Responder(true);     resposta certa
//   SomSaude.Responder(false);    resposta errada
//   SomSaude.NivelTerminado();    quando acabam as perguntas, EM VEZ de voltar ao mapa
//   if (!SomSaude.PodeEntrar("Nivel 1")) return;   na porta, antes de carregar o nível
public class SomSaude : MonoBehaviour
{
    // ---------- PODEM MUDAR ESTES VALORES ----------
    const int SaudeInicial = 28;      // 28 + 24 perguntas x 3 pontos = 100
    const int PontosCerta = 3;
    const int PontosErrada = 3;
    const float VolumeMusica = 0.5f;
    const float VolumeEfeitos = 0.9f;
    const int TotalCasas = 4;           // o final aparece quando todas estiverem feitas
    const int SaudeParaVencer = 50;     // abaixo disto aparece "TENTA OUTRA VEZ"
    const float SegundosDePausa = 3f;   // tempo a mostrar só o fundo no fim de cada nível
    static readonly bool PortasPorOrdem = true;   // false = as casas fazem-se por qualquer ordem
    const string CenaDoMapa = "0";
    const string CenaDoMenu = "Menu";

    // Fundo conforme a saúde: 1 = lilás (pouco saudável) ... 4 = verde (saudável)
    static int NumeroDoFundo() { return Saude >= 80 ? 4 : Saude >= 60 ? 3 : Saude >= 40 ? 2 : 1; }

    // Que música toca em cada cena (Nivel 1 e Nivel 2 partilham a mesma)
    static string MusicaDaCena(string cena)
    {
        switch (NumeroDoNivel(cena))
        {
            case 1: return "musica_A";
            case 2: return "musica_A";
            case 3: return "musica_B";
            case 4: return "musica_C";
            default: return "campo";    // menu, escolha do jogador e mapa
        }
    }
    // -----------------------------------------------

    public static int Saude { get; private set; } = SaudeInicial;

    static SomSaude eu;

    readonly AudioSource[] musicas = new AudioSource[3];
    readonly Dictionary<string, AudioClip> sons = new Dictionary<string, AudioClip>();
    readonly Image[] blocos = new Image[10];
    AudioSource efeitos;
    GameObject barra;
    TextMeshProUGUI texto;
    string musicaAtual = "";
    bool noMenu, terminou;
    float baixarAte;

    readonly HashSet<int> casasFeitas = new HashSet<int>();
    GameObject ecraFundo, painelFinal;
    Image imagemEcra, fundoDaCena;
    AspectRatioFitter ajuste;
    Image caixaAviso;
    bool temLetraDoJogo;

    // Cores tiradas dos botões de madeira do jogo
    static readonly Color32 Madeira = new Color32(253, 205, 117, 255);
    static readonly Color32 MadeiraEscura = new Color32(205, 153, 102, 255);
    static readonly Color32 Letra = new Color32(50, 50, 50, 255);

    // Papelinhos da vitória
    GameObject confetes;
    readonly RectTransform[] papeis = new RectTransform[70];
    readonly Vector2[] velocidades = new Vector2[70];
    TextMeshProUGUI textoFinal, textoBotao, textoAviso;
    string avisoPendente;
    Coroutine aviso;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Criar()
    {
        Saude = SaudeInicial;
        var objeto = new GameObject("SomSaude");
        DontDestroyOnLoad(objeto);
        eu = objeto.AddComponent<SomSaude>();
    }

    // ---------- O QUE O VOSSO JOGO CHAMA ----------
    public static void Responder(bool certa)
    {
        MudarSaude(Saude + (certa ? PontosCerta : -PontosErrada));
        Tocar(certa ? "certo_healthy" : "errado_unhealthy");
    }

    public static void MudarSaude(int valor)
    {
        Saude = Mathf.Clamp(valor, 0, 100);
        if (eu == null) return;
        eu.AtualizarBarra();
        eu.AtualizarFundo();
    }

    // Mostra só o fundo durante uns segundos e volta ao mapa; na última casa mostra o final
    public static void NivelTerminado()
    {
        if (eu == null || eu.terminou) return;
        int nivel = NumeroDoNivel(SceneManager.GetActiveScene().name);
        if (nivel == 0) return;
        eu.terminou = true;
        eu.casasFeitas.Add(nivel);
        eu.StartCoroutine(eu.FimDoNivel());
    }

    // Na porta: diz se o jogador pode entrar; se não puder, mostra o aviso no ecrã
    public static bool PodeEntrar(string cena) { return PodeEntrar(NumeroDoNivel(cena)); }

    public static bool PodeEntrar(int nivel)
    {
        if (eu == null) return true;
        string motivo = eu.MotivoParaNaoEntrar(nivel);
        if (motivo == null) return true;
        eu.Avisar(motivo);
        return false;
    }

    public static void Final() { NivelTerminado(); }     // nome antigo, faz o mesmo

    public static void Tocar(string nome)
    {
        if (eu == null) return;
        AudioClip som = eu.Som(nome);
        if (som == null) return;
        eu.efeitos.PlayOneShot(som, VolumeEfeitos);
        eu.baixarAte = Time.unscaledTime + som.length;   // a música baixa para se ouvir a voz
    }

    // ---------- FUNCIONAMENTO INTERNO ----------
    void Awake()
    {
        for (int i = 0; i < 3; i++)
        {
            musicas[i] = gameObject.AddComponent<AudioSource>();
            musicas[i].loop = true;
            musicas[i].playOnAwake = false;
            musicas[i].volume = 0f;
        }
        efeitos = gameObject.AddComponent<AudioSource>();
        efeitos.playOnAwake = false;
        CriarBarra();
        AtualizarBarra();
    }

    void OnEnable() { SceneManager.sceneLoaded += AoEntrarNaCena; }
    void OnDisable() { SceneManager.sceneLoaded -= AoEntrarNaCena; }

    void AoEntrarNaCena(Scene cena, LoadSceneMode modo)
    {
        if (modo == LoadSceneMode.Additive) return;
        StopAllCoroutines();
        terminou = false;
        noMenu = cena.name == CenaDoMenu || cena.name.StartsWith("Escolha");
        if (cena.name == CenaDoMenu) { Saude = SaudeInicial; casasFeitas.Clear(); }   // jogo novo

        int nivel = NumeroDoNivel(cena.name);
        string motivo = MotivoParaNaoEntrar(nivel);
        if (motivo != null)                              // segurança: entrou sem poder, volta ao mapa
        {
            avisoPendente = motivo;
            SceneManager.LoadScene(CenaDoMapa);
            return;
        }
        ecraFundo.SetActive(false);
        painelFinal.SetActive(false);
        confetes.SetActive(false);
        caixaAviso.gameObject.SetActive(false);
        barra.SetActive(!noMenu && nivel == 0);          // durante as perguntas não tapa o texto
        if (avisoPendente != null) Avisar(avisoPendente);
        avisoPendente = null;
        ProcurarFundo(cena);

        ProcurarLetra(cena);
        AtualizarBarra();

        string m = MusicaDaCena(cena.name);
        MudarMusica(m, m + "_saudavel", m + "_medio", m + "_fraco");
        if (nivel > 0) Tocar("entrar_comodo");
    }

    // Usa a letra pixel do jogo (a primeira com "Pixel" ou "Digivolve" no nome)
    void ProcurarLetra(Scene cena)
    {
        if (temLetraDoJogo) return;
        foreach (GameObject raiz in cena.GetRootGameObjects())
            foreach (TMP_Text t in raiz.GetComponentsInChildren<TMP_Text>(true))
            {
                if (t.font == null || temLetraDoJogo) continue;
                string nome = t.font.name.ToLower();
                if (!nome.Contains("pixel") && !nome.Contains("digivolve")) continue;
                texto.font = textoFinal.font = textoBotao.font = textoAviso.font = t.font;
                temLetraDoJogo = true;
            }
    }

    IEnumerator FimDoNivel()
    {
        AtualizarFundo();
        ecraFundo.SetActive(true);                       // tapa as perguntas e os botões
        barra.SetActive(true);
        bool acabouTudo = casasFeitas.Count >= TotalCasas;
        yield return new WaitForSecondsRealtime(SegundosDePausa);
        if (!acabouTudo)
        {
            SceneManager.LoadScene(CenaDoMapa);
            yield break;
        }
        textoFinal.text = Saude >= SaudeParaVencer ? "VITÓRIA!" : "TENTA OUTRA VEZ";
        painelFinal.SetActive(true);
        if (Saude >= SaudeParaVencer) LancarConfetes();
        string nome = Saude >= 100 ? "final_1_perfeito_100"
                    : Saude >= 80 ? "final_2_saudavel_80a99"
                    : Saude >= 50 ? "final_3_medio_50a79"
                    : "final_4_fraco_0a49";
        MudarMusica(nome, nome, nome, nome);
    }

    string MotivoParaNaoEntrar(int nivel)
    {
        if (nivel == 0) return null;
        if (casasFeitas.Contains(nivel)) return "ESTA CASA JÁ ESTÁ FEITA!";
        if (!PortasPorOrdem) return null;
        for (int n = 1; n < nivel; n++)
            if (!casasFeitas.Contains(n)) return "TERMINA PRIMEIRO O NÍVEL " + n + "!";
        return null;
    }

    void Avisar(string mensagem)
    {
        if (aviso != null) StopCoroutine(aviso);
        textoAviso.text = mensagem;
        aviso = StartCoroutine(MostrarAviso());
    }

    IEnumerator MostrarAviso()
    {
        caixaAviso.gameObject.SetActive(true);
        yield return new WaitForSecondsRealtime(2.5f);
        caixaAviso.gameObject.SetActive(false);
    }

    void ProcurarFundo(Scene cena)
    {
        fundoDaCena = null;
        if (NumeroDoNivel(cena.name) == 0) return;
        foreach (GameObject raiz in cena.GetRootGameObjects())
            foreach (Image imagem in raiz.GetComponentsInChildren<Image>(true))
                if (fundoDaCena == null && imagem.name.Trim().ToLower() == "fundo") fundoDaCena = imagem;
        AtualizarFundo();
    }

    void AtualizarFundo()
    {
        Sprite[] partes = Resources.LoadAll<Sprite>("Fundos/fundo" + NumeroDoFundo());
        Sprite novo = partes.Length > 0 ? partes[0] : null;
        if (novo == null)                                // imagem que não está como Sprite no Unity
        {
            Texture2D foto = Resources.Load<Texture2D>("Fundos/fundo" + NumeroDoFundo());
            if (foto != null) novo = Sprite.Create(foto, new Rect(0, 0, foto.width, foto.height), new Vector2(0.5f, 0.5f));
        }
        if (novo == null)
        {
            if (NumeroDoNivel(SceneManager.GetActiveScene().name) == 0) return;
            Debug.LogWarning("SomSaude: falta a imagem Resources/Fundos/fundo" + NumeroDoFundo());
            if (fundoDaCena != null) novo = fundoDaCena.sprite;   // usa a que já está na cena
        }
        else if (fundoDaCena != null) fundoDaCena.sprite = novo;
        imagemEcra.sprite = novo;
        imagemEcra.color = novo != null ? Color.white : new Color32(34, 34, 34, 255);
        if (novo != null) ajuste.aspectRatio = novo.rect.width / novo.rect.height;
    }

    static int NumeroDoNivel(string cena)
    {
        if (!cena.StartsWith("Nivel") && !cena.StartsWith("Nível")) return 0;
        int n;
        return int.TryParse(cena.Substring(5).Trim(' ', '_', '-'), out n) ? n : 0;
    }

    static int Estado() { return Saude >= 80 ? 0 : Saude >= 50 ? 1 : 2; }

    void MudarMusica(string nome, string saudavel, string medio, string fraco)
    {
        if (nome == musicaAtual) return;                 // a mesma música continua sem recomeçar
        musicaAtual = nome;
        string[] ficheiros = { saudavel, medio, fraco };
        double inicio = AudioSettings.dspTime + 0.1;     // as três versões começam juntas
        for (int i = 0; i < 3; i++)
        {
            musicas[i].Stop();
            musicas[i].volume = 0f;
            musicas[i].clip = Som(ficheiros[i]);
            if (musicas[i].clip != null) musicas[i].PlayScheduled(inicio);
        }
    }

    void Update()
    {
        int ativa = noMenu ? 0 : Estado();               // no menu toca sempre a versão alegre
        float volume = Time.unscaledTime < baixarAte ? VolumeMusica * 0.35f : VolumeMusica;
        for (int i = 0; i < 3; i++)
            musicas[i].volume = Mathf.MoveTowards(musicas[i].volume, i == ativa ? volume : 0f, Time.unscaledDeltaTime);

        if (!confetes.activeSelf) return;
        for (int i = 0; i < papeis.Length; i++)
        {
            Vector2 p = papeis[i].anchoredPosition + velocidades[i] * Time.unscaledDeltaTime;
            if (p.y < -1150f) p = new Vector2(Random.Range(0f, 1920f), 30f);
            papeis[i].anchoredPosition = p;
        }
    }

    void LancarConfetes()
    {
        for (int i = 0; i < papeis.Length; i++)
        {
            papeis[i].anchoredPosition = new Vector2(Random.Range(0f, 1920f), Random.Range(0f, 1100f));
            velocidades[i] = new Vector2(Random.Range(-60f, 60f), Random.Range(-420f, -200f));
        }
        confetes.SetActive(true);
    }

    AudioClip Som(string nome)
    {
        AudioClip som;
        if (sons.TryGetValue(nome, out som)) return som;
        som = Resources.Load<AudioClip>("Sons/" + nome);
        if (som == null) Debug.LogWarning("SomSaude: falta o ficheiro Resources/Sons/" + nome);
        sons[nome] = som;
        return som;
    }

    void CriarBarra()
    {
        var objetoTela = new GameObject("EcraSaude", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        objetoTela.transform.SetParent(transform, false);
        Canvas tela = objetoTela.GetComponent<Canvas>();
        tela.renderMode = RenderMode.ScreenSpaceOverlay;
        tela.sortingOrder = 100;
        CanvasScaler escala = objetoTela.GetComponent<CanvasScaler>();
        escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escala.referenceResolution = new Vector2(1920, 1080);
        escala.matchWidthOrHeight = 0.5f;
        Transform pai = objetoTela.transform;

        // fundo em ecrã inteiro (fim do nível)
        imagemEcra = Retangulo("FundoEcra", pai, 0, 0, 1920, 1080, Color.white);
        imagemEcra.raycastTarget = true;                 // impede cliques nas perguntas
        imagemEcra.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        ajuste = imagemEcra.gameObject.AddComponent<AspectRatioFitter>();
        ajuste.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        ecraFundo = imagemEcra.gameObject;

        // papelinhos da vitória, por trás da placa
        Image caixaConfetes = Retangulo("Confetes", pai, 0, 0, 1920, 1080, Color.clear);
        confetes = caixaConfetes.gameObject;
        Color32[] cores = { new Color32(242, 214, 46, 255), new Color32(242, 145, 46, 255), new Color32(194, 74, 102, 255),
                            new Color32(125, 33, 145, 255), new Color32(88, 168, 50, 255) };
        for (int i = 0; i < papeis.Length; i++)
            papeis[i] = Retangulo("Papel", confetes.transform, 0, 0, 16, 16, cores[i % cores.Length]).rectTransform;

        // barra de saúde: posição a partir do canto superior esquerdo
        Image placa = Placa("BarraSaude", pai, 24, 24, 460, 124, 20, 10, false);
        barra = placa.gameObject;
        texto = Texto(placa.transform, "", 40);
        Colocar(texto.rectTransform, 36, 12, 390, 50);
        Image moldura = Retangulo("Moldura", placa.transform, 34, 64, 392, 42, Letra);
        for (int i = 0; i < 10; i++)
            blocos[i] = Retangulo("Bloco" + i, moldura.transform, 5 + i * 38.4f, 5, 36, 32, MadeiraEscura);

        // final: placa com a mensagem e botão por baixo, como nas perguntas
        Image painel = Retangulo("PainelFinal", pai, 0, 0, 1200, 430, Color.clear);
        Centrar(painel.rectTransform, 0);
        painelFinal = painel.gameObject;
        Image placaFinal = Placa("PlacaFinal", painel.transform, 0, 0, 1200, 260, 60, 18, true);
        textoFinal = Texto(placaFinal.transform, "VITÓRIA!", 130);
        textoFinal.alignment = TextAlignmentOptions.Center;
        Colocar(textoFinal.rectTransform, 80, 55, 1040, 150);
        Image botao = Placa("JogarDeNovo", painel.transform, 300, 300, 600, 130, 32, 12, true);
        botao.raycastTarget = true;
        botao.gameObject.AddComponent<Button>().onClick.AddListener(JogarDeNovo);
        textoBotao = Texto(botao.transform, "JOGAR DE NOVO", 56);
        textoBotao.alignment = TextAlignmentOptions.Center;
        Colocar(textoBotao.rectTransform, 45, 30, 510, 70);

        // aviso no mapa
        caixaAviso = Placa("Aviso", pai, 0, 0, 1100, 140, 40, 12, true);
        Centrar(caixaAviso.rectTransform, 300);
        textoAviso = Texto(caixaAviso.transform, "", 56);
        textoAviso.alignment = TextAlignmentOptions.Center;
        Colocar(textoAviso.rectTransform, 55, 35, 990, 70);

        confetes.SetActive(false);
        ecraFundo.SetActive(false);
        painelFinal.SetActive(false);
        caixaAviso.gameObject.SetActive(false);
    }

    static void JogarDeNovo() { SceneManager.LoadScene(CenaDoMenu); }

    static TextMeshProUGUI Texto(Transform pai, string conteudo, float tamanho)
    {
        var objeto = new GameObject("Texto", typeof(RectTransform));
        objeto.transform.SetParent(pai, false);
        TextMeshProUGUI t = objeto.AddComponent<TextMeshProUGUI>();
        t.text = conteudo;
        t.fontSize = tamanho;
        t.enableAutoSizing = true;                       // encolhe se não couber na placa
        t.fontSizeMin = 18;
        t.fontSizeMax = tamanho;
        t.color = Letra;
        t.raycastTarget = false;
        return t;
    }

    static void Centrar(RectTransform r, float y)
    {
        r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 0.5f);
        r.anchoredPosition = new Vector2(0, y);
    }

    // Placa de madeira igual aos botões das perguntas
    static Image Placa(string nome, Transform pai, float x, float y, float l, float a, float lado, float topo, bool veios)
    {
        Image placa = Retangulo(nome, pai, x, y, l, a, MadeiraEscura);
        float dentro = l - lado * 2;
        Retangulo("Madeira", placa.transform, lado, topo, dentro, a - topo * 2, Madeira);
        if (!veios) return placa;
        float grossura = Mathf.Max(6f, Mathf.Round(a * 0.035f));
        float cima = topo + grossura * 1.6f;
        Retangulo("Veio1", placa.transform, lado + dentro * 0.22f, cima, dentro * 0.78f, grossura, MadeiraEscura);
        Retangulo("Veio2", placa.transform, lado + dentro * 0.26f, a - cima - grossura, dentro * 0.74f, grossura, MadeiraEscura);
        Retangulo("Veio3", placa.transform, lado, a * 0.5f, dentro * 0.06f, grossura, MadeiraEscura);
        return placa;
    }

    static Image Retangulo(string nome, Transform pai, float x, float y, float largura, float altura, Color cor)
    {
        var objeto = new GameObject(nome, typeof(RectTransform));
        objeto.transform.SetParent(pai, false);
        Image imagem = objeto.AddComponent<Image>();
        imagem.color = cor;
        imagem.raycastTarget = false;                    // não tapa os cliques nos botões
        Colocar(imagem.rectTransform, x, y, largura, altura);
        return imagem;
    }

    static void Colocar(RectTransform r, float x, float y, float largura, float altura)
    {
        r.anchorMin = r.anchorMax = r.pivot = new Vector2(0, 1);
        r.anchoredPosition = new Vector2(x, -y);
        r.sizeDelta = new Vector2(largura, altura);
    }

    void AtualizarBarra()
    {
        Color32[] cores = { new Color32(47, 174, 63, 255), new Color32(255, 181, 46, 255), new Color32(229, 53, 43, 255) };
        int cheios = Mathf.CeilToInt(Saude / 10f);
        for (int i = 0; i < 10; i++)
            blocos[i].color = i < cheios ? cores[Estado()] : MadeiraEscura;
        texto.text = "SAÚDE " + Saude + "%";
    }
}