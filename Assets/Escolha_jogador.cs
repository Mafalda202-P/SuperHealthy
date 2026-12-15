using UnityEngine;
using UnityEngine.SceneManagement;

public class Escolha_jogador : MonoBehaviour
{
    public void EscolherRapaz()
    {
        PlayerPrefs.SetInt("PersonagemSelecionada", 0);
        PlayerPrefs.Save();
        SceneManager.LoadScene("0");
    }

    public void EscolherRapariga()
    {
        PlayerPrefs.SetInt("PersonagemSelecionada", 1);
        PlayerPrefs.Save();
        SceneManager.LoadScene("0");
    }
}