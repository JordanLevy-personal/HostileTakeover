using HostileTakeover.Runtime;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace HostileTakeover.UI
{
    public sealed class RunHudPresenter : MonoBehaviour
    {
        private const int FontSize = 24;

        private CapitalWallet _capitalWallet;
        private RunStateController _runStateController;
        private Font _font;
        private Text _capitalText;
        private Text _waveText;
        private Text _timerText;
        private GameObject _shopPanel;
        private Button _nextWaveButton;

        public void Initialize(CapitalWallet capitalWallet, RunStateController runStateController)
        {
            Unsubscribe();

            _capitalWallet = capitalWallet;
            _runStateController = runStateController;

            EnsureUi();

            if (_capitalWallet != null)
            {
                _capitalWallet.CapitalChanged += HandleCapitalChanged;
            }

            if (_runStateController != null)
            {
                _runStateController.WaveChanged += HandleWaveChanged;
                _runStateController.RemainingTimeChanged += HandleRemainingTimeChanged;
                _runStateController.StateChanged += HandleStateChanged;
            }

            _nextWaveButton.onClick.RemoveAllListeners();
            _nextWaveButton.onClick.AddListener(HandleNextWaveClicked);

            RefreshAll();
        }

        private void OnDestroy()
        {
            Unsubscribe();
        }

        private void HandleNextWaveClicked()
        {
            _runStateController?.StartNextWave();
        }

        private void HandleCapitalChanged(int capital)
        {
            if (_capitalText != null)
            {
                _capitalText.text = $"Capital: {capital}";
            }
        }

        private void HandleWaveChanged(int wave)
        {
            if (_waveText != null)
            {
                _waveText.text = $"Wave: {wave}";
            }
        }

        private void HandleRemainingTimeChanged(float remainingTime)
        {
            if (_timerText != null)
            {
                _timerText.text = $"Timer: {Mathf.CeilToInt(remainingTime)}";
            }
        }

        private void HandleStateChanged(RunState runState)
        {
            if (_shopPanel != null)
            {
                _shopPanel.SetActive(runState == RunState.Shop);
            }
        }

        private void RefreshAll()
        {
            HandleCapitalChanged(_capitalWallet != null ? _capitalWallet.CurrentCapital : 0);
            HandleWaveChanged(_runStateController != null ? _runStateController.CurrentWave : 0);
            HandleRemainingTimeChanged(_runStateController != null ? _runStateController.RemainingWaveTime : 0f);
            HandleStateChanged(_runStateController != null ? _runStateController.CurrentState : RunState.Boot);
        }

        private void EnsureUi()
        {
            if (_font == null)
            {
                _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            if (_font == null)
            {
                _font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }

            var canvas = GetComponent<Canvas>();
            if (canvas == null)
            {
                canvas = gameObject.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 100;
            }

            if (GetComponent<CanvasScaler>() == null)
            {
                var scaler = gameObject.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920f, 1080f);
            }

            if (GetComponent<GraphicRaycaster>() == null)
            {
                gameObject.AddComponent<GraphicRaycaster>();
            }

            EnsureEventSystem();

            _capitalText ??= CreateLabel("CapitalText", new Vector2(16f, -16f), TextAnchor.UpperLeft);
            _waveText ??= CreateLabel("WaveText", new Vector2(16f, -50f), TextAnchor.UpperLeft);
            _timerText ??= CreateLabel("TimerText", new Vector2(16f, -84f), TextAnchor.UpperLeft);
            _shopPanel ??= CreateShopPanel();
        }

        private Text CreateLabel(string objectName, Vector2 anchoredPosition, TextAnchor alignment)
        {
            var labelObject = new GameObject(objectName, typeof(RectTransform), typeof(Text));
            labelObject.transform.SetParent(transform, false);

            var label = labelObject.GetComponent<Text>();
            label.font = _font;
            label.fontSize = FontSize;
            label.alignment = alignment;
            label.color = Color.white;

            var rectTransform = label.rectTransform;
            rectTransform.anchorMin = new Vector2(0f, 1f);
            rectTransform.anchorMax = new Vector2(0f, 1f);
            rectTransform.pivot = new Vector2(0f, 1f);
            rectTransform.anchoredPosition = anchoredPosition;
            rectTransform.sizeDelta = new Vector2(420f, 30f);

            return label;
        }

        private GameObject CreateShopPanel()
        {
            var panelObject = new GameObject("ShopPanel", typeof(RectTransform), typeof(Image));
            panelObject.transform.SetParent(transform, false);

            var panelImage = panelObject.GetComponent<Image>();
            panelImage.color = new Color(0.06f, 0.08f, 0.12f, 0.92f);

            var panelRect = panelObject.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.pivot = new Vector2(0.5f, 0.5f);
            panelRect.anchoredPosition = Vector2.zero;
            panelRect.sizeDelta = new Vector2(640f, 420f);

            CreatePanelText(panelObject.transform, "ShopTitle", "Market Close", new Vector2(0f, -36f), 34, TextAnchor.UpperCenter);
            CreatePanelText(panelObject.transform, "ArmamentsLabel", "Armaments (Phase 4)", new Vector2(0f, -124f), 26, TextAnchor.UpperCenter);
            CreatePanelText(panelObject.transform, "InvestmentsLabel", "Investments (Phase 4)", new Vector2(0f, -204f), 26, TextAnchor.UpperCenter);

            _nextWaveButton = CreateButton(panelObject.transform, "NextWaveButton", "Next Wave", new Vector2(0f, -308f));
            panelObject.SetActive(false);
            return panelObject;
        }

        private void CreatePanelText(Transform parent, string objectName, string content, Vector2 anchoredPosition, int fontSize, TextAnchor alignment)
        {
            var textObject = new GameObject(objectName, typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(parent, false);

            var text = textObject.GetComponent<Text>();
            text.font = _font;
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = Color.white;
            text.text = content;

            var rectTransform = text.rectTransform;
            rectTransform.anchorMin = new Vector2(0.5f, 1f);
            rectTransform.anchorMax = new Vector2(0.5f, 1f);
            rectTransform.pivot = new Vector2(0.5f, 1f);
            rectTransform.anchoredPosition = anchoredPosition;
            rectTransform.sizeDelta = new Vector2(560f, 40f);
        }

        private Button CreateButton(Transform parent, string objectName, string labelText, Vector2 anchoredPosition)
        {
            var buttonObject = new GameObject(objectName, typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);

            var image = buttonObject.GetComponent<Image>();
            image.color = new Color(0.16f, 0.54f, 0.4f, 1f);

            var button = buttonObject.GetComponent<Button>();
            button.targetGraphic = image;

            var buttonRect = buttonObject.GetComponent<RectTransform>();
            buttonRect.anchorMin = new Vector2(0.5f, 1f);
            buttonRect.anchorMax = new Vector2(0.5f, 1f);
            buttonRect.pivot = new Vector2(0.5f, 1f);
            buttonRect.anchoredPosition = anchoredPosition;
            buttonRect.sizeDelta = new Vector2(220f, 60f);

            var labelObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
            labelObject.transform.SetParent(buttonObject.transform, false);

            var label = labelObject.GetComponent<Text>();
            label.font = _font;
            label.fontSize = 24;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = Color.white;
            label.text = labelText;

            var labelRect = label.rectTransform;
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;

            return button;
        }

        private static void EnsureEventSystem()
        {
            if (FindFirstObjectByType<EventSystem>() != null)
            {
                return;
            }

            var eventSystemObject = new GameObject("EventSystem");
            eventSystemObject.AddComponent<EventSystem>();
            eventSystemObject.AddComponent<StandaloneInputModule>();
        }

        private void Unsubscribe()
        {
            if (_capitalWallet != null)
            {
                _capitalWallet.CapitalChanged -= HandleCapitalChanged;
            }

            if (_runStateController != null)
            {
                _runStateController.WaveChanged -= HandleWaveChanged;
                _runStateController.RemainingTimeChanged -= HandleRemainingTimeChanged;
                _runStateController.StateChanged -= HandleStateChanged;
            }
        }
    }
}
