# Thiết kế nhân vật 3D và UI hồ sơ — Bến Vắng

Tài liệu này làm brief tạo model bằng Tripo và thống nhất cách đưa nhân vật vào Unity. Cốt truyện lấy theo GDD. Chi tiết không được GDD quy định (như tuổi NPC, màu trang phục, chiều cao) được đánh dấu **đề xuất mỹ thuật**, có thể đổi mà không ảnh hưởng nội dung truyện.

## Quy chuẩn chung

- Bối cảnh Mộc Hóa hư cấu, mùa nước nổi, năm 1998; thẩm mỹ đời thường Nam Bộ, vải cotton cũ, tre, gỗ ngấm nước, nón lá, đèn dầu. Tránh cổ trang/fantasy.
- Phong cách kinh dị tâm lý hiện thực cách điệu, tỷ lệ người tự nhiên, màu trầm ít bão hòa. Gương mặt và bàn tay đọc rõ dưới ánh trăng lạnh/đèn dầu ấm.
- Tạo model toàn thân, **A-pose**, bàn tay đủ ngón, bàn chân đầy đủ, hướng nhìn thẳng, không bệ đứng. Nếu có rig, chọn Biped/Humanoid.
- Xuất FBX cùng texture PBR; GLB dùng xem nhanh. Giữ đạo cụ (nón, đèn, ghe) thành model riêng, không dính cứng vào nhân vật. Không chữ, logo, watermark, vũ khí hoặc nền cảnh.
- Prompt dưới đây dùng được trong Tripo Text to 3D; có thể thay bằng Image to 3D khi có ảnh tham chiếu.

## 1. Nguyễn Thành Phúc — người chơi, 1998

**Canon GDD:** 27 tuổi, kỹ thuật viên liên lạc đường thủy, ít nói, thực tế, ký ức tuổi thơ không hoàn chỉnh. Người chơi điều khiển.

**Đề xuất mỹ thuật:** nam Việt dáng gọn, hơi thiếu ngủ, da nâu ấm; áo bà ba xanh rêu tối, quần sẫm, dép cao su, khăn đỏ gạch nhỏ làm điểm nhận diện; tóc đen cắt gọn. Trang phục lao động, không quá mới.

**Prompt Tripo:**

> Create a full-body realistic stylized Vietnamese male game character, age 27, a quiet practical river communications technician in Moc Hoa, southern Vietnam, 1998. Lean natural proportions, warm medium-brown skin, short neat black hair, tired but calm face. Weathered dark moss-green southern Vietnamese ba ba shirt, dark charcoal trousers, simple black rubber sandals, small muted brick-red cotton neck scarf. Period-appropriate late 1990s working clothes. Clear face, ears, hands with separated fingers and complete feet. Neutral A-pose, front view, game-ready humanoid biped rig, clean topology, PBR fabric. Plain neutral gray background, no text, watermark, scenery, props in hands, weapons, anime, chibi or fantasy armor.

**Chuyển động:** idle thở nhẹ, walk/run, crouch, reach/interact, cầm đèn. Góc nhìn thứ nhất dùng rig tay riêng trước camera; góc nhìn thứ ba dùng model toàn thân.

**File:** `Assets/Models/Characters/Phuc_Adult.fbx`

## 2. Phúc lúc 7 tuổi — ký ức 1988 / Hành khách số 9

**Canon GDD:** Phúc 7 tuổi năm 1988, có liên hệ chuyến đò số 17 và được kéo lên bờ. Đây là phiên bản hồi ức, không phải nhân vật chơi riêng.

**Đề xuất mỹ thuật:** trẻ Việt dáng nhỏ, gầy, tóc đen ngắn; áo cotton cũ sáng màu, quần lửng tối, dép nhựa. Không vết thương hay hình ảnh gây sốc; nét mắt liên hệ nhẹ với Phúc trưởng thành.

**Prompt Tripo:**

