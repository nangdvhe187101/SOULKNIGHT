using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ProgressionStep
{
    [Tooltip("Kéo RoomSpawner của phòng này vào đây")]
    public RoomSpawner room;

    [Tooltip("Các cửa chặn lối vào phòng này. Để trống nếu là phòng đầu tiên, luôn mở sẵn.")]
    public List<Door> gateDoors;
}

public class LevelFlowManager : MonoBehaviour
{
    [Header("Thứ tự phòng từ DỄ -> KHÓ")]
    [Tooltip("Sắp xếp đúng thứ tự bạn muốn người chơi phải đi qua, từ trên xuống dưới")]
    public List<ProgressionStep> progression;

    [Header("Cổng thoát sang level tiếp theo")]
    [Tooltip("Kéo GameObject cổng dịch chuyển (có script LevelExit) vào đây. Nó sẽ tự mở khi dọn xong TẤT CẢ phòng trong Progression")]
    public LevelExit exitDoor;

    void Start()
    {
        foreach (var step in progression)
        {
            if (step.gateDoors == null) continue;
            foreach (var door in step.gateDoors)
            {
                if (door != null) door.LockDoor();
            }
        }

        if (exitDoor != null) exitDoor.Lock();

        for (int i = 0; i < progression.Count; i++)
        {
            int nextIndex = i + 1;
            var step = progression[i];

            if (step.room == null) continue;

            step.room.OnRoomClearedEvent += () =>
            {
                if (nextIndex < progression.Count)
                {
                    OpenGate(progression[nextIndex]);
                }
                else
                {
                    Debug.Log("Đã dọn xong TẤT CẢ phòng theo thứ tự! Mở cổng sang level tiếp theo.");
                    if (exitDoor != null) exitDoor.Unlock();
                }
            };
        }

        if (progression.Count > 0)
        {
            OpenGate(progression[0]);
        }
    }

    void OpenGate(ProgressionStep step)
    {
        if (step.gateDoors == null) return;
        foreach (var door in step.gateDoors)
        {
            if (door != null) door.UnlockDoor();
        }
    }
}