using System.Diagnostics;
using TMPro;
using UnityEngine;

public class DeviceAnimationController : MonoBehaviour
{
    public string deviceId = "Line_07_1";
    [Tooltip("Необязательно: текст на мониторе станка")]
    public TMP_Text statusText;

    WorkshopDataSource src;
    Animation[] anims;
    Animator[] animators;
    string lastStatus;
    float lastSpeed = -1f;
    bool warnedMissing;

    void Start()
    {
        anims = GetComponentsInChildren<Animation>(true);
        animators = GetComponentsInChildren<Animator>(true);
        if (statusText) statusText.text = "WAITING FOR DATA...";

        src = FindObjectOfType<WorkshopDataSource>();
        if (src) src.OnData += Apply;
        else UnityEngine.Debug.LogWarning("На сцене нет WorkshopDataSource");
    }

    void OnDestroy() { if (src) src.OnData -= Apply; }

    void Apply(WorkshopData data)
    {
        if (data == null || data.devices == null) return;

        foreach (var d in data.devices)
        {
            if (d.id != deviceId) continue;

            float k = d.speed > 0 ? d.speed : 1f;
            bool run = d.status == "running";

            if (d.status != lastStatus || !Mathf.Approximately(k, lastSpeed))
            {
                lastStatus = d.status;
                lastSpeed = k;
                SetRunning(run, k);
                UnityEngine.Debug.Log($"{deviceId}: {d.status} (x{k})");
            }

            if (statusText)
                statusText.text =
                    $"{deviceId}\n" +
                    $"STATUS: {(run ? "RUNNING" : d.status.ToUpper())}\n" +
                    $"SPEED: x{(run ? k : 0f):0.0}\n" +
                    $"DATA: {data.updated_at}";
            return;
        }

        if (!warnedMissing)
        {
            warnedMissing = true;
            UnityEngine.Debug.LogWarning($"В JSON нет устройства с id \"{deviceId}\"");
        }
        if (statusText) statusText.text = "NO DATA";
    }

    void SetRunning(bool run, float k)
    {
        foreach (var a in anims)
        {
            foreach (AnimationState s in a) s.speed = run ? k : 0f;
        }
        foreach (var an in animators) an.speed = run ? k : 0f;
    }
}
