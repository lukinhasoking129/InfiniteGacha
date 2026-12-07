using UnityEngine;

/// Coordinates game rules, input, checkpoints and the arena presentation.
public sealed partial class ExpeditionController : MonoBehaviour
{
    GachaUI owner;
    ExpeditionArenaView arena;
    float accumulator, checkpointTime;
    bool paused, attackQueued, skillQueued;
    MissionRun playbackRun;
    MissionReplayRecord playbackRecord;
    MissionReplayPlaybackCursor playbackCursor;
    bool replayFinished;
    public string LastMessage { get; private set; } = "Prepare a equipe e escolha como deseja combater.";
    public MissionRun Run => playbackRun ?? GameSaveService.Current.activeMission;
    public bool ArenaOpen => arena != null && arena.Visible;
    public Camera AudioCamera => arena == null ? null : arena.AudioCamera;
    public Vector3 AudioPosition(string id) => arena == null ? Vector3.zero : arena.AudioPosition(id);
    public bool SimulationPaused => paused;
    public bool IsReplayPlayback => playbackRun != null;
    public bool ReplayFinished => replayFinished;
    public bool AutomaticControl => IsReplayPlayback ? playbackCursor != null && playbackCursor.automatic :
        GameSaveService.Current.combatControlMode == CombatControlMode.Automatic;
    public bool TacticalNavigationReady => arena != null && arena.TacticalNavigationReady;
    public int TacticalNavigationProbeCorners => arena == null ? 0 : arena.TacticalNavigationProbeCorners;
    public bool TacticalAvoidanceVerified => arena != null && arena.TacticalAvoidanceVerified;

#if UNITY_EDITOR
    public bool CaptureArenaFrame(string path) => arena != null && arena.CaptureFrame(path);
#endif

    public void SetMessage(string message)
    {
        if (!string.IsNullOrEmpty(message)) LastMessage = message;
    }

    public string Describe()
    {
        string state = Run == null ? "Sem missão em andamento.\n" :
            $"Torre: andar={Run.floor}, etapa={Run.currentDepth}/4, campo={Run.battlefield}, sala={Run.currentRoomType}, objetivo={Run.objectiveType}, progresso={Run.objectiveProgress:0.0}/{Run.objectiveTarget:0.0}, fase={Run.phase}, rota={Run.choosingRoute}, onda={Run.wave}/{Run.totalWaves}, tempo={Run.elapsed:0.0}, pausa={paused}, aliados={Run.heroes.Count}, inimigos={Run.enemies.Count}\n";
        return state + (arena != null ? arena.Describe() : "Arena não inicializada.\n");
    }

    public void Initialize(GachaUI ui, Canvas canvas)
    {
        owner = ui;
        arena = gameObject.AddComponent<ExpeditionArenaView>();
        arena.Initialize(this, canvas, ui.gemsText.font);
        gameObject.AddComponent<MortalityHud>().Initialize(this,canvas,ui.gemsText.font);
        gameObject.AddComponent<TowerEncounterHud>().Initialize(this,canvas,ui.gemsText.font);
        InitializeMissionReturn(canvas);
    }

    public void Equip(string id, HeroWeapon weapon, HeroArmor armor)
    {
        string message;
        bool changed = CampaignRules.Equip(GameSaveService.Current, id, weapon, armor, out message);
        LastMessage = message;
        if (changed) Commit();
    }

    public void EquipItem(string heroId, string equipmentId)
    {
        string message;
        bool changed = EquipmentGachaRules.Equip(GameSaveService.Current, heroId, equipmentId, out message);
        LastMessage = message;
        if (changed) Commit();
    }

    public void EquipItem(string heroId, string equipmentId, EquipmentSlot slot)
    {
        string message;
        bool changed = EquipmentGachaRules.Equip(GameSaveService.Current, heroId, equipmentId, slot, out message);
        LastMessage = message;
        if (changed) Commit();
    }

    public void UnequipItem(string heroId, EquipmentKind kind)
    {
        string message;
        bool changed = EquipmentGachaRules.Unequip(GameSaveService.Current, heroId, kind, out message);
        LastMessage = message;
        if (changed) Commit();
    }

