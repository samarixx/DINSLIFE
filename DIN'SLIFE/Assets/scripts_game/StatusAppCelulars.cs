using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// App "Status" do celular: mostra fome, energia, higiene e diversão do Din.
/// Como o celular abre em qualquer cenário, dá para ver os status de qualquer lugar.
///
/// Coloque no Canvas da cena TELEFONE e arraste o botão do app para o campo "Botao App".
/// Ao clicar nele, abre a tela do app (criada pelo script) com as quatro barras e um botão de voltar.
/// </summary>
public class StatusAppCelular : MonoBehaviour
{
    [Header("Botão do app (arraste o botão que você criou)")]
    [SerializeField] private Button botaoApp;
    [Tooltip("Tela inicial do celular, usada para o tamanho da tela do app. Vazio = procura 'TelefoneLigado'.")]
    [SerializeField] private RectTransform telaInicial;

    private static readonly string[] nomes = { "Fome", "Energia", "Higiene", "Diversão" };
    private static readonly Color[] cores =
    {
        new Color(0.95f, 0.6f, 0.2f),  // fome
        new Color(0.95f, 0.85f, 0.25f),// energia
        new Color(0.3f, 0.7f, 0.95f),  // higiene
        new Color(0.75f, 0.45f, 0.95f) // diversão
    };

    private RectTransform tela;
    private readonly Image[] preenchimentos = new Image[4];
    private readonly TMP_Text[] valores = new TMP_Text[4];
    private TMP_Text aviso;

    private void Start()
    {
        if (telaInicial == null) telaInicial = transform.Find("TelefoneLigado") as RectTransform;
        if (telaInicial == null)
        {
            Debug.LogError("StatusAppCelular: não achei 'TelefoneLigado' no Canvas do TELEFONE.", this);
            return;
        }

        if (botaoApp == null)
        {
            Debug.LogError("StatusAppCelular: arraste o botão do app Status para o campo 'Botao App'.", this);
            return;
        }

        CriarTela();
        botaoApp.onClick.AddListener(AbrirApp);
        tela.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (tela == null || !tela.gameObject.activeSelf) return;

        PlayerNeeds din = PlayerNeeds.Instance;
        if (din == null)
        {
            aviso.text = "Entre pelo quarto para carregar o Din.";
            return;
        }

        float[] v = { din.fome, din.energia, din.higiene, din.diversao };
        string alerta = "";
        for (int i = 0; i < 4; i++)
        {
            preenchimentos[i].fillAmount = v[i] / 100f;
            preenchimentos[i].color = v[i] < 25f ? new Color(0.9f, 0.25f, 0.25f) : cores[i];
            valores[i].text = Mathf.RoundToInt(v[i]) + "%";
            if (v[i] < 25f) alerta += (alerta == "" ? "" : ", ") + nomes[i].ToLower();
        }
        aviso.text = alerta == "" ? "Din está bem!" : "Atenção: " + alerta + " baixa!";
    }

    public void AbrirApp() { tela.gameObject.SetActive(true); tela.SetAsLastSibling(); }
    public void FecharApp() { tela.gameObject.SetActive(false); }

    // ------------------------------------------------------------------ construção

    private void CriarTela()
    {
        // mesmo tamanho e posição da tela inicial do celular
        tela = Novo("STATUS_APP", transform);
        tela.anchorMin = telaInicial.anchorMin;
        tela.anchorMax = telaInicial.anchorMax;
        tela.pivot = telaInicial.pivot;
        tela.sizeDelta = telaInicial.sizeDelta;
        tela.anchoredPosition = telaInicial.anchoredPosition;
        tela.gameObject.AddComponent<Image>().color = new Color(0.09f, 0.12f, 0.18f);

        Texto(tela, new Vector2(0.05f, 0.88f), new Vector2(0.95f, 0.98f), "<b>Status do Din</b>", 18, TextAlignmentOptions.Center);

        for (int i = 0; i < 4; i++)
        {
            float topo = 0.84f - i * 0.17f;
            Texto(tela, new Vector2(0.06f, topo - 0.07f), new Vector2(0.7f, topo), nomes[i], 13, TextAlignmentOptions.Left);
            valores[i] = Texto(tela, new Vector2(0.7f, topo - 0.07f), new Vector2(0.94f, topo), "", 13, TextAlignmentOptions.Right);

            RectTransform fundo = Novo("Barra" + nomes[i], tela);
            fundo.anchorMin = new Vector2(0.06f, topo - 0.14f);
            fundo.anchorMax = new Vector2(0.94f, topo - 0.08f);
            fundo.offsetMin = fundo.offsetMax = Vector2.zero;
            fundo.gameObject.AddComponent<Image>().color = new Color(0.2f, 0.24f, 0.32f);

            RectTransform cheio = Novo("Preenchimento", fundo);
            cheio.anchorMin = Vector2.zero;
            cheio.anchorMax = Vector2.one;
            cheio.offsetMin = cheio.offsetMax = Vector2.zero;
            Image img = cheio.gameObject.AddComponent<Image>();
            img.sprite = SpriteBranco();
            img.type = Image.Type.Filled;
            img.fillMethod = Image.FillMethod.Horizontal;
            img.color = cores[i];
            preenchimentos[i] = img;
        }

        aviso = Texto(tela, new Vector2(0.05f, 0.15f), new Vector2(0.95f, 0.24f), "", 12, TextAlignmentOptions.Center);

        RectTransform rtBotao = Novo("Voltar", tela);
        rtBotao.anchorMin = new Vector2(0.15f, 0.03f);
        rtBotao.anchorMax = new Vector2(0.85f, 0.12f);
        rtBotao.offsetMin = rtBotao.offsetMax = Vector2.zero;
        Image fundoBotao = rtBotao.gameObject.AddComponent<Image>();
        fundoBotao.color = new Color(0.15f, 0.35f, 0.49f);
        Button b = rtBotao.gameObject.AddComponent<Button>();
        b.targetGraphic = fundoBotao;
        b.onClick.AddListener(FecharApp);
        Texto(rtBotao, Vector2.zero, Vector2.one, "Voltar", 13, TextAlignmentOptions.Center);
    }

    private static Sprite branco;
    private static Sprite SpriteBranco()
    {
        // Image "Filled" precisa de um sprite para o preenchimento funcionar
        if (branco == null)
            branco = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f));
        return branco;
    }

    private static RectTransform Novo(string nome, Transform pai)
    {
        RectTransform rt = (RectTransform)new GameObject(nome, typeof(RectTransform)).transform;
        rt.SetParent(pai, false);
        return rt;
    }

    private static TMP_Text Texto(Transform pai, Vector2 min, Vector2 max, string conteudo,
        float tamanhoMaximo, TextAlignmentOptions alinhamento)
    {
        RectTransform rt = Novo("Texto", pai);
        rt.anchorMin = min;
        rt.anchorMax = max;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        TextMeshProUGUI t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.text = conteudo;
        t.alignment = alinhamento;
        t.color = Color.white;
        t.enableAutoSizing = true;
        t.fontSizeMin = 5;
        t.fontSizeMax = tamanhoMaximo;
        t.raycastTarget = false;
        return t;
    }
}
