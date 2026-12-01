using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using BenVang.Core;
using BenVang.Data;

namespace BenVang.UI
{
    public sealed class BenVangJournalView : MonoBehaviour
    {
        private enum JournalTab { Objectives, Clues, Radio, Map }

        private GameObject root;
        private JournalTab activeTab = JournalTab.Clues;

        private GameObject objectivesPane;
        private GameObject cluesPane;
        private GameObject radioPane;
        private GameObject mapPane;

        private Text objectivesBodyText;
        private Transform clueListContainer;
        private Text clueDetailText;
        private Text combineSlotAText;
        private Text combineSlotBText;
        private Text combineResultText;
        private Text radioLogText;
        private Text mapBodyText;
        private Text mapPlayerMarkerText;

        private string selectedClueId;
        private string slotAClueId;
        private string slotBClueId;
        private string lastClueSignature = "";

        private readonly List<Button> tabButtons = new List<Button>();

        public void Build(Transform canvasRoot)
        {
            root = UITheme.CreatePanel("JournalOverlay", canvasRoot, new Color(0.01f, 0.018f, 0.017f, 0.86f),
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, false).gameObject;

            var ledger = UITheme.CreatePanel("LedgerBook", root.transform, UITheme.PaperGround,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-510f, -330f), new Vector2(510f, 330f));

            // Header bar
            var header = UITheme.CreatePanel("HeaderBar", ledger.transform, UITheme.PaperDark,
                new Vector2(0f, 0.88f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero, false);
            var hRect = UITheme.CreateRect("HeaderTitle", header.transform, new Vector2(0.03f, 0f), new Vector2(0.60f, 1f), Vector2.zero, Vector2.zero);
            UITheme.CreateText("Title", hRect, "SỔ TAY CÔNG TÁC · NGUYỄN THÀNH PHÚC (1998)", 21, UITheme.InkDark, TextAnchor.MiddleLeft, useSerif: true);

            var closeRect = UITheme.CreateRect("CloseJournal", header.transform, new Vector2(0.84f, 0.16f), new Vector2(0.98f, 0.84f), Vector2.zero, Vector2.zero);
            UITheme.CreateButton("CloseBtn", closeRect, "ĐÓNG [Tab]", () => GameManager.Instance.SetState(GameState.Playing), UITheme.BgCard, UITheme.InkLight, 14);

            // Tab Strip
            string[] tabTitles = { "Mục tiêu & Chương", "Manh mối & Đối chiếu", "Hồ sơ Radio", "Bản đồ Rạch Tràm" };
            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                var tr = UITheme.CreateRect("Tab_" + i, ledger.transform,
                    new Vector2(0.02f + i * 0.24f, 0.80f), new Vector2(0.25f + i * 0.24f, 0.87f), Vector2.zero, Vector2.zero);
                var btn = UITheme.CreateButton("TabBtn_" + i, tr, tabTitles[i], () => SwitchTab((JournalTab)idx), UITheme.BgCard, UITheme.InkLight, 14);
                tabButtons.Add(btn);
            }

            // Content Area
            var body = UITheme.CreateRect("LedgerBody", ledger.transform, new Vector2(0.02f, 0.03f), new Vector2(0.98f, 0.78f), Vector2.zero, Vector2.zero);

            BuildObjectivesPane(body);
            BuildCluesPane(body);
            BuildRadioPane(body);
            BuildMapPane(body);

            SwitchTab(JournalTab.Clues);
            root.SetActive(false);
        }

        private void BuildObjectivesPane(RectTransform body)
        {
            objectivesPane = UITheme.CreateRect("ObjectivesPane", body, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).gameObject;
            var r = UITheme.CreateRect("Inner", objectivesPane.transform, Vector2.zero, Vector2.one, new Vector2(18f, 14f), new Vector2(-18f, -14f));
            objectivesBodyText = UITheme.CreateText("ObjText", r, "", 16, UITheme.InkDark, TextAnchor.UpperLeft);
        }

