using UnityEngine;

public static class EnemySeen
{
    static string Key(string id) => "seenEnemy_" + id;

    public static bool HasSeen(string id) => PlayerPrefs.GetInt(Key(id), 0) == 1;

    public static void MarkSeen(string id)
    {
        PlayerPrefs.SetInt(Key(id), 1);
        PlayerPrefs.Save();
    }

    // dùng cho nút "Xóa tiến độ" ở màn chọn level (cần danh sách id, hoặc Edit > Clear All PlayerPrefs khi test)
}