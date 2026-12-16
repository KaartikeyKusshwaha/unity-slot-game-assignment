using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.UI;
using SlotGame;

public static partial class ProjectBuilder
{
    static readonly Color paper = new Color(.985f, .925f, .97f);
    static readonly Color brass = new Color(.91f, .58f, .74f);
    static readonly Color wine = new Color(.30f, .055f, .25f);
    static readonly Color coal = new Color(.065f, .025f, .12f);

    static void Place(RectTransform rect, float x, float y, float width, float height)
    {
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(width, height);
    }

    static Text Display(string text, Transform parent, float x, float y, float w, float h, int size)
    {
        Text label = Label(text, parent, x, y, w, h, size, paper);
        label.font = AssetDatabase.LoadAssetAtPath<Font>("Assets/UI/LoungeDisplay.ttf");
        label.fontStyle = FontStyle.Normal;
        foreach (var shadow in label.GetComponents<Shadow>())
            Object.DestroyImmediate(shadow);
        return label;
    }

    static Button TicketButton(string text, Transform parent, float x, float y, float w, float h,
        UnityEngine.Events.UnityAction action, bool primary = false)
    {
        var image = Pic(text, parent, x, y, w, h, primary ? brass : new Color(.18f, .075f, .25f), rounded);
        image.raycastTarget = true;
        var button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        var colors = button.colors;
        colors.highlightedColor = new Color(1.12f, 1.10f, 1.04f);
        colors.pressedColor = new Color(.78f, .74f, .66f);
        colors.selectedColor = new Color(1.15f, 1.10f, .90f);
        button.colors = colors;
        UnityEventTools.AddPersistentListener(button.onClick, action);
        Label(text, image.transform, 0, 0, w - 26, h - 8, primary ? 26 : 24, primary ? coal : paper);
        var motion = image.gameObject.AddComponent<ButtonMotion>();
        motion.config = presentation;
        motion.audioPlayer = audio;
        return button;
    }

    static void Ticket(Transform parent, float width, float height)
    {
        Pic("Ticket shadow", parent, 8, -10, width, height, new Color(0, 0, 0, .3f), rounded);
        Pic("Ticket paper", parent, 0, 0, width, height, paper, rounded);
        Pic("Top brass rule", parent, 0, height / 2 - 20, width - 40, 2, brass);
        Pic("Bottom brass rule", parent, 0, -height / 2 + 20, width - 40, 2, brass);
        for (int i = 0; i < 23; i++)
            Pic("Ticket perforation", parent, -width / 2 + 30 + i * (width - 60) / 22, -height / 2 + 100, 9, 2, new Color(.5f, .42f, .32f, .5f));
    }

