using System;
using System.Collections.Generic;
using BenVang.Core;

namespace BenVang.Data
{
    [Serializable]
    public class ClueDefinition
    {
        public string id;
        public string title;
        public string summary;
        public string detailText;
        public ClueType clueType;
        public ChapterId chapter;
        public bool isRequired;
    }

    [Serializable]
    public class ClueCombinationRule
    {
        public string clueA;
        public string clueB;
        public string resultClueId;
        public string unlockFlag;
        public string deductionMessage;
    }

    [Serializable]
    public class ObjectiveDefinition
    {
        public string id;
        public string title;
        public string description;
        public ChapterId chapter;
    }

    [Serializable]
    public class RadioSignalDefinition
    {
        public string id;
        public float frequencyMHz;
        public string stationLabel;
        public string speaker;
        public string transcript;
        public ChapterId minChapter;
        public string discoveredFlag;
        public string grantClueId;
        public bool isDistressSignal;
        public float pulseRateHz;
    }

    [Serializable]
    public class ItemDefinition
    {
        public string id;
        public string displayName;
        public string description;
        public bool isKeyItem;
    }

    [Serializable]
    public class DialogueChoice
    {
        public string label;
        public string nextNodeId;
        public string requiredFlag;
        public string requiredClueId;
        public string setFlagOnChoose;
        public string grantClueOnChoose;
        public string grantItemOnChoose;
    }

    [Serializable]
    public class DialogueLine
    {
        public string speaker;
        public string text;
        public float autoDuration = 5f;
    }

    [Serializable]
    public class DialogueNode
    {
        public string id;
        public List<DialogueLine> lines = new List<DialogueLine>();
        public List<DialogueChoice> choices = new List<DialogueChoice>();
        public string setFlagOnComplete;
        public string grantClueOnComplete;
        public string grantItemOnComplete;
    }

    [Serializable]
    public class EndingDefinition
    {
        public EndingType endingType;
        public string code;
        public string title;
        public string subtitle;
        public string epilogue;
    }

    /// <summary>Central static catalog separating narrative/design data from gameplay logic (GDD Section 7.4 & 8).</summary>
    public static class BenVangCatalog
    {
        public static readonly Dictionary<string, ClueDefinition> Clues = new Dictionary<string, ClueDefinition>();
        public static readonly List<ClueCombinationRule> CombinationRules = new List<ClueCombinationRule>();
        public static readonly Dictionary<string, ObjectiveDefinition> Objectives = new Dictionary<string, ObjectiveDefinition>();
        public static readonly List<RadioSignalDefinition> RadioSignals = new List<RadioSignalDefinition>();
        public static readonly Dictionary<string, ItemDefinition> Items = new Dictionary<string, ItemDefinition>();
        public static readonly Dictionary<string, DialogueNode> Dialogues = new Dictionary<string, DialogueNode>();
        public static readonly Dictionary<EndingType, EndingDefinition> Endings = new Dictionary<EndingType, EndingDefinition>();

        private static bool initialized;

        public static void EnsureInitialized()
        {
            if (initialized) return;
            initialized = true;
            BuildClues();
            BuildCombinationRules();
            BuildObjectives();
            BuildRadioSignals();
            BuildItems();
            BuildDialogues();
            BuildEndings();
        }

        private static void AddClue(ClueDefinition c) => Clues[c.id] = c;
        private static void AddObjective(ObjectiveDefinition o) => Objectives[o.id] = o;
        private static void AddItem(ItemDefinition i) => Items[i.id] = i;
        private static void AddDialogue(DialogueNode d) => Dialogues[d.id] = d;
        private static void AddEnding(EndingDefinition e) => Endings[e.endingType] = e;

