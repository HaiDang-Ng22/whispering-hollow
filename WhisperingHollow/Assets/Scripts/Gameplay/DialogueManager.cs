using System.Collections.Generic;
using UnityEngine;
using BenVang.Core;
using BenVang.Data;

namespace BenVang.Gameplay
{
    public sealed class DialogueManager : MonoBehaviour
    {
        public bool IsActive { get; private set; }
        public DialogueNode CurrentNode { get; private set; }
        public int CurrentLineIndex { get; private set; }
        public bool IsWaitingForChoice { get; private set; }

        public event System.Action OnDialogueUpdated;

        private float lineTimer;
        private readonly Queue<string> queuedNodeIds = new Queue<string>();

        public void StartDialogue(string nodeId)
        {
            if (string.IsNullOrEmpty(nodeId)) return;
            if (!BenVangCatalog.Dialogues.TryGetValue(nodeId, out var node)) return;

            if (IsActive)
            {
                if (!queuedNodeIds.Contains(nodeId)) queuedNodeIds.Enqueue(nodeId);
                return;
            }

            BeginNode(node);
        }

        private void BeginNode(DialogueNode node)
        {
            CurrentNode = node;
            CurrentLineIndex = 0;
            IsWaitingForChoice = false;
            IsActive = true;
            lineTimer = node.lines.Count > 0 ? node.lines[0].autoDuration : 0f;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetState(GameState.Dialogue);
            }

            OnDialogueUpdated?.Invoke();
        }

        public DialogueLine GetCurrentLine()
        {
            if (CurrentNode == null || CurrentLineIndex < 0 || CurrentLineIndex >= CurrentNode.lines.Count)
                return null;
            return CurrentNode.lines[CurrentLineIndex];
        }

        public List<DialogueChoice> GetAvailableChoices()
        {
            var result = new List<DialogueChoice>();
            if (CurrentNode == null) return result;
            var gm = GameManager.Instance;
            foreach (var c in CurrentNode.choices)
            {
                bool flagOk = string.IsNullOrEmpty(c.requiredFlag) || (gm != null && gm.HasFlag(c.requiredFlag));
                bool clueOk = string.IsNullOrEmpty(c.requiredClueId) || (gm != null && gm.Journal.HasClue(c.requiredClueId));
                if (flagOk && clueOk)
                {
                    result.Add(c);
                }
            }
            return result;
        }

        public void AdvanceLine()
        {
            if (!IsActive || CurrentNode == null || IsWaitingForChoice) return;

            CurrentLineIndex++;
            if (CurrentLineIndex < CurrentNode.lines.Count)
            {
                lineTimer = CurrentNode.lines[CurrentLineIndex].autoDuration;
                OnDialogueUpdated?.Invoke();
                return;
            }

            // Reached end of lines in this node
            ApplyNodeCompletionRewards(CurrentNode);

            var choices = GetAvailableChoices();
            if (choices.Count > 0)
            {
                IsWaitingForChoice = true;
                OnDialogueUpdated?.Invoke();
            }
            else
            {
                EndDialogue();
            }
        }

        public void SelectChoice(int index)
        {
            if (!IsActive || !IsWaitingForChoice) return;
            var choices = GetAvailableChoices();
            if (index < 0 || index >= choices.Count) return;

            var chosen = choices[index];
            var gm = GameManager.Instance;
            if (gm != null)
            {
                if (!string.IsNullOrEmpty(chosen.setFlagOnChoose)) gm.SetFlag(chosen.setFlagOnChoose);
                if (!string.IsNullOrEmpty(chosen.grantClueOnChoose)) gm.Journal.AddClue(chosen.grantClueOnChoose);
                if (!string.IsNullOrEmpty(chosen.grantItemOnChoose)) gm.Journal.AddItem(chosen.grantItemOnChoose);
            }

            if (!string.IsNullOrEmpty(chosen.nextNodeId) && BenVangCatalog.Dialogues.TryGetValue(chosen.nextNodeId, out var nextNode))
            {
                BeginNode(nextNode);
            }
            else
            {
                EndDialogue();
            }
        }

        private void ApplyNodeCompletionRewards(DialogueNode node)
        {
            var gm = GameManager.Instance;
            if (gm == null || node == null) return;
            if (!string.IsNullOrEmpty(node.setFlagOnComplete)) gm.SetFlag(node.setFlagOnComplete);
            if (!string.IsNullOrEmpty(node.grantClueOnComplete)) gm.Journal.AddClue(node.grantClueOnComplete);
            if (!string.IsNullOrEmpty(node.grantItemOnComplete)) gm.Journal.AddItem(node.grantItemOnComplete);
        }

        public void EndDialogue()
        {
            IsActive = false;
            CurrentNode = null;
            IsWaitingForChoice = false;
            OnDialogueUpdated?.Invoke();

            if (queuedNodeIds.Count > 0)
            {
                string next = queuedNodeIds.Dequeue();
                if (BenVangCatalog.Dialogues.TryGetValue(next, out var node))
                {
                    BeginNode(node);
                    return;
                }
            }

            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.Dialogue)
            {
                GameManager.Instance.SetState(GameState.Playing);
            }
        }

        private void Update()
        {
            if (!IsActive || IsWaitingForChoice) return;
            if (lineTimer > 0f)
            {
                lineTimer -= Time.deltaTime;
                if (lineTimer <= 0f)
                {
                    AdvanceLine();
                }
            }
        }
    }
}
