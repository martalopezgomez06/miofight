using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Linq; // Necesario para promediar las muestras

public class ReceptorNoraxon : MonoBehaviour
{
    public string url = "http://192.168.1.120:9220/samples";
    public aversieslabuena player1;
    public p2_0 player2;

    void Start()
    {
        // Hacemos que este objeto no se destruya al cambiar de escena
        DontDestroyOnLoad(this.gameObject);
        StartCoroutine(GetRequest());
    }

    IEnumerator GetRequest()
    {
        while (true)
        {
            using (UnityWebRequest webRequest = UnityWebRequest.Get(url))
            {
                yield return webRequest.SendWebRequest();

                if (webRequest.result == UnityWebRequest.Result.Success)
                {
                    string json = webRequest.downloadHandler.text;
                    // Usamos una técnica para envolver el JSON si Noraxon devuelve un array puro
                    DataWrapper data = JsonUtility.FromJson<DataWrapper>("{\"channels\":" + json + "}");

                    if (data != null && data.channels != null && data.channels.Length >= 4)
                    {
                        print("hijkjg");
                        // PROMEDIAMOS las muestras como hacías en MATLAB: mean(data.channels(ch).samples)
                        float ch1 = data.channels[0].samples.Average();
                        float ch2 = data.channels[1].samples.Average();
                        float ch3 = data.channels[2].samples.Average();
                        float ch4 = data.channels[3].samples.Average();

                        // Enviamos los datos procesados a los jugadores
                        if (player1 != null) player1.ActualizarSeñales(ch1, ch2);
                        if (player2 != null) player2.ActualizarSeñales(ch3, ch4);
                    }
                }
            }
            yield return new WaitForSeconds(0.1f);
        }
    }
}

// Estas clases deben coincidir EXACTAMENTE con la estructura del JSON de Noraxon
[System.Serializable]
public class DataWrapper { public ChannelData[] channels; }

[System.Serializable]
public class ChannelData
{
    public string name;
    public float[] samples; // Noraxon envía un array de números por canal
}