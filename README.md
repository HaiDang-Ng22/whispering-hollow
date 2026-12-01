# Bến Vắng — Con Nước Không Trả Người

Game kinh dị tâm lý góc nhìn thứ nhất phát triển bằng Unity 6 (`6000.3.11f1`), lấy bối cảnh huyện Mộc Hóa, tỉnh Long An năm 1998.

## Tài liệu thiết kế

- GDD/TDD: [`Docs/Ben_Vang_GDD_Technical_Design_v0.1.docx`](Docs/Ben_Vang_GDD_Technical_Design_v0.1.docx)
- Hướng dẫn nhân vật Phúc và tự tạo nhân vật tiếp theo: [`Docs/TAO_NHAN_VAT_VA_LAM_TIEP_VI.md`](Docs/TAO_NHAN_VAT_VA_LAM_TIEP_VI.md)
- Thiết kế 3D và UI hồ sơ cho các nhân vật theo GDD: [`Docs/THIET_KE_NHAN_VAT_3D_VA_UI.md`](Docs/THIET_KE_NHAN_VAT_3D_VA_UI.md)
- Điểm khởi tạo màn chơi: [`WhisperingHollow/Assets/Scripts/BenVangPlaytest.cs`](WhisperingHollow/Assets/Scripts/BenVangPlaytest.cs)
- Scene chính: `WhisperingHollow/Assets/Scenes/BenVang_Playtest.unity`

## Kiến trúc hệ thống đã triển khai (`WhisperingHollow/Assets/Scripts/`)

- **`Core/`**: `GameEnums.cs`, `GameEvents.cs` (EventBus), `GameManager.cs` (quản lý 6 chương, story flags, checkpoint, 4 kết thúc).
- **`Data/`**: `GameDefinitions.cs` (`BenVangCatalog` chứa manh mối, quy tắc ghép manh mối, mục tiêu, 4 tần số radio, hội thoại phân nhánh, vật phẩm và kết thúc).
- **`Player/` & `Interaction/`**: `IInteractable.cs`, `InteractableProp.cs`, `PlayerController.cs` (đi bộ, chạy, ngồi thấp, đèn dầu, lội nước), `PlayerInteractor.cs` (raycast hỗ trợ nhấn `E` và giữ `E`).
- **`Gameplay/`**:
  - `RadioController.cs`: Máy vô tuyến sóng ngắn `4.80 – 7.20 MHz` với 4 tín hiệu (`5.12`, `5.84`, `6.35`, `6.92 MHz`).
  - `WaterLevelController.cs`: 3 trạng thái mực nước (`Nước ròng`, `Nước trung bình`, `Nước lớn`) thay đổi vật chứng lộ ra dưới bến và đường đi của xuồng/người chơi.
  - `BoatController.cs`: Điều khiển xuồng ba lá thủ công (`W/S/A/D`) và cập/rời 5 bến dọc rạch.
  - `ClueJournalManager.cs`: Sổ tay lưu manh mối và cơ chế **đối chiếu 2 manh mối** để giải mã Hành khách số 9.
  - `DialogueManager.cs`: Hội thoại đa tuyến có lựa chọn và điều kiện kiểm chứng manh mối (Bà Sáu, Ông Tư Lẫm).
  - `HidingSpot.cs`: Vùng bụi sậy ẩn nấp ven rạch.
