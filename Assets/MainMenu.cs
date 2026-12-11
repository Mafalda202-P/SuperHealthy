using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void AbrirEscolhaPersonagem()
    {
        SceneManager.LoadScene("Escolha_Jogador");
    }
}