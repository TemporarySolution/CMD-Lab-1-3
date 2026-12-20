using UnityEngine;
using UnityFactorySceneHDRP;

public class PartSpawner : MonoBehaviour
{
    [Tooltip("Отключённая копия детали на сцене, из неё делаются клоны")]
    public CustomSplineAnimate template;
    public float interval = 4f;
    public int maxActive = 10;
    [Tooltip("Минимальная свободная дистанция на сплайне для появления новой детали")]
    public float minFreeGap = 0.05f;
    public Transform partsParent;

    float spawnTime;
    float timer;

    void Start() => spawnTime = FindNearestSplineTime();

    // находим точку сплайна, ближайшую к кубу
    float FindNearestSplineTime()
    {
        var spline = template.Spline;
        float best = 0f, bestDist = float.MaxValue;
        for (int i = 0; i < 500; i++)
        {
            float t = i / 500f;
            Vector3 p = spline.EvaluatePosition(t);
            float d = (p - transform.position).sqrMagnitude;
            if (d < bestDist) { bestDist = d; best = t; }
        }
        return best;
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer < interval) return;
        if (CustomSplineAnimate.All.Count >= maxActive) return;
        if (!CustomSplineAnimate.IsFree(spawnTime, minFreeGap)) return;

        timer = 0f;
        var clone = Instantiate(template, partsParent);   // шаблон выключен, клон тоже
        clone.SetStart(spawnTime);
        clone.gameObject.SetActive(true);
    }
}