using UnityEngine;
using UnityEngine.UI;

namespace SlotGame
{
    /// <summary>Reflows the scene for portrait while keeping animation coordinates local to the cabinet.</summary>
    public sealed class RailwayLayout : MonoBehaviour
    {
        public Canvas canvas;
        public SlotController game;
        public RectTransform menuContent;
        public RectTransform menuHero;
        public RectTransform resultCard;
        public RectTransform[] modalContents;
        private int lastWidth;
        private int lastHeight;

        private void Start() => Apply();
        private void Update()
        {
            if (lastWidth != Screen.width || lastHeight != Screen.height)
                Apply();
        }

        private static void Move(Transform parent, string name, float x, float y, float w = 0, float h = 0)
        {
            // Label names can contain slashes, which Transform.Find would interpret as a path.
            foreach (Transform target in parent)
            {
                if (target.name != name)
                    continue;
                var child = (RectTransform)target;
                child.anchoredPosition = new Vector2(x, y);
                if (w > 0 && h > 0)
                    child.sizeDelta = new Vector2(w, h);
                return;
            }
        }

        public void Apply() => ApplyForSize(Screen.width, Screen.height);

        public void ApplyForSize(int pixelWidth, int pixelHeight)
        {
            lastWidth = pixelWidth;
            lastHeight = pixelHeight;
            float aspect = pixelWidth / (float)Mathf.Max(1, pixelHeight);
            bool portrait = aspect < 1;
            canvas.worldCamera.fieldOfView = portrait ? 62 : 44;
            float width = portrait ? 800 : 1280;
            float height = width / Mathf.Max(.3f, aspect);
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.referenceResolution = new Vector2(width, portrait ? 1400 : 800);
            scaler.matchWidthOrHeight = 0;
            float top = height / 2;
            var hud = game.hud.transform;
            Move(hud, "HUD background", 0, top - (portrait ? 110 : 62), width - 36, portrait ? 190 : 104);
            Move(hud, "CREDIT BALANCE", portrait ? -210 : -424, top - 38, 230, 26);
            game.credits.rectTransform.anchoredPosition = new Vector2(portrait ? -210 : -424, top - 76);
            Move(hud, "LAST WIN", portrait ? 210 : 235, top - 38, 180, 26);
            game.lastWin.rectTransform.anchoredPosition = new Vector2(portrait ? 210 : 235, top - 76);
            game.betButton.GetComponent<RectTransform>().sizeDelta = new Vector2(215, portrait ? 90 : 58);
            game.previousBetButton.GetComponent<RectTransform>().sizeDelta = game.nextBetButton.GetComponent<RectTransform>().sizeDelta = Vector2.one * (portrait ? 90 : 48);
            game.betButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(portrait ? -55 : -65, top - (portrait ? 151 : 61));
            game.previousBetButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(portrait ? -205 : -212, top - (portrait ? 151 : 61));
            game.nextBetButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(portrait ? 95 : 82, top - (portrait ? 151 : 61));
            game.resetButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(portrait ? 260 : 495, top - (portrait ? 151 : 61));
            game.resetButton.GetComponent<RectTransform>().sizeDelta = new Vector2(portrait ? 165 : 176, portrait ? 90 : 58);
            Move(hud, "Journey progress strip", 0, top - (portrait ? 226 : 137), portrait ? 750 : 780, 38);
            game.challengeProgress.rectTransform.anchoredPosition = new Vector2(0, top - (portrait ? 226 : 137));
            Move(hud, "Status backdrop", 0, -top + (portrait ? 170 : 77), portrait ? 750 : 820, 48);
            game.status.rectTransform.anchoredPosition = new Vector2(0, -top + (portrait ? 170 : 77));
            game.status.fontSize = portrait ? 24 : 22;
            game.helpButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(-180, -top + (portrait ? 70 : 30));
            game.menuButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(180, -top + (portrait ? 70 : 30));
            game.helpButton.GetComponent<RectTransform>().sizeDelta = game.menuButton.GetComponent<RectTransform>().sizeDelta = new Vector2(portrait ? 300 : 260, portrait ? 90 : 44);
            Move(hud, "SOUND ON", portrait ? 205 : width / 2 - 130, top - (portrait ? 295 : 137), portrait ? 280 : 200, portrait ? 90 : 36);
            Move(hud, "AUDIO", portrait ? -205 : -width / 2 + 115, top - (portrait ? 295 : 137), portrait ? 280 : 180, portrait ? 90 : 36);
            game.muteLabel.fontSize = portrait ? 26 : 21;
            hud.Find("AUDIO").GetComponentInChildren<Text>().fontSize = portrait ? 26 : 21;
            game.view.standingPosition = new Vector2(portrait ? -45 : 0, portrait ? -40 : -27.5f);
            game.view.standingScale = portrait ? 1.10f : Mathf.Min(.84f, (height - 275) / 624);
            game.view.closeScale = portrait ? 1.18f : 1.30f;
            Move(canvas.transform, "Shadow", game.view.standingPosition.x, game.view.standingPosition.y - 312 * game.view.standingScale - 10, 550 * game.view.standingScale, 22);
            if (!Application.isPlaying || game.State == GameState.Ready || game.State == GameState.Menu)
            {
                game.view.cabinet.anchoredPosition = game.view.standingPosition;
                game.view.cabinet.localScale = Vector3.one * game.view.standingScale;
            }
            menuContent.anchoredPosition = portrait ? new Vector2(0, -225) : new Vector2(-295, 0);
            menuContent.localScale = Vector3.one * (portrait ? 1 : Mathf.Min(1, (height - 32) / 650));
            Move(menuContent, "Counter glass", 0, portrait ? -25 : 0, 590, portrait ? 760 : 650);
            Move(menuContent, "NORMAL PLAY", 0, portrait ? -38 : -42, 430, portrait ? 90 : 64);
            Move(menuContent, "FIVE-SPIN JOURNEY", 0, portrait ? -144 : -119, 430, portrait ? 90 : 64);
            Move(menuContent, "500 credits  /  5 spins  /  25 per spin", 0, portrait ? -208 : -170);
            Move(menuContent, "HOW TO PLAY", -113, portrait ? -272 : -227, 210, portrait ? 90 : 50);
            Move(menuContent, "SETTINGS", 113, portrait ? -272 : -227, 210, portrait ? 90 : 50);
            Move(menuContent, "SIMULATED CREDITS  /  NO REAL MONEY", 0, portrait ? -355 : -292);
            menuHero.anchoredPosition = portrait ? new Vector2(0, 365) : new Vector2(285, -10);
            menuHero.localScale = Vector3.one * (portrait ? .77f : Mathf.Min(.94f, (height - 80) / 650));
            // Stretch only overlay backdrops. Their ticket contents keep their own readable proportions.
            foreach (CanvasGroup group in canvas.GetComponentsInChildren<CanvasGroup>(true))
            {
                var rect = group.transform as RectTransform;
                if (group.transform.parent == canvas.transform && group.GetComponent<Image>() != null)
                    rect.sizeDelta = new Vector2(width + 12, height + 12);
            }
            game.view.transitionFade.rectTransform.sizeDelta = new Vector2(width + 12, height + 12);
            if (modalContents != null)
                foreach (var contents in modalContents)
                {
                    contents.localScale = Vector3.one * Mathf.Min(portrait ? .88f : 1, (height - 40) / 660);
                    foreach (var button in contents.GetComponentsInChildren<Button>(true))
                    {
                        var image = button.targetGraphic;
                        float extra = portrait ? Mathf.Max(0, (104 - ((RectTransform)button.transform).rect.height) / 2) : 0;
                        image.raycastPadding = new Vector4(0, -extra, 0, -extra);
                    }
                }
            resultCard.localScale = Vector3.one * Mathf.Min(portrait ? .98f : 1, (height - 40) / 600);
        }
    }
}
