using TMPro;
using UnityEngine;
using UnityFactorySceneHDRP;

[RequireComponent(typeof(Collider))]
public class PartSink : MonoBehaviour
{
    public TMP_Text counterText;       // необязательно
    public int Count { get; private set; }

    Collider col;

    void Awake()
    {
        col = GetComponent<Collider>();
        Refresh();
    }

    void Update()
    {
        var all = CustomSplineAnimate.All;
        var b = col.bounds;
        for (int i = all.Count - 1; i >= 0; i--)
        {
            Vector3 p = all[i].transform.position;
            // проверяем только X и Z, чтобы не зависеть от высоты куба
            if (p.x >= b.min.x && p.x <= b.max.x && p.z >= b.min.z && p.z <= b.max.z)
            {
                var part = all[i];
                all.RemoveAt(i);
                Destroy(part.gameObject);
                Count++;
                Refresh();
            }
        }
    }

    void Refresh()
    {
        if (counterText) counterText.text = $"PARTS: {Count}";
    }
}
