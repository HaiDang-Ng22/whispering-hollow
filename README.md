# Bến Vắng — Con Nước Không Trả Người

Prototype kinh dị tâm lý góc nhìn thứ nhất, phát triển bằng Unity 6. Câu chuyện theo chân Nguyễn Thành Phúc, kỹ thuật viên liên lạc đường thủy ở Mộc Hóa năm 1998.

## Tài liệu thiết kế

- GDD/TDD: [`Docs/Ben_Vang_GDD_Technical_Design_v0.1.docx`](Docs/Ben_Vang_GDD_Technical_Design_v0.1.docx)
- Mã gameplay và dựng màn chơi: [`WhisperingHollow/Assets/Scripts/BenVangPlaytest.cs`](WhisperingHollow/Assets/Scripts/BenVangPlaytest.cs)
- Scene dựng tự động: `WhisperingHollow/Assets/Scenes/BenVang_Playtest.unity`

## Mở và chơi thử

1. Clone repository:

   ```bash
   git clone https://github.com/HaiDang-Ng22/whispering-hollow.git
   ```

2. Trong Unity Hub, mở thư mục `whispering-hollow/WhisperingHollow` bằng Unity `6000.3.11f1`.
3. Chờ Unity import package. Scene `Assets/Scenes/BenVang_Playtest.unity` được tạo tự động lần đầu mở project.
4. Mở scene. Trong tab **Game**, chọn khung hình **16:9** và thu **Scale** về **Fit** để xem trọn HUD.
5. Nhấn **Play**. Nhấn chuột trái trong Game view để khóa chuột.

Nếu cần dựng lại scene, chọn **Bến Vắng → Build or Reset Playtest Scene**. Scene dùng hình khối và vật liệu tạo lúc chạy, không cần tải thêm asset.

## Điều khiển

- `W A S D`: di chuyển theo hướng nhìn; đi chéo đã được giới hạn cùng tốc độ
- `Shift`: chạy
- `Chuột`: nhìn ngang và dọc
- `E`: tương tác
- `E` tại cửa nhà: mở/đóng cửa; `F` hoặc `E` tại công tắc: bật/tắt đèn dầu
- `Tab`: mở/đóng sổ tay manh mối
- `Esc`: thả chuột
- `1 / 2 / 3`: chọn kết thúc ở Bến cuối
- `R`: chơi lại sau khi kết thúc

## Nội dung prototype

Trạm liên lạc → tín hiệu radio lúc 23:47 → danh sách chuyến đò số 17 → lời kể của Bà Sáu → xuồng ba lá → Người Đứng Mũi Ghe → lựa chọn tại Bến cuối. Chiếc dép trẻ con là manh mối tùy chọn về mối liên hệ tuổi thơ của Phúc với hành khách số 9.

Khu mở đầu là chòi trực ven kênh với sàn gỗ kê cao, vách ván xẻ, cửa chớp, mái đua, cửa gỗ có thể đóng mở và đèn dầu có công tắc. Bàn trực có radio, sổ ghi mực nước, bản đồ rạch, ca men và bình thủy; góc nghỉ có chiếu đan, giỏ tre. Ngoại cảnh có bờ bùn, tràm, lau sậy, mây trôi và mặt kênh gợn phản ánh trăng. Âm thanh đêm, nước, nhiễu radio, cửa và công tắc được tạo trực tiếp trong game, không cần tải thêm audio. Đây là trạm hư cấu phục vụ gameplay, không phải bản phục dựng một ngôi nhà cụ thể.

## Cập nhật và đẩy code

Sau khi sửa file và đã kiểm tra thay đổi, từ thư mục repository chạy:

```bash
git status
git add README.md .gitignore Docs WhisperingHollow/Assets WhisperingHollow/Packages WhisperingHollow/ProjectSettings
git commit -m "Describe the change"
git push origin main
```

Chỉ `git add` các file muốn đưa vào commit. `.gitignore` đã loại `Library`, `Temp`, `Logs`, `UserSettings`, file project IDE và bản build local.

## Phạm vi hiện tại

Đây là vertical slice để kiểm tra nhịp khám phá và trình tự manh mối. Môi trường chưa có art final, thoại thu âm, save/load, AI truy đuổi, puzzle ghép sổ chuyến hoặc toàn bộ sáu chương. Vụ mất tích năm 1988 và các yếu tố siêu nhiên là hư cấu theo GDD.
