using System.Collections;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.Networking;
using static System.Net.Mime.MediaTypeNames;

[System.Serializable] public class DeviceData { public string id; public string status; public float speed; }
[System.Serializable] public class WorkshopData { public string updated_at; public DeviceData[] devices; }

public class WorkshopDataSource : MonoBehaviour
{
    [Tooltip("Имя файла в StreamingAssets или http(s)-адрес")]
    public string source = "workshop_data.json";
    public float intervalSeconds = 2f;

    public WorkshopData Current { get; private set; }
    public event System.Action<WorkshopData> OnData;

    void OnEnable() => StartCoroutine(Loop());

    IEnumerator Loop()
    {
        var wait = new WaitForSeconds(intervalSeconds);
        while (true)
        {
            string json = null;

            if (source.StartsWith("http"))
            {
                using (var req = UnityWebRequest.Get(source))
                {
                    req.timeout = 10;
                    yield return req.SendWebRequest();
                    if (req.result == UnityWebRequest.Result.Success) json = req.downloadHandler.text;
                    else UnityEngine.Debug.LogWarning("Ошибка запроса: " + req.error);
                }
            }
            else
            {
                string path = System.IO.Path.Combine(UnityEngine.Application.streamingAssetsPath, source);
                try { json = System.IO.File.ReadAllText(path); }
                catch (System.Exception e) { UnityEngine.Debug.LogWarning("Не прочитан файл: " + e.Message); }
            }

            if (json != null)
            {
                try
                {
                    Current = JsonUtility.FromJson<WorkshopData>(json);
                    OnData?.Invoke(Current);
                }
                catch (System.Exception e) { UnityEngine.Debug.LogError("Ошибка парсинга: " + e.Message); }
            }
            yield return wait;
        }
    }
}