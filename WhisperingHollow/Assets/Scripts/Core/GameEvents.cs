using System;
using BenVang.Data;

namespace BenVang.Core
{
    public static class GameEvents
    {
        public static event Action<GameState, GameState> OnGameStateChanged;
        public static event Action<ChapterId> OnChapterChanged;
        public static event Action<WaterLevelState> OnWaterLevelChanged;
        public static event Action<ObjectiveDefinition> OnObjectiveChanged;
        public static event Action<ClueDefinition> OnClueCollected;
        public static event Action<ItemDefinition> OnItemCollected;
        public static event Action<string> OnFlagSet;
        public static event Action<RadioSignalDefinition> OnRadioSignalDiscovered;
        public static event Action<EntityAIState> OnEntityStateChanged;
        public static event Action<bool> OnPlayerHiddenChanged;
        public static event Action<bool> OnPlayerLanternChanged;
        public static event Action<bool, string> OnBoatModeChanged;
        public static event Action<string, string, float> OnNotification;
        public static event Action<string> OnZoneChanged;
        public static event Action OnGameSaved;
        public static event Action OnGameLoaded;

        public static void RaiseGameStateChanged(GameState prev, GameState next) => OnGameStateChanged?.Invoke(prev, next);
        public static void RaiseChapterChanged(ChapterId chapter) => OnChapterChanged?.Invoke(chapter);
        public static void RaiseWaterLevelChanged(WaterLevelState level) => OnWaterLevelChanged?.Invoke(level);
        public static void RaiseObjectiveChanged(ObjectiveDefinition obj) => OnObjectiveChanged?.Invoke(obj);
        public static void RaiseClueCollected(ClueDefinition clue) => OnClueCollected?.Invoke(clue);
        public static void RaiseItemCollected(ItemDefinition item) => OnItemCollected?.Invoke(item);
        public static void RaiseFlagSet(string flag) => OnFlagSet?.Invoke(flag);
        public static void RaiseRadioSignalDiscovered(RadioSignalDefinition signal) => OnRadioSignalDiscovered?.Invoke(signal);
        public static void RaiseEntityStateChanged(EntityAIState state) => OnEntityStateChanged?.Invoke(state);
        public static void RaisePlayerHiddenChanged(bool hidden) => OnPlayerHiddenChanged?.Invoke(hidden);
        public static void RaisePlayerLanternChanged(bool on) => OnPlayerLanternChanged?.Invoke(on);
        public static void RaiseBoatModeChanged(bool inBoat, string dockName) => OnBoatModeChanged?.Invoke(inBoat, dockName);
        public static void RaiseNotification(string speaker, string text, float duration) => OnNotification?.Invoke(speaker, text, duration);
        public static void RaiseZoneChanged(string zoneName) => OnZoneChanged?.Invoke(zoneName);
        public static void RaiseGameSaved() => OnGameSaved?.Invoke();
        public static void RaiseGameLoaded() => OnGameLoaded?.Invoke();
    }
}
