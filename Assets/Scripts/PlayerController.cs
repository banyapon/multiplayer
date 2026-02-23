using UnityEngine;
using Fusion;

public class PlayerController : NetworkBehaviour
{
    [SerializeField] private NetworkCharacterController _ncc;
    [SerializeField] private Animator _animator;
    [SerializeField] private NetworkMecanimAnimator _networkAnimator; // ตัวช่วยซิงค์ Anim อัตโนมัติ

    [Networked] public int HP { get; set; } = 100;
    [Networked] public NetworkBool IsDead { get; set; }

    public override void FixedUpdateNetwork()
    {
        if (IsDead) return;

        if (GetInput(out NetworkInputData data))
        {
            // 1. การเคลื่อนที่ 3D บนพื้นผิว (X และ Z) normalized ทำให้เดินเฉียงไม่เร็วเกินไป
            Vector3 moveVector = new Vector3(data.direction.x, 0, data.direction.y).normalized;

            // 2. ใช้ NCC ในการเคลื่อนที่ (รองรับ Gravity 3D ในตัว)
            _ncc.Move(5 * moveVector * Runner.DeltaTime);

            // 3. การหมุนตัวละครใน 3D (Smooth Rotation)
            if (moveVector != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(moveVector);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Runner.DeltaTime * 10f);
            }

            // 4. ส่งค่าไป Animator
            _animator.SetFloat("Speed", moveVector.magnitude);

            // เช็คการโจมตี
            if (data.buttons.WasPressed(data.buttons, NetworkInputData.BUTTON_ATTACK))
            {
                Attack();
            }
        }
    }

    void Attack()
    {
        // สั่งให้ทุกเครื่องเห็นท่าโจมตีพร้อมกัน
        _networkAnimator.SetTrigger("Attack", true);
        Debug.Log("Player Attacked!");
    }
}