        private static void BuildClues()
        {
            AddClue(new ClueDefinition
            {
                id = "clue_duty_log",
                title = "Sổ trực mực nước 1998",
                summary = "Mực nước Đồng Tháp Mười dâng bất thường trong ca trực.",
                detailText = "Ghi chép bàn trực ngày 14/10/1998: Mực nước Rạch Tràm lên nhanh dù trời không mưa. Có ghi chú cũ từ năm 1988: 'Đừng trả lời sóng 5.84 MHz sau nửa đêm.'",
                clueType = ClueType.Document,
                chapter = ChapterId.Chapter1_CaTruc,
                isRequired = false
            });

            AddClue(new ClueDefinition
            {
                id = "clue_radio_2347",
                title = "Tín hiệu vô tuyến 23:47 (5.84 MHz)",
                summary = "Giọng gọi khẩn từ chuyến đò mất tích hỏi đường về Mộc Hóa.",
                detailText = "Tần số 5.84 MHz lúc 23:47: 'Bến ơi… còn ai trực không? Chuyến đò về Mộc Hóa còn chạy không?' Kèm tiếng mái chèo đều nhịp giữa nền nhiễu.",
                clueType = ClueType.RadioSignal,
                chapter = ChapterId.Chapter1_CaTruc,
                isRequired = true
            });

            AddClue(new ClueDefinition
            {
                id = "clue_manifest_1988",
                title = "Danh sách chuyến đò số 17 (1988)",
                summary = "Tám hành khách, không tên người lái, có dòng gạch số 9.",
                detailText = "Biên bản chuyến số 17 rời bến phụ mùa nước nổi 1988: 8 hành khách đã điểm danh. Không ghi tên tài công. Dưới cùng có dòng mực đỏ bị gạch nhòe: 'Hành khách số 9 — chưa cập bến.'",
                clueType = ClueType.Document,
                chapter = ChapterId.Chapter2_ChuyenSo17,
                isRequired = true
            });

            AddClue(new ClueDefinition
            {
                id = "clue_basau_testimony",
                title = "Lời kể của Bà Sáu",
                summary = "Sổ ghi 8 người, nhưng sáng hôm sau nghe 9 tiếng gọi.",
                detailText = "Bà Sáu bán hàng nước ven bến khẳng định tối đó ghe chỉ chở 8 người. Nhưng khi kiểm lại lúc mờ sáng, người dân ven rạch đếm được 9 tiếng gọi đò và ghe trôi không nổ máy.",
                clueType = ClueType.Testimony,
                chapter = ChapterId.Chapter2_ChuyenSo17,
                isRequired = true
            });

            AddClue(new ClueDefinition
            {
                id = "clue_canal_map",
                title = "Bản đồ Rạch Tràm bị gạch",
                summary = "Một nhánh rạch dẫn vào rừng tràm bị xóa khỏi hải đồ chính.",
                detailText = "Bản đồ giấy trên bàn trực có một nhánh kênh nhỏ nối từ Bến phụ qua Bến cọc vào Rạch Tràm. Ai đó đã lấy bút chì gạch đè lên ký hiệu bến phụ.",
                clueType = ClueType.Document,
                chapter = ChapterId.Chapter3_ConRachCu,
                isRequired = true
            });

            AddClue(new ClueDefinition
            {
                id = "clue_ong_tu_warning",
                title = "Lời dặn của Ông Tư Lẫm",
                summary = "Gặp Người Đứng Mũi Ghe phải tắt đèn dầu, cúi thấp trong lau sậy.",
                detailText = "Ông Tư Lẫm dặn: 'Khi nghe tiếng mái chèo im bặt mà nước vẫn vỗ mạn ghe, tắt ngay đèn dầu (F) và ngồi thấp (C) vào bụi sậy. Nó tìm ánh lửa và tiếng động.'",
                clueType = ClueType.Testimony,
                chapter = ChapterId.Chapter3_ConRachCu,
                isRequired = false
            });

            AddClue(new ClueDefinition
            {
                id = "clue_sunken_tag",
                title = "Thẻ hành lý số 09 (lộ khi nước ròng)",
                summary = "Thẻ gỗ khắc số 09 vướng dưới chân bậc bến cũ.",
                detailText = "Tìm thấy dưới bùn khi mực nước xuống thấp: mảnh thẻ gỗ sơn đỏ phai, khắc số '09 - Đò 17' cùng nét vẽ nhỏ hình chiếc ghe.",
                clueType = ClueType.Evidence,
                chapter = ChapterId.Chapter3_ConRachCu,
                isRequired = false
            });

            AddClue(new ClueDefinition
            {
                id = "clue_keeper_diary",
                title = "Nhật ký người giữ trạm 1988",
                summary = "Đêm 1988, một đứa trẻ 7 tuổi bị bỏ lại bên bến phụ trước khi ghe mất tích.",
                detailText = "Trích nhật ký tìm thấy ở nhà bỏ hoang Rạch Tràm: 'Tôi đã kéo thằng bé lên bờ khi nước tràn mạn. Nhưng tên nó vẫn nằm trong sổ chuyến 17. Từ đó, đêm nào nước lớn, con đò cũng quay lại đòi đủ chín người.'",
                clueType = ClueType.Document,
                chapter = ChapterId.Chapter4_DemNuocLon,
                isRequired = true
            });

            AddClue(new ClueDefinition
            {
                id = "clue_radio_692",
                title = "Băng ghi âm cuối năm 1988 (6.92 MHz)",
                summary = "Giọng người giữ trạm cũ đọc tên đứa trẻ: 'Thành Phúc… đừng lên ghe.'",
                detailText = "Tín hiệu yếu tại 6.92 MHz trong trạm lưu trữ: 'Nếu ai nhận được bản trực này… thằng nhỏ tên Phúc đã được gửi lên bờ Mộc Hóa. Đừng để sổ bến gạch tên nó.'",
                clueType = ClueType.RadioSignal,
                chapter = ChapterId.Chapter5_HanhKhachSo9,
                isRequired = false
            });

            AddClue(new ClueDefinition
            {
                id = "clue_child_sandal",
                title = "Chiếc dép trẻ con",
                summary = "Chiếc dép nhựa nhỏ dính bùn khô, gắn với ký ức đứt đoạn của Phúc.",
                detailText = "Chiếc dép trẻ con bên rìa vùng ngập sâu. Vừa chạm vào, Phúc nhớ lại hơi lạnh nước nổi, bàn tay nắm chặt cổ tay mình kéo lên khỏi mũi ghe năm 1988.",
                clueType = ClueType.Memory,
                chapter = ChapterId.Chapter5_HanhKhachSo9,
                isRequired = false
            });

            AddClue(new ClueDefinition
            {
                id = "clue_deduction_nine",
                title = "Đối chiếu: Mâu thuẫn 8 và 9",
                summary = "Danh sách gạch mất một người, nhưng tiếng gọi đêm đó có tới chín.",
                detailText = "Đối chiếu giữa Danh sách chuyến 17 và lời kể Bà Sáu xác nhận: chuyến đò năm 1988 vốn có 9 người, không phải 8. Một người đã không đi hết hành trình.",
                clueType = ClueType.Memory,
                chapter = ChapterId.Chapter3_ConRachCu,
                isRequired = false
            });

            AddClue(new ClueDefinition
            {
                id = "clue_deduction_passenger9",
                title = "Sự thật: Hành khách số 9 là Phúc",
                summary = "Nguyễn Thành Phúc chính là đứa trẻ được cứu khỏi chuyến đò số 17.",
                detailText = "Ghép Nhật ký người giữ trạm 1988 với Chiếc dép trẻ con: năm 1988, Phúc (7 tuổi) là Hành khách số 9 được kéo lên bờ trước khi ghe mất tích. Ký ức bị phong tỏa khiến anh quay lại đúng bến tàu này 10 năm sau.",
                clueType = ClueType.Memory,
                chapter = ChapterId.Chapter5_HanhKhachSo9,
                isRequired = false
            });
        }

