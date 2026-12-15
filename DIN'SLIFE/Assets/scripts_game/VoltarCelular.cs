using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Botão "Voltar" do celular: volta para a cena em que o jogador estava antes
/// de abrir o celular (QUARTO, MERCADO...). ESC também volta.
///
/// Coloque no Canvas da cena TELEFONE. Se o campo "Botao" ficar vazio,
/// o botão é criado sozinho na parte de baixo da tela inicial do celular.
/// </summary>
public class VoltarCelular : MonoBehaviour
{
    [Tooltip("Botão já existente (opcional). Vazio = cria um botão automaticamente.")]
    [SerializeField] private Button botao;
    [Tooltip("Onde o botão automático é criado. Vazio = procura 'TelefoneLigado'.")]
    [SerializeField] private RectTransform telaInicial;
    [SerializeField] private string texto = "Voltar";
    [SerializeField] private Vector2 tamanho = new Vector2(90f, 22f);
    [SerializeField] private float distanciaDoRodape = 12f;

    private void Start()
    {
        if (botao == null) botao = CriarBotao();
        if (botao != null) botao.onClick.AddListener(Voltar);
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            Voltar();
    }

    // Também pode ser ligado no OnClick de qualquer botão
    public void Voltar()
    {
        HistoricoDeCenas.VoltarDoCelular();
    }

    private Button CriarBotao()
    {
        if (telaInicial == null) telaInicial = transform.Find("TelefoneLigado") as RectTransform;
        Transform pai = telaInicial != null ? telaInicial : transform;

        RectTransform rt = (RectTransform)new GameObject("BotaoVoltar", typeof(RectTransform)).transform;
        rt.SetParent(pai, false);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f); // centro de baixo
        rt.pivot = new Vector2(0.5f, 0f);
        rt.sizeDelta = tamanho;
        rt.anchoredPosition = new Vector2(0f, distanciaDoRodape);

        Image img = rt.gameObject.AddComponent<Image>();
        img.color = new Color(0.15f, 0.35f, 0.49f);
        Button b = rt.gameObject.AddComponent<Button>();
        b.targetGraphic = img;

        RectTransform rtTexto = (RectTransform)new GameObject("Texto", typeof(RectTransform)).transform;
        rtTexto.SetParent(rt, false);
        rtTexto.anchorMin = Vector2.zero;
        rtTexto.anchorMax = Vector2.one;
        rtTexto.offsetMin = rtTexto.offsetMax = Vector2.zero;
        TextMeshProUGUI t = rtTexto.gameObject.AddComponent<TextMeshProUGUI>();
        t.text = "< " + texto;
        t.alignment = TextAlignmentOptions.Center;
        t.color = Color.white;
        t.enableAutoSizing = true;
        t.fontSizeMin = 6;
        t.fontSizeMax = 14;
        t.raycastTarget = false;

        rt.SetAsLastSibling();
        return b;
    }
}
