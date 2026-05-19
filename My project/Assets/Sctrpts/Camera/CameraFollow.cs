using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("跟随目标")]
    public Transform target;
    [Header("边界管理器")]
    public GroundManger areaBounds;
    [Header("垂直相机偏移（Y轴高度）")]
    public float heightAboveGround = 15f;

    private Camera cam;
    private float halfWidth;
    private float halfHeight;

    void Start()
    {
        cam = GetComponent<Camera>();
        if (areaBounds == null)
            areaBounds = FindObjectOfType<GroundManger>();

        transform.rotation = Quaternion.Euler(90f, 0f, 0f);

        // 计算相机视野范围
        if (cam.orthographic)
        {
            halfHeight = cam.orthographicSize;
            halfWidth = halfHeight * cam.aspect;
        }
        else
        {
            float halfFovRad = cam.fieldOfView * 0.5f * Mathf.Deg2Rad;
            halfHeight = heightAboveGround * Mathf.Tan(halfFovRad);
            halfWidth = halfHeight * cam.aspect;
        }
    }

    void LateUpdate()
    {
        if (target == null || areaBounds == null)
            return;

        // 目标期望位置，加上相机高度
        Vector3 desiredPos = target.position;
        desiredPos.y = heightAboveGround;

        // 根据相机视野计算 X 和 Z 的合法范围
        float minX = areaBounds.MinX + halfWidth;
        float maxX = areaBounds.MaxX - halfWidth;
        float minZ = areaBounds.MinZ + halfHeight;
        float maxZ = areaBounds.MaxZ - halfHeight;

        // 边界范围有效，如果相机比边界还大，就取中间值
        if (minX > maxX)
            desiredPos.x = (areaBounds.MinX + areaBounds.MaxX) * 0.5f;
        else
            desiredPos.x = Mathf.Clamp(desiredPos.x, minX, maxX);

        if (minZ > maxZ)
            desiredPos.z = (areaBounds.MinZ + areaBounds.MaxZ) * 0.5f;
        else
            desiredPos.z = Mathf.Clamp(desiredPos.z, minZ, maxZ);

        transform.position = desiredPos;
    }
}