        private static void BuildCombinationRules()
        {
            CombinationRules.Add(new ClueCombinationRule
            {
                clueA = "clue_manifest_1988",
                clueB = "clue_basau_testimony",
                resultClueId = "clue_deduction_nine",
                unlockFlag = "DeducedNinePassengers",
                deductionMessage = "Đối chiếu thành công: Sổ ghi 8 người nhưng đêm đó có 9 tiếng gọi — Hành khách số 9 là thật!"
            });

            CombinationRules.Add(new ClueCombinationRule
            {
                clueA = "clue_keeper_diary",
                clueB = "clue_child_sandal",
                resultClueId = "clue_deduction_passenger9",
                unlockFlag = "IdentifiedPassenger9",
                deductionMessage = "Giải mã Hành khách số 9: Đứa trẻ được kéo khỏi chuyến đò năm 1988 chính là Nguyễn Thành Phúc."
            });
        }

        private static void BuildObjectives()
        {
            AddObjective(new ObjectiveDefinition
            {
                id = "obj_ch1_radio",
                title = "Ca trực đêm 23:47",
                description = "Kiểm tra máy vô tuyến trong trạm liên lạc và dò tần số 5.84 MHz.",
                chapter = ChapterId.Chapter1_CaTruc
            });
            AddObjective(new ObjectiveDefinition
            {
                id = "obj_ch2_manifest",
                title = "Chuyến đò số 17",
                description = "Tìm danh sách chuyến đò tại bến tàu cũ và hỏi chuyện Bà Sáu ven kênh.",
                chapter = ChapterId.Chapter2_ChuyenSo17
            });
            AddObjective(new ObjectiveDefinition
            {
                id = "obj_ch3_rach_tram",
                title = "Con rạch cũ",
                description = "Hỏi Ông Tư Lẫm ở mé bến, mở bản đồ rạch và chèo xuồng vào Rạch Tràm.",
                chapter = ChapterId.Chapter3_ConRachCu
            });
            AddObjective(new ObjectiveDefinition
            {
                id = "obj_ch4_diary",
                title = "Đêm nước lớn",
                description = "Tìm nhật ký người giữ trạm tại nhà bỏ hoang trong Rạch Tràm. Cẩn thận Người Đứng Mũi Ghe.",
                chapter = ChapterId.Chapter4_DemNuocLon
            });
            AddObjective(new ObjectiveDefinition
            {
                id = "obj_ch5_memory",
                title = "Hành khách số 9",
                description = "Tìm vật chứng tuổi thơ ở vùng ngập sâu (hoặc rà sóng 6.92 MHz) và đối chiếu trong Sổ tay (Tab).",
                chapter = ChapterId.Chapter5_HanhKhachSo9
            });
            AddObjective(new ObjectiveDefinition
            {
                id = "obj_ch6_ending",
                title = "Bến cuối",
                description = "Tiến tới Bến cuối phía bắc vùng ngập và đưa ra lựa chọn cuối cùng.",
                chapter = ChapterId.Chapter6_BenCuoi
            });
        }

