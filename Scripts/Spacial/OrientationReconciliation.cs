// Created By   :   Isaac Bustad
// Created      :   11/30/2026

using UnityEngine;

namespace BugFreeProductions.Spatial
{
    public class OrientationReconciliation
    {
        private readonly Transform visualTf;
        private readonly Transform targetTF;

        private float remainingTime = 0f;

        public OrientationReconciliation(Transform aVisualTf, Transform aTargetTf)
        {
            visualTf = aVisualTf;
            targetTF = aTargetTf;
        }

        public void PushCorrection(float duration = 0.033f)
        {
            // Keep a small floor so remainingTime stays positive and never divides by zero.
            remainingTime = Mathf.Max(duration, 0.0001f);
        }

        public void LateUpdate()
        {
            if (remainingTime <= 0f || visualTf == null || targetTF == null)
            {
                return;
            }

            float dt = Mathf.Max(Time.deltaTime, 0f);

            // Blend a fraction of the remaining window based on how much time just elapsed.
            float t = Mathf.Clamp01(dt / Mathf.Max(remainingTime, 0.0001f));

            remainingTime = Mathf.Max(remainingTime - dt, 0f);

            OrientationData targetData = targetTF.OrientationData();

            visualTf.position = Vector3.Lerp(visualTf.position, targetData.positionData, t);
            visualTf.rotation = Quaternion.Slerp(visualTf.rotation, targetData.rotationData, t);
        }
    }
}