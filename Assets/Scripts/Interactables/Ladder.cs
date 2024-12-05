using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ladder : MonoBehaviour
{
    public Transform ladderTop;
    public Transform ladderBottom;

    [Header("Ladder Exits")]
    public Transform ladderExitTop;
    public Transform ladderExitBottom;

    [Header("Ladder Sensors")]
    public Collider ladderTopCollider;
    public Collider ladderBottomCollider;

    [HideInInspector] private float ladderHeight;

    public Vector3 GetLadderClimbPosition(float ladderClimbPercent)
    {
        Vector3 point = Vector3.Lerp(ladderBottom.position, ladderTop.position, ladderClimbPercent);
        return point;
    }
}
