using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;
using static System.Net.Mime.MediaTypeNames;

namespace UnityFactorySceneHDRP
{
    [ExecuteAlways]
    public class CustomSplineAnimate : MonoBehaviour
    {
        [System.Serializable]
        private struct StopPoint
        {
            public float time;
            public float duration;
            public Animation robotArmAnimation;
        }

        public static readonly List<CustomSplineAnimate> All = new List<CustomSplineAnimate>();

        [SerializeField] private SplineContainer _spline;
        [SerializeField] private float _duration;
        [SerializeField] private float _startOffset;
        [SerializeField] private StopPoint[] _stopPoints;
        [Tooltip("Минимальная дистанция до детали впереди (доля длины сплайна)")]
        [SerializeField, Range(0f, 0.2f)] private float _minGap = 0.04f;

        [Header("Preview")]
        [SerializeField, Range(0, 1)] private float _previewTime;

        private Transform _transform;
        private float _time = 0;

        public SplineContainer Spline => _spline;
        public void SetStart(float t) { _startOffset = t; }

        private void Awake()
        {
            if (UnityEngine.Application.isPlaying)
            {
                _transform = transform;
                _time += _startOffset;
            }
        }

        private void OnEnable() { if (UnityEngine.Application.isPlaying) All.Add(this); }
        private void OnDisable() { All.Remove(this); }

        private void Start()
        {
            if (UnityEngine.Application.isPlaying && _spline != null && _duration > 0)
                StartCoroutine(Animate());
        }

        private IEnumerator Animate()
        {
            bool[] isPassed = new bool[_stopPoints.Length];
            float stopOverrun = 0;

            for (int i = 0; i < _stopPoints.Length; i++)
                if (_time > _stopPoints[i].time) isPassed[i] = true;

            while (true)
            {
                for (int i = 0; i < _stopPoints.Length; i++)
                {
                    if (_time > _stopPoints[i].time && !isPassed[i])
                    {
                        isPassed[i] = true;
                        stopOverrun = _time - _stopPoints[i].time;
                        if (_stopPoints[i].robotArmAnimation != null)
                            _stopPoints[i].robotArmAnimation.Play();
                        _time = _stopPoints[i].time;
                        SetPositionAndRotation(_time);

                        float waited = 0f;
                        while (waited < _stopPoints[i].duration)
                        {
                            waited += Time.deltaTime * GetAnimationSpeed(_stopPoints[i].robotArmAnimation);
                            yield return null;
                        }
                    }
                }

                // едем, только если впереди свободно
                if (GapAhead() > _minGap)
                {
                    _time = _time + stopOverrun + Time.deltaTime / _duration;
                    stopOverrun = 0;
                    if (_time > 1)
                    {
                        _time %= 1;
                        for (int i = 0; i < isPassed.Length; i++) isPassed[i] = false;
                    }
                }

                SetPositionAndRotation(_time);
                yield return null;
            }
        }

        // расстояние (доля сплайна) до ближайшей детали впереди по ходу
        private float GapAhead()
        {
            float min = 1f;
            foreach (var p in All)
            {
                if (p == this) continue;
                float d = p._time - _time;
                if (d < 0) d += 1f;
                // две детали в одной точке: пропускаем вперёд ту, у которой больше ID
                if (d < 0.0001f && GetInstanceID() > p.GetInstanceID()) continue;
                if (d < min) min = d;
            }
            return min;
        }

        // есть ли свободное место рядом с точкой t (для спавнера)
        public static bool IsFree(float t, float gap)
        {
            foreach (var p in All)
            {
                float d = Mathf.Abs(p._time - t);
                d = Mathf.Min(d, 1f - d);
                if (d < gap) return false;
            }
            return true;
        }

        private static float GetAnimationSpeed(Animation anim)
        {
            if (anim == null) return 1f;
            bool any = false;
            float speed = 0f;
            foreach (AnimationState s in anim)
            {
                any = true;
                speed = Mathf.Max(speed, s.speed);
            }
            return any ? speed : 1f;
        }

        private void SetPositionAndRotation(float time)
        {
            Vector3 position = _spline.EvaluatePosition(time);
            float3 tangent = _spline.EvaluateTangent(time);

            _transform.position = position;
            _transform.rotation = Quaternion.LookRotation(tangent, Vector3.up);
        }

#if UNITY_EDITOR
		private void Update()
		{
			if (!UnityEngine.Application.isPlaying && _spline != null)
			{
				if (_transform == null) _transform = transform;
				SetPositionAndRotation(_previewTime);
			}
		}
#endif
    }
}