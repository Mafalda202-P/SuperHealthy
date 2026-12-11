using UnityEngine;

public class SpawnerJogador : MonoBehaviour
{
    public GameObject prefabRapaz;
    public GameObject prefabRapariga;
    public Vector3 posicaoInicial = new Vector3(-62.8f, -2f, 0f);

    void Start()
    {
        Vector3 posSpawn = posicaoInicial;

        // Se voltou da cena Quiz, reaparece à frente da porta da casa
        if (PlayerPrefs.GetInt("TemPosicaoGuardada", 0) == 1)
        {
            posSpawn = new Vector3(
                PlayerPrefs.GetFloat("PosX", posicaoInicial.x),
                PlayerPrefs.GetFloat("PosY", posicaoInicial.y),
                0f
            );
        }

        int escolha = PlayerPrefs.GetInt("PersonagemSelecionada", 0);

        if (escolha == 0)
        {
            Instantiate(prefabRapaz, posSpawn, Quaternion.identity);
        }
        else
        {
            Instantiate(prefabRapariga, posSpawn, Quaternion.identity);
        }
    }
}