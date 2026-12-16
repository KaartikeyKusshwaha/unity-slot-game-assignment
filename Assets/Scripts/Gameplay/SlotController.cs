using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame
{
    public enum GameState
    {
        Menu,
        Entering,
        Ready,
        Pulling,
        ZoomingIn,
        Spinning,
        Result,
        AwaitingCollect,
        Collecting,
        Returning,
        ChallengeComplete
    }

    public class SlotController : MonoBehaviour
    {
        [Header("Game configuration")]
        public SlotConfig config;
        public PresentationConfig presentation;

        [Header("Reels and game status")]
        public ReelView[] reels;
        public Text credits;
        public Text bet;
        public Text lastWin;
        public Text status;
        public Text muteLabel;
        public Text rewardLabel;

        [Header("Game controls")]
        public Button previousBetButton;
        public Button nextBetButton;
        public Button leverButton;
        public Button betButton;
        public Button resetButton;
        public Button helpButton;
        public Button menuButton;
        public Button collectButton;
        public Button motionButton;

        [Header("Panels and HUD")]
        public GameObject helpPanel;
        public GameObject resetPanel;
        public GameObject settingsPanel;
        public GameObject exitPanel;
        public GameObject hud;
        public CanvasGroup menuGroup;
        public Slider volumeSlider;
        public Text motionLabel;

        [Header("Presentation components")]
        public GameAudio audioPlayer;
        public CasinoEffects effects;
        public CabinetView view;
        public GameState State { get; private set; } = GameState.Menu;
        public RoundSession Session => session;
        private RoundSession session;
        private RoundSession normalSession;
        private RoundSession challengeSession;
        public GameObject challengeResults;
        public Text challengeSummary;
        public Text challengeProgress;
        public Text challengeMenuLabel;
        public Text resetDescription;
        public Image[] winningSymbols;
        private bool restartChallenge;
        public bool CanPull => session != null && State == GameState.Ready && !ModalOpen && leverButton.interactable;
        private int stoppedReels;
        private readonly Dictionary<CanvasGroup, int> panelTransitions = new Dictionary<CanvasGroup, int>();
        private bool settingsUpdating;
        private bool ModalOpen =>
            helpPanel.activeSelf
            || resetPanel.activeSelf
            || settingsPanel.activeSelf
            || exitPanel.activeSelf
            || (challengeResults != null && challengeResults.activeSelf);

        private void Start()
        {
            normalSession = new RoundSession(new SaveStore(), new RandomSource(), config.bets, config.payouts);
            challengeSession = new RoundSession(new SaveStore(SaveStore.ChallengeKey, true), new RandomSource(), new[] { 25 }, config.payouts);
            session = normalSession;
            for (int index = 0; index < reels.Length; index++)
                reels[index].Show(index, config.symbols);
            hud.SetActive(false);
            view.cabinet.gameObject.SetActive(false);
            menuGroup.gameObject.SetActive(true);
            menuGroup.alpha = 1;
            effects.HideReward();
            ApplySettings();
            Refresh();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
                Spin();
        }

        private void SetState(GameState state)
        {
            State = state;
            Refresh();
            if (state == GameState.Ready || state == GameState.Menu)
                GetComponent<RailwayLayout>()?.Apply();
        }
        private void Refresh()
        {
            if (session == null)
                return;
            var data = session.Data;
            credits.text = data.credits.ToString("N0");
            bet.text = data.challengeMode ? "BET  25" : "BET  " + config.bets[data.betIndex];
            lastWin.text = data.lastWin.ToString("N0");
            muteLabel.text = data.muted ? "SOUND OFF" : "SOUND ON";

            // Keep input availability derived from the state and saved round, not individual click paths.
            bool ready = State == GameState.Ready && !data.pendingRound;
            leverButton.interactable = ready && !session.ChallengeComplete && data.credits >= (data.challengeMode ? 25 : config.bets[data.betIndex]);
            betButton.interactable = ready && !data.challengeMode;
            resetButton.interactable = ready;
            helpButton.interactable = ready;
            menuButton.interactable = ready || State == GameState.ChallengeComplete;
            previousBetButton.interactable = nextBetButton.interactable = ready && !data.challengeMode;
            collectButton.interactable = State == GameState.AwaitingCollect;
            motionButton.interactable = State == GameState.Menu || ready;
            foreach (var motion in FindObjectsByType<ButtonMotion>(FindObjectsInactive.Include))
                motion.RefreshAppearance();
            if (challengeProgress != null)
                challengeProgress.text = data.challengeMode ? "FIVE-SPIN JOURNEY  /  " + data.challengeSpins + " OF 5" : "NORMAL PLAY  /  YOUR OWN PACE";
            if (challengeMenuLabel != null)
                challengeMenuLabel.text = challengeSession != null && (challengeSession.Data.challengeSpins > 0 || challengeSession.Data.pendingRound)
                    ? (challengeSession.ChallengeComplete ? "VIEW JOURNEY RESULTS" : "RESUME FIVE-SPIN JOURNEY") : "FIVE-SPIN JOURNEY";
            if (ready)
                status.text = leverButton.interactable ? "DRAG OR TAP THE LEVER  /  SPACE" : "Choose a smaller bet or reset your credits.";
        }

        private void SelectSession(RoundSession selected)
        {
            if (session != null)
            {
                normalSession.Data.muted = session.Data.muted;
                normalSession.Data.volume = session.Data.volume;
                normalSession.Data.reducedMotion = session.Data.reducedMotion;
                normalSession.Save();
            }
            session = selected;
            session.Data.muted = normalSession.Data.muted;
            session.Data.volume = normalSession.Data.volume;
            session.Data.reducedMotion = normalSession.Data.reducedMotion;
            session.Save();
            PersistSharedSettings();
            ApplySettings();
        }

        public void PlayChallenge()
        {
            if (State != GameState.Menu || ModalOpen)
                return;
            SelectSession(challengeSession);
            BeginEntry();
        }

        public void Play()
        {
            if (State != GameState.Menu || ModalOpen)
                return;
            SelectSession(normalSession);
            BeginEntry();
        }

        private void BeginEntry()
        {
            SetState(GameState.Entering);
            audioPlayer.Click();
            audioPlayer.Play(audioPlayer.entry, .7f);
            StartCoroutine(Enter());
        }
        private IEnumerator Enter()
        {
            view.cabinet.gameObject.SetActive(true);
            hud.SetActive(true);
            yield return FadePanel(menuGroup, false, presentation.entrySeconds);
            if (session.Data.pendingRound)
            {
                yield return view.SetClose(true, session.Data.reducedMotion);
                for (int i = 0; i < reels.Length; i++)
                    reels[i].Show(session.Data.result[i], config.symbols);
                yield return ShowResult();
            }
            else if (session.ChallengeComplete)
                ShowChallengeResults();
            else
                SetState(GameState.Ready);
        }

        public void Spin()
        {
            // TryBegin charges and saves the result once. Further input is rejected while this round is pending.
            if (State != GameState.Ready || ModalOpen || !session.TryBegin())
                return;
            foreach (var reel in reels)
                reel.glow.color = Color.clear;
            SetState(GameState.Pulling);
            audioPlayer.Play(audioPlayer.lever, .8f);
            StartCoroutine(Round());
        }
        private IEnumerator Round()
        {
            // Finish the visible handle swing before camera framing can move it off-screen.
            yield return view.Pull(session.Data.reducedMotion);
            SetState(GameState.ZoomingIn);
            yield return view.SetClose(true, session.Data.reducedMotion);
            SetState(GameState.Spinning);
            status.text = "WATCH THE CENTRE LINE";
            effects.Rolling = true;
            audioPlayer.StartReels();
            stoppedReels = 0;

            // The outcome was chosen before the spin; each coroutine only controls its reveal timing.
            for (int i = 0; i < reels.Length; i++)
                StartCoroutine(AnimateReel(i, session.Data.result[i]));
            yield return new WaitUntil(() => stoppedReels == reels.Length);
            audioPlayer.StopReels();
            effects.Rolling = false;
            yield return ShowResult();
        }
        private IEnumerator AnimateReel(int index, int symbol)
        {
            if (session.Data.reducedMotion)
            {
                yield return new WaitForSecondsRealtime(.2f + index * .15f);
                reels[index].Show(symbol, config.symbols);
                audioPlayer.Reveal(index);
                stoppedReels++;
                yield break;
            }
            float duration = presentation.firstStopSeconds + index * presentation.stopGapSeconds;
            yield return reels[index].Spin(symbol, config.symbols, duration - .18f, () => audioPlayer.ReelTick(index));
            audioPlayer.Reveal(index);
            yield return reels[index].Settle(config.symbols, session.Data.reducedMotion);
            stoppedReels++;
        }
        private IEnumerator ShowResult()
        {
            SetState(GameState.Result);
            int payout = session.Data.pendingPayout;
            if (payout > 0)
            {
                status.text = "THREE MATCHING SYMBOLS";
                foreach (var reel in reels)
                    reel.glow.color = new Color(1, .75f, .2f, .25f);
                audioPlayer.Play(audioPlayer.win, .8f);
                rewardLabel.text = "THREE OF A KIND  /  TICKET VALID";
                if (winningSymbols != null)
                    for (int i = 0; i < winningSymbols.Length; i++)
                        winningSymbols[i].sprite = config.symbols[session.Data.result[i]];
                yield return effects.ShowReward(payout);
                SetState(GameState.AwaitingCollect);
            }
            else
            {
                status.text = "NO MATCH";
                yield return new WaitForSeconds(presentation.lossPauseSeconds);
                session.FinishLoss();
                yield return Return();
            }
        }
        public void CollectReward()
        {
            if (State != GameState.AwaitingCollect)
                return;
            SetState(GameState.Collecting);

            // Persist the award before starting the coin animation so a repeated click cannot pay twice.
            int reward = session.Collect();
            if (reward <= 0)
                return;
            Refresh();
            audioPlayer.Play(audioPlayer.collect, .85f);
            StartCoroutine(Collection());
        }
        private IEnumerator Collection()
        {
            yield return effects.Collect();
            yield return Return();
        }
        private IEnumerator Return()
        {
            SetState(GameState.Returning);
            yield return view.SetClose(false, session.Data.reducedMotion);
            if (session.ChallengeComplete)
                ShowChallengeResults();
            else
                SetState(GameState.Ready);
        }

        public void ChangeBet()
        {
            if (State != GameState.Ready || ModalOpen)
                return;
            session.ChangeBet();
            Refresh();
        }
        public void PreviousBet()
        {
            if (State != GameState.Ready || ModalOpen)
                return;
            session.ChangeBet(-1);
            Refresh();
        }
        public void ShowHelp()
        {
            if (State == GameState.Ready || State == GameState.Menu)
                OpenPanel(helpPanel);
        }
        public void CloseHelp()
        {
            ClosePanel(helpPanel);
        }
        public void AskReset()
        {
            if (State != GameState.Ready)
                return;
            restartChallenge = session.Data.challengeMode;
            resetDescription.text = restartChallenge ? "Restart your journey with 500 credits and five spins?" : "Replace your balance with 1,000 credits?";
            OpenPanel(resetPanel);
        }

        public void ReplayChallenge()
        {
            if (State != GameState.ChallengeComplete)
                return;
            restartChallenge = true;
            resetDescription.text = "Start another five-spin journey with 500 credits?";
            OpenPanel(resetPanel);
        }

        private void ShowChallengeResults()
        {
            SetState(GameState.ChallengeComplete);
            challengeSummary.text = "500 STARTING CREDITS\n\n" + session.Data.credits.ToString("N0") + " FINAL CREDITS\n\n"
                + "BIGGEST WIN  " + session.Data.challengeBiggestWin.ToString("N0") + "    /    WINNING SPINS  " + session.Data.challengeWins + " OF 5";
            OpenPanel(challengeResults);
        }
        public void CancelReset()
        {
            ClosePanel(resetPanel);
        }
        public void ConfirmReset()
        {
            if ((State != GameState.Ready && State != GameState.ChallengeComplete) || session.Data.pendingRound)
                return;
            if (restartChallenge)
            {
                PlayerPrefs.DeleteKey(SaveStore.ChallengeKey);
                challengeSession = new RoundSession(new SaveStore(SaveStore.ChallengeKey, true), new RandomSource(), new[] { 25 }, config.payouts);
                SelectSession(challengeSession);
                challengeResults.SetActive(false);
                SetState(GameState.Ready);
            }
            else
                session.Reset(config.startingCredits);
            ClosePanel(resetPanel);
            Refresh();
        }
        public void ShowSettings()
        {
            OpenPanel(settingsPanel);
            ApplySettings();
        }
        public void CloseSettings()
        {
            ClosePanel(settingsPanel);
        }
        public void ToggleMute()
        {
            session.Data.muted = !session.Data.muted;
            session.Save();
            PersistSharedSettings();
            ApplySettings();
            Refresh();
        }
        public void SetVolume(float value)
        {
            if (settingsUpdating || session == null)
                return;
            session.Data.volume = value;
            session.Save();
            PersistSharedSettings();
            ApplySettings();
        }
        public void ToggleMotion()
        {
            if (State != GameState.Ready && State != GameState.Menu)
                return;
            session.Data.reducedMotion = !session.Data.reducedMotion;
            session.Save();
            PersistSharedSettings();
            ApplySettings();
        }
        private void PersistSharedSettings()
        {
            if (normalSession == null || session == normalSession)
                return;
            normalSession.Data.muted = session.Data.muted;
            normalSession.Data.volume = session.Data.volume;
            normalSession.Data.reducedMotion = session.Data.reducedMotion;
            normalSession.Save();
        }

        private void ApplySettings()
        {
            settingsUpdating = true;
            audioPlayer.ApplySettings(session.Data);
            volumeSlider.SetValueWithoutNotify(session.Data.volume);
            motionLabel.text = session.Data.reducedMotion ? "REDUCED MOTION: ON" : "REDUCED MOTION: OFF";
            effects.ReducedMotion = session.Data.reducedMotion;
            foreach (var motion in FindObjectsByType<ButtonMotion>(FindObjectsInactive.Include))
                motion.ReducedMotion = session.Data.reducedMotion;
            settingsUpdating = false;
        }
        public void MainMenu()
        {
            if ((State != GameState.Ready && State != GameState.ChallengeComplete) || session.Data.pendingRound)
                return;
            challengeResults.SetActive(false);
            SetState(GameState.Menu);
            hud.SetActive(false);
            view.cabinet.gameObject.SetActive(false);
            StartCoroutine(FadePanel(menuGroup, true, .4f));
        }
        public void Exit()
        {
            if (State == GameState.Menu)
                OpenPanel(exitPanel);
        }
        public void ReturnFromExit()
        {
            ClosePanel(exitPanel);
        }

        private void OpenPanel(GameObject panel)
        {
            panel.transform.SetAsLastSibling();
            StartCoroutine(FadePanel(panel.GetComponent<CanvasGroup>(), true, .22f));
        }
        private void ClosePanel(GameObject panel)
        {
            if (!panel.activeSelf)
                return;
            StartCoroutine(FadePanel(panel.GetComponent<CanvasGroup>(), false, .18f));
        }
        private IEnumerator FadePanel(CanvasGroup panel, bool show, float seconds)
        {
            // A newer request invalidates any older fade coroutine targeting this panel.
            int token = panelTransitions.TryGetValue(panel, out int previous) ? previous + 1 : 1;
            panelTransitions[panel] = token;
            bool wasActive = panel.gameObject.activeSelf;
            if (show && !wasActive)
                panel.alpha = 0;
            Vector2 fromPosition = ((RectTransform)panel.transform).anchoredPosition;
            if (show && !wasActive && !session.Data.reducedMotion)
                fromPosition = new Vector2(0, 16);
            panel.gameObject.SetActive(true);
            panel.interactable = panel.blocksRaycasts = show;
            float from = panel.alpha;
            for (float time = 0; time < seconds; time += Time.unscaledDeltaTime)
            {
                if (panelTransitions[panel] != token)
                    yield break;
                float progress = Mathf.Clamp01(time / seconds);
                float eased = show ? Ease.Out(progress) : Ease.In(progress);
                panel.alpha = Mathf.Lerp(from, show ? 1 : 0, eased);
                if (!session.Data.reducedMotion && panel != menuGroup)
                    ((RectTransform)panel.transform).anchoredPosition = Vector2.Lerp(fromPosition, show ? Vector2.zero : new Vector2(0, 12), eased);
                yield return null;
            }
            if (panelTransitions[panel] != token)
                yield break;
            panel.alpha = show ? 1 : 0;
            ((RectTransform)panel.transform).anchoredPosition = Vector2.zero;
            if (!show)
                panel.gameObject.SetActive(false);
        }
    }
}
