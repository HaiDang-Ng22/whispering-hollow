using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using BenVang.Core;
using BenVang.Player;

namespace BenVang.UI
{
    public sealed class BenVangUIManager : MonoBehaviour
    {
        private BenVangHUDView hudView;
        private BenVangJournalView journalView;
        private BenVangRadioView radioView;
        private BenVangMenuAndScreensView menuScreensView;
        private PlayerInteractor interactor;

        public void Initialize(PlayerInteractor playerInteractor)
        {
            interactor = playerInteractor;
            EnsureEventSystem();

            var canvasGo = new GameObject("BenVang_UICanvas");
            canvasGo.transform.SetParent(transform, false);

            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;

            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            canvasGo.AddComponent<GraphicRaycaster>();

            hudView = gameObject.AddComponent<BenVangHUDView>();
            hudView.Build(canvasGo.transform);

            journalView = gameObject.AddComponent<BenVangJournalView>();
            journalView.Build(canvasGo.transform);

            radioView = gameObject.AddComponent<BenVangRadioView>();
            radioView.Build(canvasGo.transform);

            menuScreensView = gameObject.AddComponent<BenVangMenuAndScreensView>();
            menuScreensView.Build(canvasGo.transform);
        }

        private void EnsureEventSystem()
        {
            if (FindFirstObjectByType<EventSystem>() != null) return;
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<InputSystemUIInputModule>();
        }

        private void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;

            if (hudView != null) hudView.Refresh(gm, interactor);
            if (journalView != null) journalView.Refresh(gm);
            if (radioView != null) radioView.Refresh(gm);
            if (menuScreensView != null) menuScreensView.Refresh(gm);
        }
    }
}
