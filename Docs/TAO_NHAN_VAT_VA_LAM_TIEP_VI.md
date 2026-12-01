# Nhân vật Phúc và cách tự tạo nhân vật khác trong Unity

## Nhân vật đã có trong game

Mô hình Phúc được dựng bằng các khối 3D của Unity để dễ chạy thử mà không cần tải model ngoài. Nhân vật mặc áo bà ba xanh rêu, khăn đỏ gạch, quần tối màu và dép cao su; phần đầu có tóc, mắt, chân mày, mũi, miệng và tai. Ở góc nhìn thứ nhất, game hiện hai tay, cử động khi đi/chạy và đưa tay khi tương tác; đèn dầu cũng hiện ở tay phải. Màn hình Menu chính dùng góc máy xoay để xem toàn thân Phúc.

Mã tạo hình và cử động nằm trong `WhisperingHollow/Assets/Scripts/Player/PhucCharacterVisual.cs`. Điểm gắn nhân vật vào người chơi là `WhisperingHollow/Assets/Scripts/BenVangPlaytest.cs`.

## Xem nhân vật trong Unity

1. Mở `Assets/Scenes/BenVang_Playtest` trong cửa sổ **Project** rồi nhấn **Play**.
2. Ở **Menu chính**, nhìn nhân vật toàn thân đang đứng trong khung cảnh.
3. Chọn **Bắt đầu**. Vì đây là game góc nhìn thứ nhất, bạn sẽ thấy tay và đèn dầu của Phúc trong cửa sổ **Game**. Đi/chạy để xem tay chuyển động; nhấn `E` khi có vật tương tác để xem cử chỉ.
4. Trong lúc chơi, nhấn `V` để bật/tắt góc nhìn thứ ba và xem toàn thân Phúc đang đi/chạy. Nhấn `V` lần nữa để trở lại góc nhìn thứ nhất.
5. Muốn xem từng bộ phận trong khi Play, mở **Hierarchy** và tìm `Nguyễn Thành Phúc · Người chơi`. Dừng Play trước khi chỉnh sửa lâu dài; thay đổi trên Hierarchy trong lúc Play sẽ bị Unity hoàn tác khi dừng.

## Tự làm người khác bằng khối 3D

1. Dừng **Play**. Trong **Hierarchy**, nhấp phải → **Create Empty**. Đặt tên, ví dụ `Người chèo đò`; đặt Position ở nơi muốn xuất hiện.
2. Chọn đối tượng đó, nhấp phải → **3D Object → Capsule** để tạo thân. Đổi tên `Thân`, chỉnh Position tương đối (Local Position) thành `(0, 1, 0)` và Scale khoảng `(0.55, 0.5, 0.35)`.
3. Tạo các khối tương tự làm đầu `(0, 1.7, 0)`, tay ở `(-0.4, 1.25, 0)` và `(0.4, 1.25, 0)`, chân ở `(-0.16, 0.55, 0)` và `(0.16, 0.55, 0)`. Dùng **Sphere** cho đầu/bàn tay và **Capsule** cho tay/chân. Kéo từng khối lên đối tượng gốc trong Hierarchy để chúng di chuyển cùng nhau.
4. Mặt nhân vật mẫu quay về trục **Z âm**. Đặt mắt và mũi hơi về phía Z âm của đầu; đổi màu mắt, tóc, da và quần áo bằng **Material** trong cửa sổ Inspector. Dùng các khối nhỏ cho mắt, mũi, miệng, tóc và phụ kiện.
5. Chỉ để collider trên đối tượng gốc nếu nhân vật cần va chạm. Xóa collider của từng khối trang trí để không làm nhân vật bị vướng.
6. Kéo đối tượng gốc từ Hierarchy vào `Assets/Prefabs/Characters` trong cửa sổ Project để lưu thành **Prefab**. Nếu chưa có thư mục, tạo `Prefabs`, rồi `Characters` bên trong `Assets`.
7. Muốn cử động, tạo các khớp thành đối tượng cha-con và xoay khớp tay/chân. Với model người tải từ ngoài, chọn model trong **Project → Inspector → Rig → Animation Type: Humanoid**, nhấn **Apply**, rồi gắn **Animator** và một Animator Controller có clip đứng/đi/chạy.

### Cách sửa Phúc

Các bộ phận của Phúc được tạo lúc chạy game từ `PhucCharacterVisual.cs`, không phải prefab sẵn trong Project. Có thể đổi tên/màu/kích cỡ/vị trí trong các lời gọi `Part(...)` của `BuildFullBody()` và `BuildFirstPersonArms()`. Sau khi Unity biên dịch lại, mở scene chơi thử và nhấn Play để xem.
