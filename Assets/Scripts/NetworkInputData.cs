using Fusion;
using UnityEngine;

public struct NetworkInputData : INetworkInput
{
    public Vector2 direction; // สำหรับเดิน 8 ทิศทาง
    public NetworkButtons buttons; // สำหรับ Attack, Jump ฯลฯ

    // กำหนดค่าคงที่สำหรับปุ่ม
    public const int BUTTON_ATTACK = 0;
}