        private static void BuildRadioSignals()
        {
            RadioSignals.Add(new RadioSignalDefinition
            {
                id = "sig_weather",
                frequencyMHz = 5.12f,
                stationLabel = "Đài Khí Tượng Mộc Hóa",
                speaker = "Phát thanh viên",
                transcript = "Bản tin thủy văn 1998: Đỉnh lũ Đồng Tháp Mười đang về. Các trạm rạch nhánh chú ý theo dõi cột đo mực nước.",
                minChapter = ChapterId.Chapter1_CaTruc,
                discoveredFlag = "HeardWeather_512",
                grantClueId = "",
                isDistressSignal = false,
                pulseRateHz = 1.2f
            });

            RadioSignals.Add(new RadioSignalDefinition
            {
                id = "sig_2347",
                frequencyMHz = 5.84f,
                stationLabel = "Kênh Trực Đêm · Chuyến 17",
                speaker = "Tín hiệu lạ (23:47)",
                transcript = "“Bến ơi… còn ai trực không? Chuyến đò về Mộc Hóa còn chạy không? Trên ghe có tám người… sao tôi nghe còn thiếu một?”",
                minChapter = ChapterId.Chapter1_CaTruc,
                discoveredFlag = "HeardSignal_2347",
                grantClueId = "clue_radio_2347",
                isDistressSignal = true,
                pulseRateHz = 2.4f
            });

            RadioSignals.Add(new RadioSignalDefinition
            {
                id = "sig_rachtram",
                frequencyMHz = 6.35f,
                stationLabel = "Tạp âm Rạch Tràm",
                speaker = "Tiếng vọng trên sóng",
                transcript = "…tiếng mái chèo nhịp đôi… rồi im bặt. Một giọng thì thầm đếm từ một đến chín giữa tiếng nước vỗ mạn ghe.",
                minChapter = ChapterId.Chapter2_ChuyenSo17,
                discoveredFlag = "HeardRachTram_635",
                grantClueId = "",
                isDistressSignal = true,
                pulseRateHz = 3.1f
            });

            RadioSignals.Add(new RadioSignalDefinition
            {
                id = "sig_keeper1988",
                frequencyMHz = 6.92f,
                stationLabel = "Băng lưu trạm trưởng (1988)",
                speaker = "Trạm trưởng cũ",
                transcript = "“Thằng nhỏ tên Phúc đã được tôi kéo lên bờ Mộc Hóa. Đừng để sổ bến gạch tên nó… con nước sẽ không trả người nếu thiếu dấu.”",
                minChapter = ChapterId.Chapter3_ConRachCu,
                discoveredFlag = "HeardKeeperTape_692",
                grantClueId = "clue_radio_692",
                isDistressSignal = false,
                pulseRateHz = 1.8f
            });
        }