        private void BuildCluesPane(RectTransform body)
        {
            cluesPane = UITheme.CreateRect("CluesPane", body, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).gameObject;

            // Left column: Clue buttons list
            var leftCol = UITheme.CreatePanel("ClueListPanel", cluesPane.transform, new Color(0.80f, 0.74f, 0.61f, 0.9f),
                new Vector2(0f, 0f), new Vector2(0.42f, 1f), Vector2.zero, new Vector2(-8f, 0f));
            var listRect = UITheme.CreateRect("ListInner", leftCol.transform, Vector2.zero, Vector2.one, new Vector2(8f, 8f), new Vector2(-8f, -8f));
            var vlg = listRect.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 6f;
            vlg.childControlHeight = false;
            vlg.childForceExpandHeight = false;
            vlg.childForceExpandWidth = true;
            clueListContainer = listRect;

            // Right column top: Clue Detail
            var detailPanel = UITheme.CreatePanel("ClueDetailPanel", cluesPane.transform, new Color(0.90f, 0.85f, 0.75f, 0.95f),
                new Vector2(0.43f, 0.38f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero);
            var dtRect = UITheme.CreateRect("DetailInner", detailPanel.transform, Vector2.zero, Vector2.one, new Vector2(16f, 12f), new Vector2(-16f, -12f));
            clueDetailText = UITheme.CreateText("DetailText", dtRect, "Chọn một manh mối bên trái để xem chi tiết.", 16, UITheme.InkDark, TextAnchor.UpperLeft);

            // Right column bottom: 2-Clue Cross-Reference Puzzle (GDD Section 5.4)
            var combinePanel = UITheme.CreatePanel("CombinePanel", cluesPane.transform, UITheme.PaperDark,
                new Vector2(0.43f, 0f), new Vector2(1f, 0.36f), Vector2.zero, Vector2.zero);

            var hdr = UITheme.CreateRect("Hdr", combinePanel.transform, new Vector2(0.03f, 0.76f), new Vector2(0.97f, 0.96f), Vector2.zero, Vector2.zero);
            UITheme.CreateText("HdrTxt", hdr, "ĐỐI CHIẾU MANH MỐI (Chọn manh mối rồi đặt vào Ô A / Ô B)", 14, UITheme.StampRed, TextAnchor.MiddleLeft);

            var slotARect = UITheme.CreateRect("SlotARect", combinePanel.transform, new Vector2(0.03f, 0.44f), new Vector2(0.42f, 0.72f), Vector2.zero, Vector2.zero);
            var btnA = UITheme.CreateButton("SlotABtn", slotARect, "Ô A: (Chưa đặt)", () =>
            {
                if (!string.IsNullOrEmpty(selectedClueId)) slotAClueId = selectedClueId;
                RefreshCombineLabels();
            }, UITheme.PaperGround, UITheme.InkDark, 13);
            combineSlotAText = btnA.GetComponentInChildren<Text>();

            var slotBRect = UITheme.CreateRect("SlotBRect", combinePanel.transform, new Vector2(0.44f, 0.44f), new Vector2(0.83f, 0.72f), Vector2.zero, Vector2.zero);
            var btnB = UITheme.CreateButton("SlotBBtn", slotBRect, "Ô B: (Chưa đặt)", () =>
            {
                if (!string.IsNullOrEmpty(selectedClueId)) slotBClueId = selectedClueId;
                RefreshCombineLabels();
            }, UITheme.PaperGround, UITheme.InkDark, 13);
            combineSlotBText = btnB.GetComponentInChildren<Text>();

            var execRect = UITheme.CreateRect("ExecRect", combinePanel.transform, new Vector2(0.84f, 0.44f), new Vector2(0.97f, 0.72f), Vector2.zero, Vector2.zero);
            UITheme.CreateButton("CombineBtn", execRect, "ĐỐI CHIẾU", () =>
            {
                if (GameManager.Instance.Journal.TryCombineClues(slotAClueId, slotBClueId, out string msg))
                {
                    slotAClueId = "";
                    slotBClueId = "";
                    RefreshCombineLabels();
                    lastClueSignature = "";
                }
                combineResultText.text = msg;
            }, UITheme.StampRed, UITheme.InkLight, 13);

            var resRect = UITheme.CreateRect("ResRect", combinePanel.transform, new Vector2(0.03f, 0.06f), new Vector2(0.97f, 0.40f), Vector2.zero, Vector2.zero);
            combineResultText = UITheme.CreateText("ResTxt", resRect, "Gợi ý: Thử đối chiếu Danh sách chuyến 17 với Lời kể Bà Sáu, hoặc Nhật ký 1988 với Chiếc dép trẻ con.", 13, UITheme.InkDark, TextAnchor.UpperLeft);
        }

        private void BuildRadioPane(RectTransform body)
        {
            radioPane = UITheme.CreateRect("RadioPane", body, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).gameObject;
            var r = UITheme.CreateRect("Inner", radioPane.transform, Vector2.zero, Vector2.one, new Vector2(18f, 14f), new Vector2(-18f, -14f));
            radioLogText = UITheme.CreateText("RadioLog", r, "", 16, UITheme.InkDark, TextAnchor.UpperLeft);
        }

        private void BuildMapPane(RectTransform body)
        {
            mapPane = UITheme.CreateRect("MapPane", body, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).gameObject;
            var r = UITheme.CreateRect("Inner", mapPane.transform, new Vector2(0f, 0.16f), new Vector2(1f, 1f), new Vector2(18f, 0f), new Vector2(-18f, -12f));
            mapBodyText = UITheme.CreateText("MapSchema", r, "", 15, UITheme.InkDark, TextAnchor.UpperLeft, useMono: true);

            var foot = UITheme.CreateRect("Footer", mapPane.transform, new Vector2(0f, 0f), new Vector2(1f, 0.16f), new Vector2(18f, 8f), new Vector2(-18f, 0f));
            mapPlayerMarkerText = UITheme.CreateText("MapMarker", foot, "", 15, UITheme.StampRed, TextAnchor.MiddleLeft);
        }

        private void SwitchTab(JournalTab tab)
        {
            activeTab = tab;
            objectivesPane.SetActive(tab == JournalTab.Objectives);
            cluesPane.SetActive(tab == JournalTab.Clues);
            radioPane.SetActive(tab == JournalTab.Radio);
            mapPane.SetActive(tab == JournalTab.Map);

            for (int i = 0; i < tabButtons.Count; i++)
            {
                var img = tabButtons[i].GetComponent<Image>();
                img.color = (i == (int)tab) ? UITheme.StampRed : UITheme.BgCard;
            }
        }

        private void RefreshCombineLabels()
        {
            string titleA = !string.IsNullOrEmpty(slotAClueId) && BenVangCatalog.Clues.TryGetValue(slotAClueId, out var a) ? a.title : "(Nhấn để đặt Ô A)";
            string titleB = !string.IsNullOrEmpty(slotBClueId) && BenVangCatalog.Clues.TryGetValue(slotBClueId, out var b) ? b.title : "(Nhấn để đặt Ô B)";
            combineSlotAText.text = "A: " + titleA;
            combineSlotBText.text = "B: " + titleB;
        }

        public void Refresh(GameManager gm)
        {
            if (gm == null || root == null) return;
            bool visible = gm.CurrentState == GameState.Journal;
            root.SetActive(visible);
            if (!visible) return;

            // Objectives tab
            string objHtml = $"<b>CHƯƠNG HIỆN TẠI:</b> Chương {(int)gm.CurrentChapter}/6\n";
            if (gm.CurrentObjective != null)
                objHtml += $"<b>MỤC TIÊU:</b> <color=#7D2920>{gm.CurrentObjective.title}</color>\n{gm.CurrentObjective.description}\n\n";

            objHtml += "<b>TIẾN TRÌNH 6 CHƯƠNG:</b>\n";
            string[] chapters =
            {
                "1. Ca trực — Kiểm tra radio và nhận sóng 5.84 MHz",
                "2. Chuyến số 17 — Tìm danh sách ở bến cũ và hỏi Bà Sáu",
                "3. Con rạch cũ — Hỏi Ông Tư Lẫm và chèo xuồng vào Rạch Tràm",
                "4. Đêm nước lớn — Né Người Đứng Mũi Ghe, tìm Nhật ký người giữ trạm",
                "5. Hành khách số 9 — Tìm vật chứng tuổi thơ và đối chiếu trong Sổ tay",
                "6. Bến cuối — Đưa ra lựa chọn cuối cùng"
            };
            for (int i = 0; i < chapters.Length; i++)
            {
                int chNum = i + 1;
                string mark = (int)gm.CurrentChapter > chNum ? "[✓]" : ((int)gm.CurrentChapter == chNum ? "[►]" : "[ ]");
                objHtml += $"{mark} {chapters[i]}\n";
            }
            objHtml += $"\n<b>MỰC NƯỚC HIỆN TẠI:</b> {gm.Water.GetDisplayLabel()}\n";
            objHtml += $"<b>MANH MỐI ĐÃ THU:</b> {gm.Journal.GetCollectedClueCount()}/{gm.Journal.GetTotalClueCount()}";
            objectivesBodyText.text = objHtml;

            // Rebuild clue list only when collection changes
            var clues = gm.Journal.GetCollectedClueIds();
            string sig = string.Join("|", clues);
            if (sig != lastClueSignature)
            {
                lastClueSignature = sig;
                RebuildClueButtons(clues);
            }

            // Radio tab
            string rLog = "<b>NHẬT KÝ SÓNG VÔ TUYẾN (4.80 – 7.20 MHz)</b>\n\n";
            foreach (var s in BenVangCatalog.RadioSignals)
            {
                bool heard = gm.HasFlag(s.discoveredFlag);
                rLog += heard
                    ? $"● <b>{s.frequencyMHz:0.00} MHz — {s.stationLabel}</b>\n   “{s.transcript}”\n\n"
                    : $"○ {s.frequencyMHz:0.00} MHz — (Chưa ghi nhận)\n\n";
            }
            radioLogText.text = rLog;

            // Map tab
            mapBodyText.text =
                "SƠ ĐỒ TUYẾN KÊNH RẠCH MỘC HÓA (1998)\n" +
                "══════════════════════════════════════════════════════════\n" +
                "  [1] TRẠM LIÊN LẠC (z=-1)  ──► Máy Radio / Sổ trực / Bản đồ\n" +
                "          │\n" +
                "  [2] BẾN TÀU CŨ (z=2..12) ──► Hộp hồ sơ Chuyến 17 | Bậc nước ròng\n" +
                "          ├──► [3] HÀNG NƯỚC BÀ SÁU (x=+6)   |   ÔNG TƯ LẪM (x=-4)\n" +
                "          │\n" +
                "  [~] XUỒNG BA LÁ (z=13.3) ══► Kênh chính\n" +
                "          │\n" +
                "  [4] BẾN PHỤ (z=20.5)     ──► Van mực nước (Ròng / TB / Lớn) + Bụi sậy\n" +
                "          │\n" +
                "  [5] RẠCH TRÀM (z=22..44) ──► Nhà bỏ hoang (Nhật ký 1988) · ⚠ Thực thể\n" +
                "          │  (Chú ý: Nước ròng làm cạn lối vào rừng tràm)\n" +
                "  [6] VÙNG NGẬP SÂU (z=51) ──► Chiếc dép trẻ con (Ký ức 1988)\n" +
                "          │\n" +
                "  [7] BẾN CUỐI (z=63..71)  ──► Miếu nhỏ & Lựa chọn kết thúc\n";
            mapPlayerMarkerText.text = $"VỊ TRÍ HIỆN TẠI: {gm.CurrentZoneName}   |   MỰC NƯỚC: {gm.Water.GetDisplayLabel()}";
        }

        private void RebuildClueButtons(IReadOnlyList<string> clueIds)
        {
            for (int i = clueListContainer.childCount - 1; i >= 0; i--)
            {
                Destroy(clueListContainer.GetChild(i).gameObject);
            }

            if (clueIds.Count == 0)
            {
                var emptyRt = UITheme.CreateRect("Empty", clueListContainer, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
                emptyRt.gameObject.AddComponent<LayoutElement>().preferredHeight = 40f;
                UITheme.CreateText("EmptyTxt", emptyRt, "Chưa thu thập manh mối nào.", 14, UITheme.InkDark, TextAnchor.MiddleCenter);
                return;
            }

            foreach (var id in clueIds)
            {
                if (!BenVangCatalog.Clues.TryGetValue(id, out var def)) continue;
                var btnRect = UITheme.CreateRect("ClueBtn_" + id, clueListContainer, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
                btnRect.gameObject.AddComponent<LayoutElement>().preferredHeight = 40f;
                string capturedId = id;
                UITheme.CreateButton("Btn", btnRect, "• " + def.title, () => SelectClue(capturedId), UITheme.BgCard, UITheme.InkLight, 14);
            }

            if (string.IsNullOrEmpty(selectedClueId) && clueIds.Count > 0)
            {
                SelectClue(clueIds[0]);
            }
        }

        private void SelectClue(string clueId)
        {
            selectedClueId = clueId;
            if (BenVangCatalog.Clues.TryGetValue(clueId, out var def))
            {
                clueDetailText.text =
                    $"<b><size=19>{def.title}</size></b>\n" +
                    $"<color=#7D2920>Loại: {def.clueType} · Chương {(int)def.chapter}</color>\n\n" +
                    $"{def.detailText}";
            }
        }
    }
}