    public void UnequipItem(string heroId, EquipmentSlot slot)
    {
        string message;
        bool changed = EquipmentGachaRules.Unequip(GameSaveService.Current, heroId, slot, out message);
        LastMessage = message;
        if (changed) Commit();
    }

    public void ToggleGrip(string heroId)
    {
        HeroInstance hero = GameSaveService.Current.heroes.Find(value => value != null && value.instanceId == heroId);
        WeaponGripMode next = hero != null && hero.weaponGripMode == WeaponGripMode.TwoHanded ? WeaponGripMode.OneHanded : WeaponGripMode.TwoHanded;
        string message;
        bool changed = EquipmentGachaRules.SetGrip(GameSaveService.Current, heroId, next, out message);
        LastMessage = message;
        if (changed) Commit();
    }

    public void Train(string id, TrainingFocus focus)
    {
        string message;
        bool changed = CampaignRules.Train(GameSaveService.Current, id, focus, out message);
        LastMessage = message;
        if (changed) Commit();
    }

    public void Rest()
    {
        string message;
        bool changed = CampaignRules.Rest(GameSaveService.Current, out message);
        LastMessage = message;
        if (changed) Commit();
    }

    public void RestActiveTeam()
    {
        bool changed = CampaignRules.RestActiveTeam(GameSaveService.Current, out string message);
        LastMessage = message;
        if (changed) Commit();
    }

    public void StartOrResume()
    {
        if (Run == null && !owner.NavigationUI.RequireTutorialPage(NexusPage.Mission)) return;
        if (IsReplayPlayback) StopReplay();
        if (Run == null)
        {
            string message;
            if (!CampaignRules.StartMission(GameSaveService.Current, out message))
            {
                LastMessage = message;
                // A failed launch can still contain a persisted refusal or a
                // newly formed Fora de Controle state.
                GameSaveService.Save();
                return;
            }
            LastMessage = message;
            Commit();
        }
        if (Run == null) return;
        MissionReplayRules.Begin(GameSaveService.Current, Run);
        if (Run.choosingRoute || Run.awaitingRoomChoice)
        {
            owner.NavigationUI.Show(NexusPage.Mission);
            return;
        }
        accumulator = checkpointTime = 0;
        attackQueued = skillQueued = false;
        paused = !Run.briefingAcknowledged && !string.IsNullOrWhiteSpace(Run.knownInformation) || !Run.openWorld;
        if (HeroPreviewPanel.Instance != null) HeroPreviewPanel.Instance.Hide();
        arena.Open(Run, paused);
    }

    public void StartTutorialReplay()
    {
        if (!owner.NavigationUI.RequireTutorialPage(NexusPage.Mission)) return;
        if (IsReplayPlayback) StopReplay();
        string message;
        if (!CampaignRules.StartTutorialReplay(GameSaveService.Current, out message)) { LastMessage = message; return; }
        LastMessage = message;
        Commit();
        accumulator = checkpointTime = 0;
        attackQueued = skillQueued = false;
        paused = true;
        if (HeroPreviewPanel.Instance != null) HeroPreviewPanel.Instance.Hide();
        arena.Open(Run, paused);
    }

    public void StartDailyMission()
    {
        if (!owner.NavigationUI.RequireTutorialPage(NexusPage.Mission)) return;
        if (IsReplayPlayback) StopReplay();
        string message;
        if (!CampaignRules.StartDailyMission(GameSaveService.Current, out message)) { LastMessage = message; return; }
        LastMessage = message;
        Commit();
        MissionReplayRules.Begin(GameSaveService.Current, Run);
        accumulator = checkpointTime = 0;
        attackQueued = skillQueued = false;
        paused = true;
        if (HeroPreviewPanel.Instance != null) HeroPreviewPanel.Instance.Hide();
        arena.Open(Run, paused);
    }

    public void StartDailyDungeon()
    {
        if (!owner.NavigationUI.RequireTutorialPage(NexusPage.Mission)) return;
        string message;
        if (!CampaignRules.StartDailyDungeon(GameSaveService.Current, out message)) { LastMessage = message; return; }
        OpenNewRun(message);
    }