        private static void BuildItems()
        {
            AddItem(new ItemDefinition
            {
                id = "item_lantern",
                displayName = "Đèn dầu bão cầm tay",
                description = "Chiếu sáng vùng nước tối (phím F), nhưng ánh lửa dễ thu hút Người Đứng Mũi Ghe.",
                isKeyItem = true
            });
            AddItem(new ItemDefinition
            {
                id = "item_manifest",
                displayName = "Bản sao danh sách chuyến 17",
                description = "Tờ giấy ố vàng ghi 8 hành khách năm 1988 và dòng số 9 bị gạch.",
                isKeyItem = true
            });
            AddItem(new ItemDefinition
            {
                id = "item_sluice_key",
                displayName = "Tay quay van mực nước",
                description = "Dụng cụ cũ của trạm dùng để xả hoặc giữ nước tại cống bến phụ.",
                isKeyItem = true
            });
            AddItem(new ItemDefinition
            {
                id = "item_child_sandal",
                displayName = "Chiếc dép trẻ con (1988)",
                description = "Vật chứng cá nhân còn sót lại từ đêm chuyến đò số 17 mất tích.",
                isKeyItem = true
            });
        }

        private static void BuildDialogues()
        {
            // Bà Sáu conversation
            AddDialogue(new DialogueNode
            {
                id = "dlg_basau_intro",
                lines = new List<DialogueLine>
                {
                    new DialogueLine { speaker = "Bà Sáu", text = "Khuya vậy mà cậu Phúc còn ra ngoài bến? Gió chướng thổi lạnh lắm đó.", autoDuration = 4.5f },
                    new DialogueLine { speaker = "Phúc", text = "Dạ bà Sáu, con kiểm tra lại sổ chuyến cũ. Hồi năm 1988 có chuyến đò số 17 bị mất tích gần đây phải không bà?", autoDuration = 5f },
                    new DialogueLine { speaker = "Bà Sáu", text = "Chuyến đó… chỉ có tám người thôi con. Mà sáng ra, mấy ghe hàng đi sớm nói họ nghe tới chín tiếng gọi từ ngoài rạch.", autoDuration = 5.5f }
                },
                choices = new List<DialogueChoice>
                {
                    new DialogueChoice
                    {
                        label = "Hỏi kỹ về chín tiếng gọi và người lái đò",
                        nextNodeId = "dlg_basau_detail",
                        setFlagOnChoose = "TalkedToBaSau"
                    },
                    new DialogueChoice
                    {
                        label = "[Đối chất] Đưa danh sách có dòng 'Hành khách số 9'",
                        nextNodeId = "dlg_basau_confront",
                        requiredClueId = "clue_manifest_1988",
                        setFlagOnChoose = "TalkedToBaSau"
                    },
                    new DialogueChoice
                    {
                        label = "Cảm ơn bà, con đi kiểm tra tiếp",
                        nextNodeId = "",
                        setFlagOnChoose = "TalkedToBaSau"
                    }
                },
                grantClueOnComplete = "clue_basau_testimony"
            });

            AddDialogue(new DialogueNode
            {
                id = "dlg_basau_detail",
                lines = new List<DialogueLine>
                {
                    new DialogueLine { speaker = "Bà Sáu", text = "Lúc người ta tìm thấy xác ghe kẹt trong bụi tràm, máy ghe không hề nổ. Nước chảy xiết mà mũi ghe cứ quay ngược về phía bến.", autoDuration = 5.5f },
                    new DialogueLine { speaker = "Bà Sáu", text = "Cậu muốn vô Rạch Tràm thì hỏi ông Tư Lẫm ngoài đầu cầu ván. Ông ấy biết đường luồng mùa nước nổi.", autoDuration = 5f }
                }
            });

            AddDialogue(new DialogueNode
            {
                id = "dlg_basau_confront",
                lines = new List<DialogueLine>
                {
                    new DialogueLine { speaker = "Bà Sáu", text = "Trời đất… tờ giấy đó ai gạch vậy? Đêm đó có một đứa nhỏ mặc áo rộng thùng thình đi theo người lớn, nhưng lúc ghe trôi dạt thì không thấy đâu.", autoDuration = 6f },
                    new DialogueLine { speaker = "Phúc", text = "(Trong đầu thoáng nhói… tiếng nước tràn mạn ghe và bàn tay ai đó kéo cổ tay mình.)", autoDuration = 4.5f }
                },
                setFlagOnComplete = "BaSauConfirmedChild"
            });

            // Ông Tư Lẫm conversation
            AddDialogue(new DialogueNode
            {
                id = "dlg_ongtu_intro",
                lines = new List<DialogueLine>
                {
                    new DialogueLine { speaker = "Ông Tư Lẫm", text = "Cậu kỹ thuật mới xuống trạm hả? Khuya rồi đừng chèo xuồng vô Rạch Tràm một mình.", autoDuration = 4.5f }
                },
                choices = new List<DialogueChoice>
                {
                    new DialogueChoice
                    {
                        label = "Hỏi cách nhận biết và tránh nguy hiểm trên rạch",
                        nextNodeId = "dlg_ongtu_rules",
                        setFlagOnChoose = "TalkedToOngTu"
                    },
                    new DialogueChoice
                    {
                        label = "Xin tay quay van xả nước bến phụ",
                        nextNodeId = "dlg_ongtu_sluice",
                        requiredFlag = "FoundManifest_1988",
                        setFlagOnChoose = "TalkedToOngTu"
                    },
                    new DialogueChoice
                    {
                        label = "Để con tự đi xem thử",
                        nextNodeId = ""
                    }
                }
            });

            AddDialogue(new DialogueNode
            {
                id = "dlg_ongtu_rules",
                lines = new List<DialogueLine>
                {
                    new DialogueLine { speaker = "Ông Tư Lẫm", text = "Trong rạch có cái bóng đứng mũi ghe. Khi nào thấy mái chèo tự nhiên im re, đèn dầu chao dù lặng gió, radio rè lên… là nó tới gần rồi đó.", autoDuration = 6f },
                    new DialogueLine { speaker = "Ông Tư Lẫm", text = "Nhớ kỹ: tắt đèn dầu (F), cúi thấp người (C) núp vô bụi sậy hoặc đứng yên trong chòi. Đừng dọi đèn thẳng vô mặt nó.", autoDuration = 5.5f }
                },
                grantClueOnComplete = "clue_ong_tu_warning"
            });

            AddDialogue(new DialogueNode
            {
                id = "dlg_ongtu_sluice",
                lines = new List<DialogueLine>
                {
                    new DialogueLine { speaker = "Ông Tư Lẫm", text = "Cậu tìm tới tận sổ chuyến 17 rồi sao… Cầm lấy tay quay van cống bến phụ này. Hạ nước ròng để tìm vật dưới bùn, hoặc dâng nước lớn để xuồng qua rừng tràm.", autoDuration = 6f }
                },
                grantItemOnComplete = "item_sluice_key",
                setFlagOnComplete = "HasSluiceKey"
            });
        }

