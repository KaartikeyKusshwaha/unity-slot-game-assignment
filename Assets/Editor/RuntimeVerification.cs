using System;
using System.IO;
using System.Reflection;
using SlotGame;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class RuntimeVerification
{
    const string Running = "SlotVerification.Running";
    static int stage; static double deadline; static SlotController game;
    static bool leverPoseCaptured;
    static RuntimeVerification()
    {
        EditorApplication.update += Tick;
    }
    public static void Run()
    {
        SessionState.SetString("SlotVerification.Backup", PlayerPrefs.GetString(SaveStore.Key, ""));
        SessionState.SetString("SlotVerification.ChallengeBackup", PlayerPrefs.GetString(SaveStore.ChallengeKey, ""));
        PlayerPrefs.DeleteKey(SaveStore.ChallengeKey);
        PlayerPrefs.DeleteKey(SaveStore.Key);
        SessionState.SetBool(Running, true);
        EditorSceneManager.OpenScene("Assets/Scenes/Main.unity");
        EditorApplication.isPlaying = true;
    }
    static void Assert(bool condition, string reason) => LogicVerification.Require(condition, reason);
    static void Choose(params int[] symbols)
    {
        var session = new RoundSession(new SaveStore(), new LogicVerification.SequenceRandom(symbols), game.config.bets, game.config.payouts);
        typeof(SlotController).GetField("session", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(game, session);
        typeof(SlotController).GetField("normalSession", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(game, session);
    }
    static void Tick()
    {
        if (!SessionState.GetBool(Running, false) || !EditorApplication.isPlaying)
            return;
        try
        {
            if (deadline == 0)
                deadline = EditorApplication.timeSinceStartup + 150;
            if (EditorApplication.timeSinceStartup > deadline)
                throw new Exception("Runtime verification timed out at stage " + stage);
            game = UnityEngine.Object.FindAnyObjectByType<SlotController>();
            if (game == null || game.Session == null)
                return;
            if (stage == 2 && game.State == GameState.Pulling && !leverPoseCaptured
                && Mathf.Abs(Mathf.DeltaAngle(0, game.view.lever.localEulerAngles.z)) >= 134)
            {
                Assert(game.view.leverTip.gameObject.activeInHierarchy, "The single knob remains visible during the pull");
                ProjectBuilder.Capture("lever-pulled");
                leverPoseCaptured = true;
            }
            if (stage == 0)
            {
                Assert(game.State == GameState.Menu, "Starts at menu");
                ProjectBuilder.Capture("menu");
                ProjectBuilder.Capture("menu-mobile", 390, 844);
                Choose(3, 3, 3);
                game.Play();
                game.Play();
                stage = 1;
            }
            else if (stage == 1 && game.State == GameState.Ready)
            {
                ProjectBuilder.Capture("standing-view");
                ProjectBuilder.Capture("standing-mobile", 390, 844);
                game.leverButton.onClick.Invoke();
                game.Spin();
                game.ChangeBet();
                game.MainMenu();
                Assert(game.Session.Data.credits == 990 && game.Session.Data.betIndex == 0 && !game.leverButton.interactable, "Input lock");
                stage = 2;
            }
            else if (stage == 2 && game.State == GameState.ZoomingIn)
            {
                Assert(leverPoseCaptured, "The full pull is visible before zoom starts");
                Assert(Quaternion.Angle(Quaternion.identity, game.view.lever.localRotation) < 1, "The handle returns before zoom starts");
                Assert(game.view.leverTip.transform.parent == game.view.lever, "Knob stays attached to the rotating lever");
                Assert(game.view.lever.GetComponentsInChildren<UnityEngine.UI.Image>(true).Length == 2, "Single knob and shaft without a hinge overlay");
                ProjectBuilder.Capture("lever-zoom");
                stage = 3;
            }
            else if (stage == 3 && game.State == GameState.Spinning)
            {
                ProjectBuilder.Capture("reel-closeup");
                stage = 4;
            }
            else if (stage == 4 && game.State == GameState.AwaitingCollect)
            {
                Assert(leverPoseCaptured, "A fully pulled single-handle pose was verified");
                Assert(game.Session.Data.credits == 990 && game.Session.Data.pendingPayout == 250, "Pending reward remains uncredited");
                foreach (var reel in game.reels)
                    Assert(reel.Current == 3, "Exact reel landing");
                Assert(game.audioPlayer.RevealCount == 3, "Exactly three reveal accents");
                Assert(game.audioPlayer.ReelTickCount > 10, "Travel-synchronized reel ticks");
                Assert(game.audioPlayer.CountTickCount >= 5, "Payout count-up ticks");
                Assert(!game.audioPlayer.ReelLoopPlaying, "Motor loop stops before collect");
                ProjectBuilder.Capture("collect-reward");
                game.CollectReward();
                game.CollectReward();
                Assert(game.Session.Data.credits == 1240 && !game.Session.Data.pendingRound, "Collect exactly once");
                stage = 5;
            }
            else if (stage == 5 && game.State == GameState.Ready)
            {
                Assert(Vector2.Distance(game.view.cabinet.anchoredPosition, game.view.standingPosition) < .01f, "Standing position restored");
                ProjectBuilder.Capture("collected-standing");
                game.ToggleMute();
                Assert(new SaveStore().Load().muted, "Saved mute");
                game.SetVolume(.35f);
                Assert(Mathf.Approximately(new SaveStore().Load().volume, .35f), "Saved volume");
                Choose(0, 1, 2);
                game.Spin();
                stage = 6;
            }
            else if (stage == 6 && game.State == GameState.Ready)
            {
                Assert(game.Session.Data.credits == 1230 && !game.Session.Data.pendingRound, "Automatic loss return");
                ProjectBuilder.Capture("loss-return");
                game.ToggleMotion();
                Assert(game.Session.Data.reducedMotion, "Reduced motion");
                game.Spin();
                stage = 7;
            }
            else if (stage == 7 && game.State == GameState.Ready)
            {
                Assert(game.Session.Data.credits == 1220 && !game.Session.Data.pendingRound, "Reduced-motion loss flow");
                game.ConfirmReset();
                Assert(game.Session.Data.credits == 1000, "Reset");
                game.MainMenu();
                stage = 8;
            }
            else if (stage == 8 && game.State == GameState.Menu)
            {
                var challenge = new RoundSession(new SaveStore(SaveStore.ChallengeKey, true), new LogicVerification.SequenceRandom(0, 1, 2), new[] { 25 }, game.config.payouts);
                typeof(SlotController).GetField("challengeSession", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(game, challenge);
                game.PlayChallenge();
                stage = 9;
            }
            else if (stage == 9 && game.State == GameState.Ready)
            {
                Assert(game.Session.Data.credits == 500 && game.Session.Data.challengeMode && game.bet.text == "BET  25", "Fresh challenge and fixed stake");
                ProjectBuilder.Capture("journey-start");
                game.Spin();
                stage = 10;
            }
            else if (stage == 10 && game.State == GameState.Ready)
            {
                Assert(game.Session.Data.credits == 475 && game.Session.Data.challengeSpins == 1, "First challenge spin");
                game.MainMenu();
                Assert(game.challengeMenuLabel.text == "RESUME FIVE-SPIN JOURNEY", "Resume menu label");
                game.PlayChallenge();
                stage = 11;
            }
            else if (stage == 11 && game.State == GameState.Ready)
            {
                var lever = game.leverButton.GetComponent<LeverInput>();
                var input = new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current);
                input.pressPosition = new Vector2(200, 300);
                input.position = new Vector2(200, 290);
                lever.OnBeginDrag(input);
                lever.OnDrag(input);
                lever.OnEndDrag(input);
                Assert(game.Session.Data.credits == 475, "Cancelled short drag does not charge");
                input.position = new Vector2(200, 50);
                lever.OnBeginDrag(input);
                lever.OnDrag(input);
                Quaternion releasedPose = game.view.lever.localRotation;
                lever.OnEndDrag(input);
                Assert(Quaternion.Angle(releasedPose, game.view.lever.localRotation) < 1, "Drag continues into the pull without snapping upright");
                lever.OnEndDrag(input);
                Assert(game.Session.Data.credits == 450 && game.Session.Data.challengeSpins == 2, "Full drag charges one spin");
                stage = 12;
            }
            else if (stage >= 12 && stage < 15 && game.State == GameState.Ready)
            {
                game.Spin();
                stage++;
            }
            else if (stage == 15 && game.State == GameState.ChallengeComplete)
            {
                Assert(game.Session.Data.credits == 375 && game.Session.Data.challengeSpins == 5, "Five-spin completion");
                game.Spin();
                Assert(game.Session.Data.credits == 375 && game.challengeResults.activeSelf, "Complete challenge blocks sixth spin");
                stage = 16;
            }
            else if (stage == 16 && game.challengeResults.GetComponent<UnityEngine.CanvasGroup>().alpha >= .99f)
            {
                ProjectBuilder.Capture("journey-complete");
                game.ReplayChallenge();
                Assert(game.resetPanel.activeSelf, "Restart requires confirmation");
                game.ConfirmReset();
                stage = 17;
            }
            else if (stage == 17 && game.State == GameState.Ready && !game.resetPanel.activeSelf)
            {
                Assert(game.Session.Data.credits == 500 && game.Session.Data.challengeSpins == 0 && !game.Session.Data.pendingRound, "Confirmed restart resets challenge only");
                game.MainMenu();
                game.Play();
                Assert(game.Session.Data.credits == 1000 && !game.Session.Data.challengeMode, "Normal wallet independent");
                Finish(0, "RUNTIME PASS: challenge menu/resume, fixed stake, short drag cancellation, full drag once, five spins/results, confirmed restart and separate wallets; menu/play, attached lever, input locks, zoom, exact reel landing, pending payout, collect once, return transform, loss auto-return, reduced motion, saved volume/mute, reset/menu, three reveal accents, synchronized ticks, count-up SFX and motor cleanup.");
            }
        }
        catch (Exception error) { Finish(1, error.ToString()); }
    }
    static void Finish(int code, string report)
    {
        Directory.CreateDirectory("Artifacts");
        File.WriteAllText("Artifacts/runtime-verification.txt", report);
        string backup = SessionState.GetString("SlotVerification.Backup", "");
        if (backup == "")
            PlayerPrefs.DeleteKey(SaveStore.Key);
        else
            PlayerPrefs.SetString(SaveStore.Key, backup);
        string challengeBackup = SessionState.GetString("SlotVerification.ChallengeBackup", "");
        if (challengeBackup == "")
            PlayerPrefs.DeleteKey(SaveStore.ChallengeKey);
        else
            PlayerPrefs.SetString(SaveStore.ChallengeKey, challengeBackup);
        PlayerPrefs.Save();
        SessionState.SetBool(Running, false);
        Debug.Log(report);
        EditorApplication.Exit(code);
    }
}
