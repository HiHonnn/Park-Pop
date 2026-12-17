using UnityEngine;
using UnityEngine.UI;

namespace CarMatch.UI
{
    // Một bảng màu trên GameplayCanvas. Các thành phần có sẵn vẫn lấy kiểu từ scene.
    [System.Serializable]
    internal sealed class HudTheme
    {
        [Header("Màu chung của giao diện tạo khi chơi")]
        [Tooltip("Màu chữ, biểu tượng và nền tổng sao. Chọn màu tối để dễ đọc trên nền sáng.")]
        [ColorUsage(false)] public Color ink = new Color32(43, 51, 78, 255);
        [Tooltip("Màu nút chính và sao đã đạt. Giữ đủ sáng để phân biệt với chữ.")]
        [ColorUsage(false)] public Color gold = new Color32(255, 211, 78, 255);
        [Tooltip("Màu nút phụ và nhãn màn trong trình diễn. Giữ tương phản với chữ.")]
        [ColorUsage(false)] public Color mint = new Color32(201, 239, 221, 255);
        [Tooltip("Viền sao đã đạt. Chọn đậm hơn màu vàng của sao.")]
        [ColorUsage(false)] public Color earnedOutline = new Color32(146, 86, 12, 255);
        [Tooltip("Lòng sao chưa đạt. Chọn màu sáng khác màu sao đã đạt.")]
        [ColorUsage(false)] public Color emptyStar = new Color32(255, 252, 240, 255);
        [Tooltip("Viền sao chưa đạt. Giữ tối hơn lòng sao để không chìm vào thẻ.")]
        [ColorUsage(false)] public Color emptyOutline = new Color32(70, 88, 108, 255);

        [Header("Sảnh và nút loa")]
        [Tooltip("Nền toàn sảnh. Chọn màu sáng để đọc rõ tiêu đề.")]
        [ColorUsage(false)] public Color lobbyBackground = new Color32(201, 239, 221, 255);
        [Tooltip("Một màu nền chung cho mọi màn có thể chơi, kể cả màn vừa chọn.")]
        [ColorUsage(false)] public Color openCard = new Color32(255, 252, 240, 255);
        [Tooltip("Nền thẻ màn chưa mở. Giữ khác thẻ chơi được.")]
        [ColorUsage(false)] public Color lockedCard = new Color32(232, 241, 234, 255);
        [Tooltip("Nền thẻ sắp ra mắt. Chọn màu dịu hơn thẻ chơi được.")]
        [ColorUsage(false)] public Color futureCard = new Color32(208, 229, 220, 255);
        [Tooltip("Màu chữ và ổ khóa trên hai loại thẻ bị khóa. Giữ tương phản với nền.")]
        [ColorUsage(false)] public Color lockedInk = new Color32(72, 99, 103, 255);
        [Tooltip("Nền nút loa và viền gạch chéo. Chọn sáng hơn biểu tượng.")]
        [ColorUsage(false)] public Color soundFace = new Color32(255, 252, 240, 255);
        [Tooltip("Màu đường gạch chéo khi tắt âm. Chọn khác màu biểu tượng loa.")]
        [ColorUsage(false)] public Color muteSlash = new Color32(194, 43, 53, 255);
        [Tooltip("Cỡ chữ Chọn màn theo đơn vị Canvas. Tăng làm chữ lớn hơn, kiểm tra chiều ngang.")]
        [Range(40, 48)] public int headingSize = 48;
        [Tooltip("Cỡ chữ số màn theo đơn vị Canvas. Tăng làm chữ sát ổ khóa hơn.")]
        [Range(28, 34)] public int numberSize = 32;
        [Tooltip("Cỡ chữ gợi ý trên thẻ khóa theo đơn vị Canvas. Tăng làm chữ dài hơn.")]
        [Range(24, 28)] public int hintSize = 26;
        [Tooltip("Cạnh sao trên thẻ theo đơn vị Canvas. Tăng làm sao lớn và gần nhau hơn.")]
        [Range(32, 42)] public int cardStarSize = 40;
        [Tooltip("Khoảng cách giữa hai thẻ theo đơn vị Canvas. Tăng có thể giảm số thẻ nhìn thấy.")]
        [Range(12, 22)] public int cardGap = 18;
        [Tooltip("Chiều rộng nút Tiếp tục theo đơn vị Canvas. Tăng làm nút rộng hơn.")]
        [Range(288, 436)] public int continueWidth = 356;
        [Tooltip("Chiều cao nút Tiếp tục theo đơn vị Canvas. Tăng làm nút gần cảnh báo lưu hơn.")]
        [Range(68, 80)] public int continueHeight = 76;