    public void StartExplorationDungeon(int milestone)
    {
        if (!owner.NavigationUI.RequireTutorialPage(NexusPage.Mission)) return;
        string message;
        if (!CampaignRules.StartExplorationDungeon(GameSaveService.Current, milestone, out message)) { LastMessage = message; return; }
        OpenNewRun(message);
    }

    void OpenNewRun(string message)
    {
        LastMessage = message;
        Commit();
        MissionReplayRules.Begin(GameSaveService.Current, Run);
        accumulator = checkpointTime = 0;
        attackQueued = skillQueued = false;
        paused = true;
        if (HeroPreviewPanel.Instance != null) HeroPreviewPanel.Instance.Hide();
        arena.Open(Run, paused);
    }

    public void ChooseRoom(int nodeId)
    {
        if (IsReplayPlayback) return;
        string message;
        if (!TowerRules.EnterNode(Run, nodeId, out message)) { LastMessage = message; return; }
        MissionReplayRules.RecordNode(GameSaveService.Current, Run, nodeId);
        LastMessage = message;
        Commit();
        if (Run != null && !Run.awaitingRoomChoice)
        {
            accumulator = checkpointTime = 0;
            paused = true;
            arena.Open(Run, paused);
        }
        else owner.NavigationUI.Show(NexusPage.Mission);
    }

    public void ResolveRoomChoice(int option)
    {
        if (IsReplayPlayback) return;
        string message;
        if (!TowerRules.ResolveChoice(Run, option, out message)) { LastMessage = message; return; }
        MissionReplayRules.RecordChoice(GameSaveService.Current, Run, option);
        LastMessage = message;
        Commit();
        owner.NavigationUI.Show(NexusPage.Mission);
    }

    public void AbandonFromMap()
    {
        if (IsReplayPlayback) { Retreat(); return; }
        if (Run == null) return;
        bool testMode = GameSaveService.Current != null && GameSaveService.Current.testMode;
        if (!DailyDungeonRules.AllowsVoluntaryExit(Run) && Run.phase == MissionPhase.Active && !testMode)
        { LastMessage = "Uma equipe não pode ser retirada de um andar da Torre depois que a missão começa."; return; }
        MissionReplayRules.RecordRetreat(GameSaveService.Current, Run, testMode);
        MissionSimulation.Retreat(Run, testMode);
        MissionReplayRules.Complete(GameSaveService.Current, Run);
        ReturnToNexus();
    }

    public void QueueAttack() { if (!IsReplayPlayback) attackQueued = true; }
    public void QueueSkill() { if (!IsReplayPlayback) skillQueued = true; }

    public void ToggleCameraMode()
    {
        GameSaveData save = GameSaveService.Current;
        save.combatCameraMode = save.combatCameraMode == CombatCameraMode.Isometric ? CombatCameraMode.ThirdPerson : CombatCameraMode.Isometric;
        GameSaveService.Save();
    }

    public void RotateCamera()
    {
        GameSaveData save = GameSaveService.Current;
        save.isometricCameraQuarterTurns = (save.isometricCameraQuarterTurns + 1) % 4;
        GameSaveService.Save();
    }

    public void ToggleControlMode()
    {
        if (IsReplayPlayback) return;
        GameSaveData save = GameSaveService.Current;
        save.combatControlMode = save.combatControlMode == CombatControlMode.ManualLeader ? CombatControlMode.Automatic : CombatControlMode.ManualLeader;
        attackQueued = skillQueued = false;
        GameSaveService.Save();
    }

    public void SelectTarget(string id)
    {
        if (!IsReplayPlayback && Run != null && Run.phase == MissionPhase.Active)
        {
            Run.selectedEnemyId = id;
            MissionReplayRules.RecordTarget(GameSaveService.Current, Run, id);
        }
    }

    public void SetOrder(SquadOrder order)
    { TrySetOrder(order); }

