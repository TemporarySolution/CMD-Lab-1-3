using System;
using System.Collections;
using System.Diagnostics;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

public class MachineDataPoller : MonoBehaviour
{
    public string url = "https://karasevv.com/test/mt_data.json";
    public float intervalSeconds = 5f;
    public TMP_Text output;                 // необязательно

    public CncMachine Current { get; private set; }
    public event Action<CncMachine> OnData; // сюда потом подпишется сцена

    void OnEnable() => StartCoroutine(Loop());

    IEnumerator Loop()
    {
        var wait = new WaitForSeconds(intervalSeconds);
        while (true)
        {
            using var req = UnityWebRequest.Get(url);
            req.timeout = 10;
            yield return req.SendWebRequest();

            if (req.result != UnityWebRequest.Result.Success)
                UnityEngine.Debug.LogWarning($"Ошибка запроса: {req.error}");
            else
            {
                try
                {
                    Current = JsonUtility.FromJson<MachineRoot>(req.downloadHandler.text).cnc_machine;
                    Show(Current);
                    OnData?.Invoke(Current);
                }
                catch (Exception e) { UnityEngine.Debug.LogError($"Ошибка парсинга: {e.Message}"); }
            }
            yield return wait;
        }
    }

    void Show(CncMachine m)
    {
        string Line(string n, Axis a) =>
            $"{n}: {a.current_position} {a.units} [{a.min_position}..{a.max_position}]" +
            (a.current_position < a.min_position || a.current_position > a.max_position ? "  ВНЕ ДИАПАЗОНА" : "");

        string text =
            $"{m.machine_id} ({m.model}) — {m.status}\n" +
            $"{Line("X", m.axes.x)}\n{Line("Y", m.axes.y)}\n{Line("Z", m.axes.z)}\n" +
            $"{Line("A", m.axes.a)}\n{Line("C", m.axes.c)}\n" +
            $"Шпиндель: {m.spindle.speed} {m.spindle.units}\n" +
            $"Инструмент: {m.tool_changer.current_tool} ({m.tool_changer.position})\n" +
            $"Время данных: {m.timestamp}";

        UnityEngine.Debug.Log(text);
        if (output) output.text = text;
    }
}