    static void ApplyRailwayTheme(SlotController game, Canvas canvas, RectTransform scenery,
        RectTransform cabinet, RectTransform hud, CanvasGroup menu, CabinetView view, RectTransform rewardCard)
    {
        // Retain the supplied atmosphere texture; build the room from lit geometry.
        Object.DestroyImmediate(scenery.Find("Illustrated casino room").gameObject);
        var atmosphere = scenery.Find("Supplied atmosphere gradient").GetComponent<Image>();
        atmosphere.color = new Color(.60f, .25f, .85f, .055f);
        canvas.transform.Find("Floor").gameObject.SetActive(false);
        canvas.planeDistance = 1;
        BuildLounge3D(canvas.worldCamera);
        // Reduce zoom to keep the complete physical cabinet and touch controls in view.
        view.standingScale = .84f;
        view.standingPosition = new Vector2(0, -20);
        view.closeScale = 1.30f;
        cabinet.localScale = Vector3.one * view.standingScale;
        cabinet.Find("THE LUCKY LINE").GetComponent<Text>().text = "THE MIDNIGHT EXPRESS";
        cabinet.Find("or SPACE").GetComponent<Text>().text = "DRAG / TAP";
        cabinet.Find("PULL").GetComponent<Text>().fontSize = 18;
        var originalButton = game.leverButton;
        Object.DestroyImmediate(originalButton);
        Object.DestroyImmediate(cabinet.Find("Lever pivot/Pull lever").gameObject);
        // Both pieces share the mounting pivot, so the knob cannot separate from the shaft.
        Pic("Lever shaft", view.lever, 0, 55, 18, 110, Color.white,
            Crop("slot-machine2", new Rect(705, 58, 28, 176), "RailwayLeverShaft")).preserveAspect = true;
        view.leverTip = Pic("Lever knob", view.lever, 0, 139, 57, 58, Color.white,
            Crop("slot-machine2", new Rect(673, 234, 92, 94), "RailwayLeverKnob"));
        view.leverTip.preserveAspect = false;
        view.loweredKnob = Crop("slot-machine3", new Rect(673, 0, 92, 60), "SuppliedLoweredLever");
        var hit = Pic("Lever touch area", cabinet, 325, -62, 142, 246, Color.clear);
        hit.raycastTarget = true;
        var pull = hit.gameObject.AddComponent<Button>();
        pull.targetGraphic = hit;
        pull.transition = Selectable.Transition.None;
        UnityEventTools.AddPersistentListener(pull.onClick, game.Spin);
        game.leverButton = pull;
        hit.gameObject.AddComponent<LeverInput>().game = game;
        Object.DestroyImmediate(hud.Find("Casino coin stack").gameObject);
        hud.Find("HUD background").GetComponent<Image>().color = new Color(.065f, .025f, .12f, .98f);
        var contactShadow = canvas.transform.Find("Shadow");
        contactShadow.SetParent(hud, false);
        contactShadow.SetAsFirstSibling();
        canvas.transform.Find("SOUND ON").SetParent(hud, false);
        canvas.transform.Find("AUDIO").SetParent(hud, false);
        // Rebuild the title as a quiet ticket counter beside the original cabinet art.
        while (menu.transform.childCount > 0)
            Object.DestroyImmediate(menu.transform.GetChild(0).gameObject);
        menu.GetComponent<Image>().color = new Color(.045f, .02f, .085f, .65f);
        var menuContent = Rect("Ticket counter", menu.transform, -295, 0, 600, 680);
        Pic("Counter glass", menuContent, 0, 0, 590, 650, new Color(.045f, .02f, .085f, .70f), rounded);
        Pic("Counter brass rule", menuContent, 0, 325, 530, 2, brass);
        Label("THE RAILWAY LOUNGE", menuContent, 0, 268, 560, 32, 20, brass);
        Display("The Midnight\nExpress", menuContent, 0, 156, 570, 190, 69);
        Label("A little luck. A memorable journey.", menuContent, 0, 38, 550, 38, 24, paper);
        TicketButton("NORMAL PLAY", menuContent, 0, -42, 430, 64, game.Play, true);
        var challengeButton = TicketButton("FIVE-SPIN JOURNEY", menuContent, 0, -119, 430, 64, game.PlayChallenge);
        game.challengeMenuLabel = challengeButton.GetComponentInChildren<Text>();
        Label("500 credits  /  5 spins  /  25 per spin", menuContent, 0, -170, 510, 30, 24, brass);
        TicketButton("HOW TO PLAY", menuContent, -113, -227, 210, 50, game.ShowHelp);
        TicketButton("SETTINGS", menuContent, 113, -227, 210, 50, game.ShowSettings);
        Label("SIMULATED CREDITS  /  NO REAL MONEY", menuContent, 0, -292, 570, 28, 18, new Color(.66f, .67f, .64f));
        var hero = Rect("Menu cabinet display", menu.transform, 285, -10, 520, 650);
        Pic("Menu cabinet shadow", hero, 0, -265, 420, 26, new Color(0, 0, 0, .5f), rounded);
        Pic("Original cabinet", hero, 0, 15, 470, 535, Color.white, Crop("slot-machine1", new Rect(137, 0, 615, 624), "SuppliedMenuCabinet")).preserveAspect = true;
        for (int i = 0; i < 3; i++)
            Pic("Menu symbol", hero, -124 + i * 98, -14, 65, 80, Color.white, game.config.symbols[i]).preserveAspect = true;
        // A paper reward ticket presents both the symbols and the amount actually awarded.
        foreach (Transform child in rewardCard)
            if (child.name == "Supplied popup frame")
                child.GetComponent<Image>().color = new Color(.78f, .62f, .85f, .17f);
        var paperBacking = Pic("Reward ticket", rewardCard, 0, 0, 690, 450, paper, rounded);
        paperBacking.transform.SetAsFirstSibling();
        foreach (Text text in rewardCard.GetComponentsInChildren<Text>())
        {
            text.color = wine;
            foreach (var shadow in text.GetComponents<Shadow>())
                Object.DestroyImmediate(shadow);
        }
        rewardCard.Find("BINGO!").GetComponent<Text>().text = "WINNING TICKET";
        rewardCard.Find("BINGO!").GetComponent<Text>().fontSize = 36;
        game.rewardLabel.fontSize = 24;
        Place(game.rewardLabel.rectTransform, 0, 103, 640, 36);
        Place(game.effects.rewardAmount.rectTransform, 0, -17, 620, 90);
        game.effects.rewardAmount.fontSize = 68;
        Place(rewardCard.Find("CREDITS").GetComponent<RectTransform>(), 0, -78, 600, 30);
        game.winningSymbols = new Image[3];
        for (int i = 0; i < 3; i++)
            game.winningSymbols[i] = Pic("Winning symbol", rewardCard, -58 + i * 58, 54, 38, 40, Color.white, game.config.symbols[0]);
        game.collectButton.GetComponentInChildren<Text>().color = paper;
        game.resetDescription = game.resetPanel.transform.Find("Replace your balance with 1,000 credits.").GetComponent<Text>();
        game.resetDescription.fontSize = 21;
        // Journey results have their own overlay so input stays locked after spin five.
        var results = Overlay("Journey results", canvas.transform);
        game.challengeResults = results.gameObject;
        var resultCard = Rect("Journey ticket", results.transform, 0, 0, 720, 600);
        Ticket(resultCard, 720, 600);
        Label("THE MIDNIGHT EXPRESS", resultCard, 0, 245, 650, 36, 18, wine);
        var title = Display("Journey complete", resultCard, 0, 167, 660, 90, 46);
        title.color = wine;
        game.challengeSummary = Label("", resultCard, 0, 20, 650, 210, 25, coal);
        TicketButton("PLAY AGAIN", resultCard, -157, -224, 280, 58, game.ReplayChallenge, true);
        TicketButton("MENU", resultCard, 157, -224, 280, 58, game.MainMenu);
        results.gameObject.SetActive(false);
        game.bet.fontSize = 24;
        game.helpButton.GetComponentInChildren<Text>().fontSize = 24;
        game.menuButton.GetComponentInChildren<Text>().fontSize = 24;
        Pic("Journey progress strip", hud, 0, 260, 780, 38, new Color(.065f, .025f, .12f, .98f), rounded);
        game.challengeProgress = Label("NORMAL PLAY", hud, 0, 260, 740, 32, 21, brass);
        var layout = game.gameObject.AddComponent<RailwayLayout>();
        layout.canvas = canvas;
        layout.game = game;
        layout.menuContent = menuContent;
        layout.menuHero = hero;
        layout.resultCard = resultCard;
        layout.modalContents = new RectTransform[4];
        var panels = new[] { game.helpPanel, game.settingsPanel, game.resetPanel, game.exitPanel };
        for (int i = 0; i < panels.Length; i++)
        {
            var contents = Rect("Dialog contents", panels[i].transform, 0, 0, 1280, 800);
            var children = new System.Collections.Generic.List<Transform>();
            foreach (Transform child in panels[i].transform)
                if (child != contents)
                    children.Add(child);
            foreach (Transform child in children)
                child.SetParent(contents, false);
            layout.modalContents[i] = contents;
        }
        layout.Apply();
    }
}
