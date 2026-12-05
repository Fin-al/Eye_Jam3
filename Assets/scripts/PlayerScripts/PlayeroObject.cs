using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "Player Data")]
public class PlayerObject : ScriptableObject
{

    public float walkSpeed = 3f;
    public float runSpeed = 6f;
    public float jumpPower = 5f;
    public float gravity = 10f;

    public double TimeSinceStep = 1d;
    public double StepCoolDowntime = 1d;


    public float lookSpeed = 2f;
    public float lookXLimit = 90f;

    public float maxStamina = 100f;
    public float staminaDep = 15f;
    public float staminaRegen = 10f;


}
