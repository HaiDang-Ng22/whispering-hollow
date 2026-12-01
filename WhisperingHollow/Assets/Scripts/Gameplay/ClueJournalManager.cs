using System.Collections.Generic;
using UnityEngine;
using BenVang.Core;
using BenVang.Data;

namespace BenVang.Gameplay
{
    public sealed class ClueJournalManager : MonoBehaviour
    {
        private readonly List<string> collectedClueIds = new List<string>();
        private readonly List<string> collectedItemIds = new List<string>();

        public IReadOnlyList<string> GetCollectedClueIds() => collectedClueIds;
        public IReadOnlyList<string> GetCollectedItemIds() => collectedItemIds;

        public void ResetAll()
        {
            collectedClueIds.Clear();
            collectedItemIds.Clear();
        }

        public void RestoreFromSave(string[] clues, string[] items)
        {
            collectedClueIds.Clear();
            collectedItemIds.Clear();
            if (clues != null)
            {
                foreach (var id in clues)
                {
                    if (!string.IsNullOrEmpty(id) && !collectedClueIds.Contains(id))
                        collectedClueIds.Add(id);
                }
            }
            if (items != null)
            {
                foreach (var id in items)
                {
                    if (!string.IsNullOrEmpty(id) && !collectedItemIds.Contains(id))
                        collectedItemIds.Add(id);
                }
            }
        }

        public bool HasClue(string clueId) => collectedClueIds.Contains(clueId);
        public bool HasItem(string itemId) => collectedItemIds.Contains(itemId);

        public bool AddClue(string clueId, bool silent = false)
        {
            if (string.IsNullOrEmpty(clueId) || collectedClueIds.Contains(clueId)) return false;
            if (!BenVangCatalog.Clues.TryGetValue(clueId, out var def)) return false;

            collectedClueIds.Add(clueId);
            GameEvents.RaiseClueCollected(def);

            if (!silent)
            {
                if (GameManager.Instance != null && GameManager.Instance.Audio != null)
                {
                    GameManager.Instance.Audio.PlayPaperCue();
                }
                GameEvents.RaiseNotification("SỔ TAY · MANH MỐI MỚI", def.title + " — " + def.summary, 4.8f);
            }
            return true;
        }

        public bool AddItem(string itemId, bool silent = false)
        {
            if (string.IsNullOrEmpty(itemId) || collectedItemIds.Contains(itemId)) return false;
            if (!BenVangCatalog.Items.TryGetValue(itemId, out var def)) return false;

            collectedItemIds.Add(itemId);
            GameEvents.RaiseItemCollected(def);

            if (!silent)
            {
                GameEvents.RaiseNotification("VẬT PHẨM", "Đã nhận: " + def.displayName, 3.8f);
            }
            return true;
        }

        public bool TryCombineClues(string clueA, string clueB, out string feedbackMessage)
        {
            feedbackMessage = "Hai manh mối này chưa cho thấy mối liên hệ trực tiếp.";
            if (string.IsNullOrEmpty(clueA) || string.IsNullOrEmpty(clueB) || clueA == clueB)
            {
                feedbackMessage = "Hãy chọn hai manh mối khác nhau để đối chiếu.";
                return false;
            }

            foreach (var rule in BenVangCatalog.CombinationRules)
            {
                bool match = (rule.clueA == clueA && rule.clueB == clueB)
                          || (rule.clueA == clueB && rule.clueB == clueA);
                if (!match) continue;

                if (HasClue(rule.resultClueId))
                {
                    feedbackMessage = "Hai manh mối này đã được đối chiếu trước đó.";
                    return false;
                }

                AddClue(rule.resultClueId, silent: true);
                if (GameManager.Instance != null && !string.IsNullOrEmpty(rule.unlockFlag))
                {
                    GameManager.Instance.SetFlag(rule.unlockFlag);
                }
                feedbackMessage = rule.deductionMessage;
                GameEvents.RaiseNotification("ĐỐI CHIẾU MANH MỐI", rule.deductionMessage, 5.5f);
                return true;
            }

            return false;
        }

        public int GetTotalClueCount() => BenVangCatalog.Clues.Count;
        public int GetCollectedClueCount() => collectedClueIds.Count;
    }
}
