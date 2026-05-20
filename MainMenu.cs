using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    /// <summary>
    /// Hàm này được gọi khi người dùng nhấn nút Start.
    /// Nó sẽ tải Scene tiếp theo dựa trên thứ tự được sắp xếp trong Build Settings.
    /// </summary>
    public void PlayGame()
    {
        // SceneManager.GetActiveScene().buildIndex lấy chỉ số của Scene hiện tại (thường Menu là 0)
        // + 1 để tải Scene màn chơi thực tế (thường là 1)
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        
        // Đảm bảo Time.timeScale được reset về 1 khi bắt đầu game mới,
        // phòng trường hợp bạn vừa thoát ra từ màn hình Pause/Game Over trước đó.
        Time.timeScale = 1f; 
    }

    /// <summary>
    /// Hàm này được gọi khi người dùng nhấn nút Quit.
    /// Xử lý logic thoát ứng dụng an toàn.
    /// </summary>
    public void QuitGame()
    {
        Debug.Log("Đang thoát Game..."); // In log để dễ debug trong Editor

        // Logic thoát ứng dụng khi đã Build (PC, Mobile, Web...)
        Application.Quit();

        // Chỉ thị tiền biên dịch: Cưỡng chế dừng Play mode nếu đang chạy trong Unity Editor
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}