        private static void BuildEndings()
        {
            AddEnding(new EndingDefinition
            {
                endingType = EndingType.RoiBen,
                code = "ENDING 01",
                title = "Rời bến",
                subtitle = "Hoàn thành ca trực nhưng khép lại hồ sơ",
                epilogue = "Khi trời vừa hửng sáng trên sông Vàm Cỏ Tây, Phúc rời khỏi bến tàu Mộc Hóa. Sổ trực vẫn ghi đủ tám người trên chuyến đò năm cũ, còn câu hỏi về tiếng gọi lúc 23:47 bị bỏ lại phía sau màn sương."
            });

            AddEnding(new EndingDefinition
            {
                endingType = EndingType.ChuyenDoHoanTat,
                code = "ENDING 02",
                title = "Chuyến đò hoàn tất",
                subtitle = "Bước lên mũi ghe trong sương",
                epilogue = "Ngọn đèn dầu trên mũi ghe trôi khuất vào rạch tràm lặng sóng. Sáng hôm sau, trạm trưởng mới xuống nhận ca thấy máy radio vẫn ấm, và trên sổ bến xuất hiện một dòng mực mới: “Chuyến số 17 – 9 hành khách – Đã cập bến.”"
            });

            AddEnding(new EndingDefinition
            {
                endingType = EndingType.NguoiGiuBen,
                code = "ENDING 03",
                title = "Người giữ bến",
                subtitle = "Ở lại trạm liên lạc canh con nước",
                epilogue = "Phúc quay về bàn trực, châm lại ngọn đèn dầu và mở khóa tần số 5.84 MHz. Đêm sau, đúng 23:47, radio lại rè lên câu hỏi quen thuộc: “Bến ơi… còn ai trực không?” — Lần này, có người trả lời."
            });

            AddEnding(new EndingDefinition
            {
                endingType = EndingType.NguoiChuaTungCapBen,
                code = "ENDING 04 · BÍ MẬT",
                title = "Người chưa từng cập bến",
                subtitle = "Giải mã ký ức Hành khách số 9",
                epilogue = "Phúc đặt chiếc dép trẻ con lên bệ miếu bến cuối, đối chiếu hoàn chỉnh tên mình bên dòng gạch số 9. Mười năm trước anh đã được kéo lên bờ Mộc Hóa, nhưng một phần ký ức vẫn mắc kẹt nơi con rạch. Khi chiếc đèn dầu cuối bến tắt lịm, mặt nước phẳng lặng trở lại — chuyến đò năm 1988 cuối cùng cũng tan vào bình minh Đồng Tháp Mười."
            });
        }
    }
}