    // Same official command path; the return value reports acceptance, not hero obedience.
    public bool TrySetOrder(SquadOrder order)
    {
        if (IsReplayPlayback) return false;
        if (Run == null || Run.phase != MissionPhase.Active) return false;
        if (!TacticsResearchRules.IsOrderUnlocked(GameSaveService.Current, order))
        { LastMessage = "Esta ordem ainda não foi aprendida na Sala de Táticas."; return false; }
        if (order == SquadOrder.Retreat && !DailyDungeonRules.AllowsVoluntaryExit(Run))
        { LastMessage = "A conexão da Torre não permite retirada depois da entrada."; return false; }
        Run.order = order;
        Run.masterFormationLockUntil = Mathf.Max(Run.masterFormationLockUntil, Run.elapsed + 8f);
        MissionReplayRules.RecordOrder(GameSaveService.Current, Run, order);
        RecordMasterOrder(order);
        GameSaveService.Save();
        arena?.CombatHud?.AcknowledgeOrder(order);
        return true;
    }

    public void CycleOrder(int direction)
    {
        if (Run == null || Run.phase != MissionPhase.Active) return;
        int count = System.Enum.GetValues(typeof(SquadOrder)).Length;
        int next = ((int)Run.order + direction) % count;
        if (next < 0) next += count;
        SetOrder((SquadOrder)next);
    }

    public void CycleFormation()
    {
        if (IsReplayPlayback) return;
        if (Run == null || Run.phase != MissionPhase.Active) return;
        int count = System.Enum.GetValues(typeof(SquadFormation)).Length;
        SquadFormation next = Run.formation;
        for (int attempt = 0; attempt < count; attempt++)
        {
            next = (SquadFormation)(((int)next + 1) % count);
            if (TacticsResearchRules.IsFormationUnlocked(GameSaveService.Current, next)) break;
        }
        SelectFormation(next);
    }

    public void SelectFormation(SquadFormation next)
    { TrySelectFormation(next); }

    public bool TrySelectFormation(SquadFormation next)
    {
        if (IsReplayPlayback || Run == null || Run.phase != MissionPhase.Active ||
            !System.Enum.IsDefined(typeof(SquadFormation),next) || !TacticsResearchRules.IsFormationUnlocked(GameSaveService.Current,next)) return false;
        Run.formation = next;
        Run.masterFormationLockUntil = Run.elapsed + 20f;
        MissionReplayRules.RecordFormation(GameSaveService.Current, Run, next);
        foreach (CombatUnit unit in Run.heroes)
        {
            HeroInstance hero = GameSaveService.Current.heroes.Find(value => value != null && value.instanceId == unit.id);
            HeroIdentityRules.RecordMasterDecision(hero, "O Mestre alterou a formação para " + MissionSimulation.FormationName(Run.formation) + ".",
                hero != null && hero.temperament == HeroTemperament.Disciplined ? 1 : 0);
        }
        GameSaveService.Save();
        arena?.CombatHud?.AcknowledgeFormation();
        return true;
    }

    void RecordMasterOrder(SquadOrder order)
    {
        foreach (CombatUnit unit in Run.heroes)
        {
            HeroInstance hero = GameSaveService.Current.heroes.Find(value => value != null && value.instanceId == unit.id);
            if (hero == null) continue;
            int approval = order == SquadOrder.Retreat || order == SquadOrder.PrioritizeSurvival ?
                (hero.temperament == HeroTemperament.Cautious || hero.temperament == HeroTemperament.Compassionate ? 2 :
                 hero.temperament == HeroTemperament.Ruthless ? -2 : 0) :
                order == SquadOrder.Advance && hero.temperament == HeroTemperament.Brave ? 1 : 0;
            HeroIdentityRules.RecordMasterDecision(hero, "O Mestre ordenou: " + MissionSimulation.OrderName(order) + ".", approval);
        }
    }

    public void TogglePause()
    {
        if (Run == null || Run.phase != MissionPhase.Active) return;
        paused = !paused;
        attackQueued = skillQueued = false;
        if (!IsReplayPlayback) GameSaveService.Save();
    }

    public void AcceptBriefing()
    {
        if (Run == null || Run.phase != MissionPhase.Active) return;
        Run.briefingAcknowledged = true;
        paused = false;
        attackQueued = skillQueued = false;
        if (!IsReplayPlayback) GameSaveService.Save();
    }