> Create a full-body realistic stylized Vietnamese boy, age 7, in rural southern Vietnam in 1988. Small child proportions, slim build, warm brown skin, short black hair, quiet uncertain expression. Faded light cotton shirt, dark knee-length shorts and plain late-1980s plastic sandals, modest worn everyday clothing. No injuries or blood. Clear face, complete hands and feet, neutral A-pose, humanoid biped rig, clean game-ready topology, PBR cloth. Plain neutral gray background, no adult proportions, text, watermark, scenery, props, anime, chibi or fantasy clothing.

**File:** `Assets/Models/Characters/Phuc_Child_1988.fbx`

## 3. Ông Tư Lẫm — người chèo đò

**Canon GDD:** người chèo đò, biết các nhánh kênh cũ, tránh một con rạch sau khi trời tối; có thể giúp hoặc che giấu thông tin. Trong gameplay ông cảnh báo về thực thể và giúp mở đường van nước.

**Đề xuất mỹ thuật:** đàn ông lớn tuổi, dáng gầy rắn chắc, da sạm nắng, nếp nhăn; áo bà ba chàm/đen phai, quần tối, nón lá cũ. Đèn bão là đạo cụ rời. Ánh mắt dè chừng, không biến thành phản diện rõ ràng.

**Prompt Tripo:**

> Create a full-body realistic stylized elderly Vietnamese river boatman from rural southern Vietnam, late 1990s. Wiry weathered man, sun-darkened skin, strong hands, age lines, guarded thoughtful expression. Faded indigo-black southern Vietnamese ba ba shirt, dark loose trousers, simple rubber sandals, worn conical palm-leaf hat. Humble rowing clothes. Neutral A-pose, clear face and hands, complete feet, humanoid biped rig, clean game-ready topology, PBR fabric, plain gray background. Hat separate/removable if possible. No weapons, modern clothing, text, watermark, scenery, villain caricature, anime or fantasy.

**File:** `Assets/Models/Characters/OngTuLam.fbx`

## 4. Bà Sáu — người bán hàng gần bến

**Canon GDD:** người bán hàng gần bến, từng chứng kiến hậu quả chuyến đò năm 1988; lời kể có điểm mâu thuẫn để người chơi kiểm chứng.

**Đề xuất mỹ thuật:** phụ nữ trung niên/lớn tuổi (GDD chưa định tuổi), vóc người chắc, gương mặt từng trải nhưng thân thiện. Áo bà ba nâu đất hoặc xanh than, quần tối, khăn vải nhỏ và tạp dề đơn giản. Dùng ánh đèn ấm để tách khỏi nền đêm.

**Prompt Tripo:**

> Create a full-body realistic stylized Vietnamese woman running a small riverside tea stall in rural southern Vietnam, late 1990s. Middle-aged to older adult, sturdy everyday build, warm brown skin, kind experienced face with a subtly guarded look. Modest weathered earth-brown southern Vietnamese ba ba blouse, dark loose trousers, simple sandals, small practical cotton scarf and optional plain cloth apron. Lived-in working clothes. Neutral A-pose, clear face, full hands and feet, humanoid biped rig, clean game-ready topology, PBR cotton. Plain neutral gray background, no modern logos, text, watermark, stall, scenery, weapons, anime or fantasy.

**File:** `Assets/Models/Characters/BaSau.fbx`

## 5. Người Đứng Mũi Ghe — thực thể

**Canon GDD:** dáng người mặc áo bà ba cũ đứng ở mũi ghe, mặt không lộ rõ. Chỉ xuất hiện hiếm ở mốc định trước hoặc khi có cảnh báo; không giải thích hết thực thể và cần báo trước nguy hiểm.

**Đề xuất mỹ thuật:** dáng cao/mảnh hơn nhẹ nhưng vẫn có tỷ lệ người; áo tối ướt ở gấu, đầu cúi, mặt chìm trong bóng, không nhận diện tuổi/giới. Tránh máu me, xương lộ, răng quái vật và jumpscare mặt. Rig cho bước chậm, quay người; chuyển động khựng nhẹ, tiết chế.

**Prompt Tripo:**

