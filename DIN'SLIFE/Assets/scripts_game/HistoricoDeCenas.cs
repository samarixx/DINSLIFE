using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Guarda de qual cena o jogador veio antes de abrir o celular.
/// Classe estática: funciona sozinha, não precisa ser colocada em nenhum objeto.
/// </summary>
public static class HistoricoDeCenas
{
    public const string CenaDoCelular = "TELEFONE";

    /// <summary>Cena em que o jogador estava antes de entrar no celular.</summary>
    public static string CenaAntesDoCelular { get; private set; } = "QUARTO";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Iniciar()
    {
        SceneManager.activeSceneChanged -= AoTrocarCena;
        SceneManager.activeSceneChanged += AoTrocarCena;
    }

    private static void AoTrocarCena(Scene anterior, Scene nova)
    {
        // anterior.name vem vazio quando a cena anterior já foi descarregada;
        // por isso também guardamos a última cena "normal" visitada.
        if (nova.name != CenaDoCelular)
        {
            ultimaCenaFora = nova.name;
            return;
        }

        if (!string.IsNullOrEmpty(ultimaCenaFora) && ultimaCenaFora != "MENU")
            CenaAntesDoCelular = ultimaCenaFora;
    }

    private static string ultimaCenaFora;

    /// <summary>Sai do celular e volta para a cena de onde o jogador veio.</summary>
    public static void VoltarDoCelular()
    {
        SceneManager.LoadScene(CenaAntesDoCelular);
    }
}