    public void PauseForBriefing()
    {
        if (Run == null || Run.phase != MissionPhase.Active) return;
        paused = true;
        attackQueued = skillQueued = false;
    }

    public void Retreat()
    {
        if (IsReplayPlayback)
        {
            StopReplay();
            arena.Close();
            owner.NavigationUI.Show(NexusPage.Mission);
            return;
        }
        bool testMode = GameSaveService.Current != null && GameSaveService.Current.testMode;
        if (Run != null && !DailyDungeonRules.AllowsVoluntaryExit(Run) && Run.phase == MissionPhase.Active && !testMode)
        { LastMessage = "Retirada indisponível. Apenas dungeons de coleta permitem saída voluntária."; return; }
        MissionReplayRules.RecordRetreat(GameSaveService.Current, Run, testMode);
        MissionSimulation.Retreat(Run, testMode);
        MissionReplayRules.Complete(GameSaveService.Current, Run);
        if (Run != null) GameSaveService.Save();
    }

    public void ReturnToNexus()
    {
        if (IsReplayPlayback)
        {
            string replayMessage = replayFinished && playbackRecord != null && !playbackRecord.completed ?
                "Fim do trecho parcial gravado; a campanha permaneceu intacta." :
                replayFinished ? ReplayIntegrityRules.Description(playbackCursor) : "Replay encerrado.";
            StopReplay();
            LastMessage = replayMessage;
            arena.Close();
            owner.NavigationUI.Show(NexusPage.Mission);
            return;
        }
        if (Run != null && Run.phase != MissionPhase.Active)
            MissionReplayRules.Complete(GameSaveService.Current, Run);
        string message;
        if (!CampaignRules.SettleMission(GameSaveService.Current, out message)) { LastMessage = message; return; }
        LastMessage = message;
        Commit();
        arena.Close();
        ShowMissionReturn();
    }

    void Commit()
    {
        GameSaveService.Save();
        owner.currency.RefreshFromSave();
        owner.inventory.NotifyProgressChanged();
    }

    public void StartReplay(string replayId)
    {
        if (!owner.NavigationUI.RequireTutorialPage(NexusPage.Mission)) return;
        if (string.IsNullOrWhiteSpace(replayId) || GameSaveService.Current.activeMission != null)
        {
            LastMessage = "Conclua a missão atual antes de assistir a uma gravação.";
            return;
        }
        // Playback must not normalize/prune the campaign's historical records.
        var historical = GameSaveService.Current.missionReplays?.Find(record => record != null && record.replayId == replayId);
        playbackRecord = historical == null ? null : JsonUtility.FromJson<MissionReplayRecord>(JsonUtility.ToJson(historical));
        playbackRun = MissionReplayRules.CreatePlayback(playbackRecord, out playbackCursor, out string message);
        LastMessage = message;
        if (playbackRun == null) { playbackRecord = null; return; }
        accumulator = checkpointTime = 0;
        attackQueued = skillQueued = false;
        replayFinished = false;
        paused = true;
        if (HeroPreviewPanel.Instance != null) HeroPreviewPanel.Instance.Hide();
        arena.Open(playbackRun, true);
    }

    void StopReplay()
    {
        playbackRun = null;
        playbackRecord = null;
        playbackCursor = null;
        replayFinished = false;
        paused = false;
        accumulator = checkpointTime = 0;
    }