> Create a full-body unsettling but human-shaped supernatural figure for a grounded psychological horror game on a Vietnamese river in 1998. Tall very slender adult silhouette in an old soaked dark southern Vietnamese ba ba shirt and loose trousers, head lowered. Face completely obscured by deep shadow or wet cloth, no identifiable eyes. Realistic anatomy, restrained eerie presence, water-worn fabric. Neutral A-pose for humanoid biped rig, clean game-ready topology, dark PBR cloth, readable silhouette on plain neutral gray. No gore, blood, exposed bones, weapons, text, watermark, scenery, zombie, fantasy armor or anime.

**File:** `Assets/Models/Characters/Entity_BowOfBoat.fbx`

## Hành khách chuyến đò năm 1988

GDD xác nhận tám hành khách nhưng không đặt tên hoặc mô tả riêng. Không tạo hồ sơ canon cho từng người. Nếu cần cảnh hồi ức, dùng vài silhouette dân thường Nam Bộ không nhận diện, trang phục đời thường cuối thập niên 1980; không thêm tên/lời thoại mới.

## UI hồ sơ nhân vật trong game

Đề xuất thêm mục **Nhân vật** trong Sổ tay, không phải màn chọn nhân vật — người chơi luôn điều khiển Phúc.

- Thẻ màu xanh đen/than trong, viền giấy ngà sờn, điểm nhấn vàng mật ong theo ánh đèn dầu; cùng phong cách Sổ tay/HUD hiện tại.
- Bố cục: portrait 3:4 bên trái; tên, vai trò, trạng thái hồ sơ và 1–2 dòng đã mở khóa bên phải. Trạng thái: `Chưa gặp`, `Đã gặp`, `Có lời khai`, `Đã đối chiếu`.
- Người chưa gặp chỉ hiện silhouette và `Chưa có ghi chép`; không lộ tên/mặt trước thời điểm cốt truyện cho phép.
- Phúc: nghề nghiệp và ghi chú ký ức; bản 7 tuổi chỉ mở khi tìm/đối chiếu vật chứng. Bà Sáu/Ông Tư: lưu từng lời khai và đánh dấu điều chưa kiểm chứng. Thực thể: giữ portrait silhouette, chỉ mở sau lần chạm trán đầu.
- Render portrait riêng trên nền trơn bằng camera Unity/Blender; không dùng ảnh Tripo còn nền.

## Đưa model vào Unity

1. Đặt FBX và texture vào `WhisperingHollow/Assets/Models/Characters/` (thư mục đã tạo).
2. Chọn FBX → Inspector → **Rig → Animation Type: Humanoid → Create From This Model → Apply**. Nếu model không có rig, dùng **Generic** hoặc model tĩnh; mesh tĩnh không chạy animation xương.
3. Kiểm tra Materials/texture và Scale Factor; chiều cao Phúc mục tiêu khoảng 1,7 m. Kéo model vào scene để xem trước.
4. Khi đã ổn, tạo Prefab và Animator Controller cho idle/walk/run/crouch. Nón, đèn bão và các đạo cụ để riêng để có thể gắn/tháo bằng script.
5. Tạo portrait, gán vào thẻ Sổ tay. Mã UI hiện có ở `WhisperingHollow/Assets/Scripts/UI/`; tài liệu này mới định nghĩa thiết kế, chưa thêm mục Nhân vật vào giao diện runtime.

## Nguồn và giới hạn

- GDD: `Docs/Ben_Vang_GDD_Technical_Design_v0.1.docx`, mục 3.4–3.5 và bí mật Hành khách số 9.
- Thoại, nhân vật trong world và UI: `WhisperingHollow/Assets/Scripts/`.
- Phúc hiện có mẫu tạo hình khối tạm trong `WhisperingHollow/Assets/Scripts/Player/PhucCharacterVisual.cs`; model Tripo sẽ là asset thay thế/nâng cấp.
- GDD chưa quy định đầy đủ tuổi/chiều cao/đồ mặc NPC; các phần ngoại hình ở trên được đánh dấu đề xuất để thống nhất brief, không phải canon mới.
