using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Game Over do DIN'SLIFE.
/// Quando qualquer barra de status (fome, energia, higiene ou diversão) chega a 0,
/// o jogo pausa e aparece a tela de GAME OVER. O botão "Recomeçar do zero" apaga todo
/// o progresso salvo (dinheiro, contas, dia/mês, inventário, status, bateria) e volta ao MENU.
///
/// Não precisa colocar em nenhum objeto: ele se cria sozinho quando o jogo começa.
/// As configurações de áudio (volume, música ligada) NÃO são apagadas.
/// </summary>
public class GameOverDin : MonoBehaviour
{
    private const string CenaInicial = "MENU";

    // Chaves de salvamento do progresso (PlayerPrefs) que são apagadas no recomeço
    private static readonly string[] chavesDoProgresso =
    {
        "DINSLIFE.economia.v1",     // BancoDin
        "DINSLIFE.inventario.v1",   // InventarioDin
        "DINSLIFE_CONTA_BANCARIA",  // ContaBancaria (se existir no projeto)
    };

    private static GameOverDin instancia;
    private GameObject tela;
    private TMP_Text txtMotivo;
    private bool acabou;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Criar()
    {
        if (instancia != null) return;
        GameObject go = new GameObject("GameOverDin");
        DontDestroyOnLoad(go);
        instancia = go.AddComponent<GameOverDin>();
    }

    private void Awake()
    {
        ConstruirTela();
        tela.SetActive(false);
    }

    private void Update()
    {
        if (acabou) return;

        PlayerNeeds din = PlayerNeeds.Instance;
        if (din == null) return;
        if (SceneManager.GetActiveScene().name == CenaInicial) return;

        string motivo = null;
        if (din.fome <= 0f) motivo = "Din ficou sem comer.";
        else if (din.energia <= 0f) motivo = "Din desmaiou de cansaço.";
        else if (din.higiene <= 0f) motivo = "Din ficou doente por falta de higiene.";
        else if (din.diversao <= 0f) motivo = "Din entrou em crise de tédio e desistiu de tudo.";

        if (motivo != null) FimDeJogo(motivo);
    }

    private void FimDeJogo(string motivo)
    {
        acabou = true;
        Time.timeScale = 0f; // pausa tudo
        txtMotivo.text = motivo;
        GarantirEventSystem();
        tela.SetActive(true);
    }

    // ------------------------------------------------------------------ recomeçar do zero

    public void RecomecarDoZero()
    {
        // 1) apaga o progresso salvo
        foreach (string chave in chavesDoProgresso) PlayerPrefs.DeleteKey(chave);
        PlayerPrefs.Save();

        // 2) limpa o que já estava carregado na memória (BancoDin e InventarioDin)
        LimparCache("BancoDin");
        LimparCache("InventarioDin");
        LimparCache("ContaBancaria");

        // 3) destrói os objetos que passam de cena em cena; eles nascem de novo no QUARTO
        if (PlayerNeeds.Instance != null) Destroy(PlayerNeeds.Instance.gameObject);
        if (BateriaCelular.instancia != null)
        {
            Destroy(BateriaCelular.instancia.gameObject);
            BateriaCelular.instancia = null;
        }

        // 4) volta ao normal e carrega o menu
        Time.timeScale = 1f;
        acabou = false;
        tela.SetActive(false);
        SceneManager.LoadScene(CenaInicial);
    }

    // Chama o método "NovaSessao" (ou zera o cache) das classes de salvamento,
    // para elas lerem os dados zerados na próxima vez.
    private static void LimparCache(string nomeDaClasse)
    {
        System.Type tipo = System.Type.GetType(nomeDaClasse + ", Assembly-CSharp");
        if (tipo == null) return;

        const BindingFlags flags = BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
        MethodInfo novaSessao = tipo.GetMethod("NovaSessao", flags);
        if (novaSessao != null && novaSessao.GetParameters().Length == 0)
        {
            novaSessao.Invoke(null, null);
            return;
        }

        foreach (string campo in new[] { "conta", "dados" })
        {
            FieldInfo f = tipo.GetField(campo, flags);
            if (f != null) f.SetValue(null, null);
        }
    }

    // ------------------------------------------------------------------ tela

    private void GarantirEventSystem()
    {
        if (EventSystem.current != null) return;
        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
    }

    private void ConstruirTela()
    {
        GameObject goCanvas = new GameObject("GameOverCanvas");
        goCanvas.transform.SetParent(transform, false);
        Canvas canvas = goCanvas.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000; // por cima de tudo
        CanvasScaler cs = goCanvas.AddComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920, 1080);
        cs.matchWidthOrHeight = 0.5f;
        goCanvas.AddComponent<GraphicRaycaster>();
        tela = goCanvas;

        RectTransform fundo = Area(goCanvas.transform, Vector2.zero, Vector2.one);
        fundo.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.88f); // bloqueia cliques no jogo

        Texto(fundo, new Vector2(0.1f, 0.58f), new Vector2(0.9f, 0.8f), "GAME OVER", 140, new Color(0.9f, 0.2f, 0.2f));
        txtMotivo = Texto(fundo, new Vector2(0.1f, 0.47f), new Vector2(0.9f, 0.57f), "", 46, Color.white);
        Texto(fundo, new Vector2(0.1f, 0.4f), new Vector2(0.9f, 0.47f),
            "Todo o progresso será apagado.", 32, new Color(0.75f, 0.75f, 0.75f));

        RectTransform rtBotao = Area(fundo, new Vector2(0.35f, 0.22f), new Vector2(0.65f, 0.33f));
        Image img = rtBotao.gameObject.AddComponent<Image>();
        img.color = new Color(0.75f, 0.2f, 0.2f);
        Button b = rtBotao.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        b.onClick.AddListener(RecomecarDoZero);
        Texto(rtBotao, Vector2.zero, Vector2.one, "Recomeçar do zero", 44, Color.white);
    }

    private static RectTransform Area(Transform pai, Vector2 min, Vector2 max)
    {
        RectTransform rt = (RectTransform)new GameObject("Area", typeof(RectTransform)).transform;
        rt.SetParent(pai, false);
        rt.anchorMin = min;
        rt.anchorMax = max;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        return rt;
    }

    private static TMP_Text Texto(Transform pai, Vector2 min, Vector2 max, string conteudo, float tamanho, Color cor)
    {
        RectTransform rt = Area(pai, min, max);
        TextMeshProUGUI t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.text = conteudo;
        t.fontSize = tamanho;
        t.enableAutoSizing = true;
        t.fontSizeMin = 10;
        t.fontSizeMax = tamanho;
        t.alignment = TextAlignmentOptions.Center;
        t.color = cor;
        t.raycastTarget = false;
        return t;
    }
}
