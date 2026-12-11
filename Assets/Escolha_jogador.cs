using UnityEngine;
using UnityEngine.SceneManagement;

public class Escolha_jogador : MonoBehaviour
{
    [Header("Painéis do Menu")]
    public GameObject painelMenu;
    public GameObject painelEscolha;

    void Start()
    {
        painelMenu.SetActive(true);
        painelEscolha.SetActive(false);
    }

    public void AbrirEscolhaPersonagem()
    {
        painelMenu.SetActive(false);
        painelEscolha.SetActive(true);
    }

    public void EscolherRapaz()
    {
        PlayerPrefs.SetInt("PersonagemSelecionada", 0);
        PlayerPrefs.Save();
    }

    public void EscolherRapariga()
    {
        PlayerPrefs.SetInt("PersonagemSelecionada", 1);
        PlayerPrefs.Save();
    }

    public void CarregarJogo()
    {
        SceneManager.LoadScene("0");
    }
}