        [Header("Các nút tạo khi chơi")]
        [Tooltip("Màu nhân lên mặt nút khi trỏ chuột. Gần trắng thì ít đổi màu hơn.")]
        [ColorUsage(false)] public Color hoverTint = ColorBlock.defaultColorBlock.highlightedColor;
        [Tooltip("Màu nhân lên mặt nút khi nhấn. Càng tối thì phản hồi nhấn càng mạnh.")]
        [ColorUsage(false)] public Color pressedTint = ColorBlock.defaultColorBlock.pressedColor;
        [Tooltip("Thời gian chuyển màu tính bằng giây. Tăng để chuyển chậm hơn, 0 để đổi ngay.")]
        [Range(0f, .25f)] public float tintSeconds = ColorBlock.defaultColorBlock.fadeDuration;
        [Tooltip("Cỡ chữ nút chính và phụ theo đơn vị Canvas. Tăng làm chữ lớn hơn, kiểm tra nút ngắn.")]
        [Range(24, 29)] public int actionSize = 28;

        [Header("HUD và hộp thoại")]
        [Tooltip("Thời gian hiện dòng đợi xe theo giây. Tăng có thể che lời nhắc giao thông lâu hơn.")]
        [Range(.5f, 1.5f)] public float busySeconds = .9f;
        [Tooltip("Nền phía sau xác nhận rời màn. Alpha càng lớn thì càng che rõ sân.")]
        public Color exitOverlay = new Color(.1f, .14f, .24f, .96f);
        [Tooltip("Cạnh sao kết quả theo đơn vị Canvas. Tăng làm sao sát nhau hơn.")]
        [Range(44, 56)] public int resultStarSize = 53;
        [Tooltip("Cỡ thời gian thắng theo đơn vị Canvas. Chữ lớn hơn khi tăng, tự co nếu chật.")]
        [Range(28, 34)] public int timeSize = 32;
        [Tooltip("Cỡ thông báo thua hoặc lỗi theo đơn vị Canvas. Tăng làm dòng chữ dài hơn.")]
        [Range(22, 26)] public int detailSize = 24;
        [Tooltip("Lề mỗi bên cặp nút xác nhận và thua theo đơn vị Canvas. Tăng làm nút hẹp hơn.")]
        [Range(32, 46)] public int pairPadding = 42;
        [Tooltip("Khe giữa hai nút xác nhận và thua theo đơn vị Canvas. Tăng làm nút hẹp hơn.")]
        [Range(18, 30)] public int pairGap = 26;
    }

    [System.Serializable]
    internal sealed class TrafficSignStyle
    {
        [Tooltip("Đường kính biển theo chiều rộng một ô. Tăng làm biển lớn hơn, cần giữ biển ngoài sân.")]
        [Range(.60f, .85f)] public float diameter = .82f;
        [Tooltip("Số nhịp trong một đợt cảnh báo. Tăng để nhấp nhanh hơn khi biên độ lớn hơn 0.")]
        [Range(1, 3)] public int pulses = 2;
        [Tooltip("Tỉ lệ giảm sáng tối đa mỗi nhịp. 0 giữ biển ổn định, 0,2 giảm 20% độ đục và 10% kích thước. Vòng đếm vẫn rõ.")]
        [Range(0f, .3f)] public float amplitude;
    }
}