    void Update()
    {
        if (NexusCompanionUI.BlocksWorldInput) return;
        if (!ArenaOpen || Run == null) return;
        bool closedQuickPalette = arena.CombatHud != null && arena.CombatHud.CloseQuickPanelsOnBack();
        if (!TowerChoicePopup.BlocksInput)
        {
        if (GameInput.Pressed(GameAction.Pause) && !closedQuickPalette) TogglePause();
        if (GameInput.Pressed(GameAction.Advance)) SetOrder(SquadOrder.Advance);
        if (GameInput.Pressed(GameAction.Retreat)) SetOrder(SquadOrder.Retreat);
        if (GameInput.Pressed(GameAction.Defend)) SetOrder(SquadOrder.DefendPosition);
        if (GameInput.Pressed(GameAction.FocusFire)) SetOrder(SquadOrder.Focus);
        if (GameInput.Pressed(GameAction.Split)) SetOrder(SquadOrder.SplitTeams);
        if (GameInput.Pressed(GameAction.Protect)) SetOrder(SquadOrder.Protect);
        if (GameInput.Pressed(GameAction.UseSkills)) SetOrder(SquadOrder.UseSkills);
        if (GameInput.Pressed(GameAction.Survive)) SetOrder(SquadOrder.PrioritizeSurvival);
        if (GameInput.Pressed(GameAction.Formation)) CycleFormation();
        if (GameInput.Pressed(GameAction.CameraMode)) ToggleCameraMode();
        if (GameInput.Pressed(GameAction.RotateCamera)) RotateCamera();
        if (GameInput.Pressed(GameAction.ControlMode)) ToggleControlMode();
        }
        if (IsReplayPlayback)
        {
            if (!paused && !replayFinished && Run.phase == MissionPhase.Active)
            {
                accumulator += Mathf.Min(Time.deltaTime, 0.2f);
                while (accumulator >= MissionReplayRules.FixedDelta && !replayFinished)
                {
                    bool more = MissionReplayRules.StepPlayback(Run, playbackCursor);
                    accumulator -= MissionReplayRules.FixedDelta;
                    if (!more)
                    {
                        replayFinished = true;
                        paused = true;
                        LastMessage = playbackRecord != null && !playbackRecord.completed ?
                            "Fim do trecho parcial gravado." : ReplayIntegrityRules.Description(playbackCursor);
                    }
                }
            }
            arena.RenderState(Run, paused);
            return;
        }
        if (!paused && Run.phase == MissionPhase.Active)
        {
            bool automatic = GameSaveService.Current.combatControlMode == CombatControlMode.Automatic;
            bool blocked = TowerChoicePopup.BlocksInput;
            if (blocked) attackQueued = skillQueued = false;
            Vector2 inputMove = automatic || blocked ? Vector2.zero : GameInput.Move;
            float x = inputMove.x;
            float z = inputMove.y;
            bool attackPressed = !blocked && GameInput.Pressed(GameAction.Attack);
            bool skillPressed = !blocked && GameInput.Pressed(GameAction.Skill1);
            if (!automatic && attackPressed) attackQueued = true;
            if (!automatic && skillPressed) skillQueued = true;
            accumulator += Mathf.Min(Time.deltaTime, 0.2f);
            while (accumulator >= 0.05f && Run.phase == MissionPhase.Active)
            {
                bool attacking = !automatic && !blocked && (GameInput.Held(GameAction.Attack) || attackQueued);
                MissionReplayRules.CaptureInput(GameSaveService.Current, Run, x, z, attacking, skillQueued, automatic);
                MissionSimulation.Step(Run, 0.05f, x, z, attacking, skillQueued, automatic);
                attackQueued = skillQueued = false;
                accumulator -= 0.05f;
                checkpointTime += 0.05f;
            }
            if (checkpointTime >= 2 || Run.phase != MissionPhase.Active)
            {
                if (Run.phase != MissionPhase.Active) MissionReplayRules.Complete(GameSaveService.Current, Run);
                GameSaveService.Save(); checkpointTime = 0;
            }
        }
        if (Run != null && Run.choosingRoute)
        {
            LastMessage = Run.lastEvent;
            GameSaveService.Save();
            arena.Close();
            owner.NavigationUI.Show(NexusPage.Mission);
            return;
        }
        arena.RenderState(Run, paused);
    }

    void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus && ArenaOpen && Run != null)
        { paused = true; if (!IsReplayPlayback) GameSaveService.Save(); }
    }

    void OnApplicationPause(bool appPaused)
    {
        if (appPaused && Run != null) { paused = true; if (!IsReplayPlayback) GameSaveService.Save(); }
    }

    void OnApplicationQuit() { if (!IsReplayPlayback && Run != null) GameSaveService.Save(); }
    void OnDestroy() { if (owner != null && !IsReplayPlayback && Run != null) GameSaveService.Save(); }
}