- **`AI/`**: `EntityAIController.cs` (Người Đứng Mũi Ghe với state machine `Dormant → Warning → Searching → Pursuing → LostTarget → Reset`).
- **`Audio/`**: `ProceduralAudioManager.cs` (tạo âm thanh đêm, nước, mái chèo, nhiễu radio, cửa gỗ, công tắc và cảnh báo thực thể).
- **`World/`**: `BenVangWorldBuilder.cs`, `EnvironmentMotion.cs` (dựng đầy đủ 7 khu vực: Trạm liên lạc → Bến tàu cũ → Hàng nước Bà Sáu & Ông Tư Lẫm → Bến phụ & Van nước → Rạch Tràm & Nhà bỏ hoang → Vùng ngập sâu → Bến cuối).
- **`UI/`**: `UITheme.cs`, `BenVangUIManager.cs`, `BenVangHUDView.cs`, `BenVangJournalView.cs`, `BenVangRadioView.cs`, `BenVangMenuAndScreensView.cs` (Main Menu, HUD tối giản, Sổ tay đối chiếu manh mối, Máy dò sóng Radio, Hội thoại, Pause/Save/Load, Settings & Trợ năng, Màn hình 4 Kết thúc).
- **`Save/`**: `SaveSystem.cs` (lưu/tải JSON có versioning và fallback khi dữ liệu lỗi tại `Application.persistentDataPath`).

## Mở và chơi trong Unity

1. Mở thư mục `WhisperingHollow` trong Unity Hub bằng Unity `6000.3.11f1`.
2. Mở scene `Assets/Scenes/BenVang_Playtest.unity` (hoặc chạy menu **Bến Vắng → Build or Reset Playtest Scene** nếu cần dựng lại).
3. Trong tab **Game**, chọn tỉ lệ **16:9** và **Scale: Fit** (uGUI tự co giãn theo `1920x1080`).
4. Nhấn **Play** để vào **Menu chính**.

## Điều khiển

- `W A S D`: Di chuyển / Chèo xuồng (`W/S` tiến lùi, `A/D` lái)
- `Shift`: Chạy nhanh
- `V`: Bật/tắt góc nhìn thứ ba để xem nhân vật toàn thân
- `C`: Ngồi thấp / Ẩn nấp trong bụi sậy
- `F`: Bật/tắt đèn dầu cầm tay (cần tắt đèn và cúi thấp khi gặp Người Đứng Mũi Ghe)
- `E` (Nhấn hoặc Giữ): Tương tác, đóng/mở cửa, lên/cập bến xuồng, xoay van mực nước
- `A / D` (trong giao diện Radio): Dò tần số vô tuyến; `Space / E`: Nghe & ghi tín hiệu
- `Tab`: Mở/đóng Sổ tay công tác & Đối chiếu manh mối
- `Esc`: Tạm dừng / Lưu & Tải game / Cài đặt
- `1 / 2 / 3 / 4`: Chọn thoại hoặc lựa chọn Kết thúc tại Bến cuối

## Nhân vật người chơi

Phúc có tạo hình khối 3D gồm mặt, thân, tay, chân và trang phục miền Tây. Trong Menu chính có thể xem toàn thân; lúc chơi góc nhìn thứ nhất hiện tay cử động và đèn dầu. Mã tạo hình nằm ở `WhisperingHollow/Assets/Scripts/Player/PhucCharacterVisual.cs`. Làm theo [hướng dẫn tạo nhân vật tiếp theo](Docs/TAO_NHAN_VAT_VA_LAM_TIEP_VI.md) để lắp nhân vật bằng khối 3D, lưu Prefab và gắn hoạt ảnh.

## Nội dung & 4 Kết thúc

1. **Rời bến**: Hoàn thành ca trực nhưng bỏ qua bí mật.
2. **Chuyến đò hoàn tất**: Chọn bước lên mũi ghe tại Bến cuối.
3. **Người giữ bến**: Ở lại trạm tiếp tục canh sóng `23:47`.
4. **Người chưa từng cập bến (Bí mật)**: Thu thập Danh sách 1988, Nhật ký người giữ trạm, Chiếc dép trẻ con và **đối chiếu 2 manh mối** trong Sổ tay để giải mã Hành khách số 9.

*Lưu ý: Mộc Hóa, Long An (1998) là bối cảnh địa danh lịch sử tham khảo; vụ mất tích chuyến đò số 17 năm 1988 và các yếu tố siêu nhiên là hư cấu sáng tác.*
