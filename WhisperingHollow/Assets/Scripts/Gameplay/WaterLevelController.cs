using System.Collections.Generic;
using UnityEngine;
using BenVang.Core;

namespace BenVang.Gameplay
{
    public sealed class WaterLevelController : MonoBehaviour
    {
        public WaterLevelState CurrentLevel { get; private set; } = WaterLevelState.Normal;

        private Transform waterSurfaceTransform;
        private Transform wallGaugeMarker;
        private readonly List<GameObject> lowWaterReveals = new List<GameObject>();
        private readonly List<GameObject> lowWaterBlockers = new List<GameObject>();
        private readonly List<GameObject> highWaterSubmergedWalkways = new List<GameObject>();

        private float currentWaterY = -0.24f;
        private float targetWaterY = -0.24f;

        public void Initialize(Transform waterMeshTransform, Transform gaugeMarker)
        {
            waterSurfaceTransform = waterMeshTransform;
            wallGaugeMarker = gaugeMarker;
            SetWaterLevel(WaterLevelState.Normal, immediate: true, silent: true);
        }

        public void RegisterLowWaterReveal(GameObject obj)
        {
            if (obj != null && !lowWaterReveals.Contains(obj)) lowWaterReveals.Add(obj);
        }

        public void RegisterHighWaterFloodedObject(GameObject obj)
        {
            if (obj != null && !highWaterSubmergedWalkways.Contains(obj)) highWaterSubmergedWalkways.Add(obj);
        }

        public float GetWaterHeight() => currentWaterY;

        public static float GetTargetHeightForState(WaterLevelState state)
        {
            switch (state)
            {
                case WaterLevelState.Low: return -0.56f;
                case WaterLevelState.High: return 0.14f;
                default: return -0.24f;
            }
        }

        public string GetDisplayLabel()
        {
            switch (CurrentLevel)
            {
                case WaterLevelState.Low: return "Nước ròng (-0.6m)";
                case WaterLevelState.High: return "Nước lớn (+0.4m)";
                default: return "Nước trung bình";
            }
        }

        public void CycleWaterLevelManual()
        {
            var next = (WaterLevelState)(((int)CurrentLevel + 1) % 3);
            if (GameManager.Instance != null) GameManager.Instance.SetFlag("ManualWaterOverride");
            SetWaterLevel(next, immediate: false, silent: false);
        }

        public void SetWaterLevel(WaterLevelState level, bool immediate = false, bool silent = false)
        {
            CurrentLevel = level;
            targetWaterY = GetTargetHeightForState(level);
            if (immediate)
            {
                currentWaterY = targetWaterY;
                ApplyWaterHeightToScene();
            }

            RefreshConditionalObjects();
            GameEvents.RaiseWaterLevelChanged(level);

            if (!silent)
            {
                string msg = level == WaterLevelState.Low
                    ? "Mực nước rút xuống ròng — bậc bến cũ và bờ bùn lộ ra."
                    : level == WaterLevelState.High
                        ? "Nước lớn tràn bờ — lối đi thấp bị ngập, đường xuồng vào rừng tràm đã thông."
                        : "Mực nước trở lại mức trung bình.";
                GameEvents.RaiseNotification("MỰC NƯỚC KÊNH", msg, 4.5f);
            }
        }

        private void RefreshConditionalObjects()
        {
            bool isLow = CurrentLevel == WaterLevelState.Low;
            foreach (var obj in lowWaterReveals)
            {
                if (obj != null) obj.SetActive(isLow);
            }

            bool isHigh = CurrentLevel == WaterLevelState.High;
            foreach (var obj in highWaterSubmergedWalkways)
            {
                if (obj != null) obj.SetActive(!isHigh);
            }

            if (wallGaugeMarker != null)
            {
                float markerY = CurrentLevel == WaterLevelState.Low ? 1.66f : (isHigh ? 2.20f : 1.94f);
                var p = wallGaugeMarker.position;
                p.y = markerY;
                wallGaugeMarker.position = p;
            }
        }

        private void Update()
        {
            if (Mathf.Abs(currentWaterY - targetWaterY) > 0.001f)
            {
                currentWaterY = Mathf.MoveTowards(currentWaterY, targetWaterY, Time.deltaTime * 0.28f);
                ApplyWaterHeightToScene();
            }
        }

        private void ApplyWaterHeightToScene()
        {
            if (waterSurfaceTransform != null)
            {
                var p = waterSurfaceTransform.position;
                p.y = currentWaterY;
                waterSurfaceTransform.position = p;
            }
        }
    }
}
