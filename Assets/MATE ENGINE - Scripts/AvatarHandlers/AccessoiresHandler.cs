using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AccessoiresHandler : MonoBehaviour
{
    [System.Serializable]
    public class AccessoryRule
    {
        public string ruleName;
        public bool isEnabled = false;
        public HumanBodyBones targetBone;
        public GameObject linkedObject;
        [Range(0f, 1f)] public float smoothness = 0f;
        public bool steamExclusive = false;
        public Vector3 positionOffset = Vector3.zero;
    }

    public int steamAppId = 0;
    public int ttlDays = 14;
    public float retrySeconds = 5f;
    public float maxWaitSeconds = 180f;

    public Animator animator;
    public List<AccessoryRule> rules = new List<AccessoryRule>();
    public bool featureEnabled = true;

    class BoneTracking
    {
        public Transform bone;
        public GameObject obj;
        public Vector3 currentPosition;
        public Quaternion currentRotation;
    }

    Dictionary<AccessoryRule, BoneTracking> trackingMap = new Dictionary<AccessoryRule, BoneTracking>();

    void Start()
    {
        if (animator == null) animator = GetComponent<Animator>();
        if (!SteamDRM.Initialized) SteamDRM.Initialize(steamAppId, ttlDays);

        if (!animator) animator = GetComponentInChildren<Animator>();
        if (!animator) animator = GetComponentInParent<Animator>();
        SetAnimator(animator);
        StartCoroutine(ReinitLoop());
    }

    internal static void SetModelLayer(GameObject model)
    {
        // 仅调整模型网格，避免改变交互碰撞体和阴影平面的图层。
        int layer = LayerMask.NameToLayer("Model");
        if (layer < 0) return;
        foreach (var renderer in model.GetComponentsInChildren<Renderer>(true))
            if (renderer is SkinnedMeshRenderer || renderer is MeshRenderer)
                renderer.gameObject.layer = layer;
    }

    public void SetAnimator(Animator newAnimator)
    {
        animator = newAnimator;
        trackingMap.Clear();
        if (animator) SetModelLayer(animator.gameObject);
        foreach (var rule in rules)
        {
            if (rule == null || !rule.linkedObject) continue;
            var bone = animator && animator.avatar && animator.isHuman
                ? animator.GetBoneTransform(rule.targetBone) : null;
            if (!bone)
            {
                rule.linkedObject.SetActive(false);
                continue;
            }
            foreach (var light in rule.linkedObject.GetComponentsInChildren<Light>(true))
            {
                if (light.type != LightType.Point) continue;
                light.renderMode = LightRenderMode.ForcePixel;
                light.range = 1.25f;
                light.cullingMask = LayerMask.GetMask("Model");
            }
            trackingMap[rule] = new BoneTracking
            {
                bone = bone,
                obj = rule.linkedObject,
                currentPosition = bone.position,
                currentRotation = bone.rotation
            };
        }
    }

    void Update()
    {
        foreach (var kvp in trackingMap)
        {
            var rule = kvp.Key;
            var tracking = kvp.Value;

            bool shouldBeActive =
                tracking.bone != null && featureEnabled &&
                rule.isEnabled &&
                (!rule.steamExclusive || SteamDRM.IsEntitled);

            if (tracking.obj != null && tracking.obj.activeSelf != shouldBeActive)
            {
                tracking.obj.SetActive(shouldBeActive);
            }

            if (shouldBeActive && tracking.obj != null)
            {
                Vector3 targetPos = tracking.bone.TransformPoint(rule.positionOffset);
                Quaternion targetRot = tracking.bone.rotation;

                tracking.currentPosition = Vector3.Lerp(tracking.currentPosition, targetPos, 1f - rule.smoothness);
                tracking.currentRotation = Quaternion.Slerp(tracking.currentRotation, targetRot, 1f - rule.smoothness);

                tracking.obj.transform.position = tracking.currentPosition;
                tracking.obj.transform.rotation = tracking.currentRotation;
            }
        }
    }

    public static readonly List<AccessoiresHandler> ActiveHandlers = new List<AccessoiresHandler>();

    void OnEnable()
    {
        if (!ActiveHandlers.Contains(this)) ActiveHandlers.Add(this);
    }

    void OnDisable()
    {
        ActiveHandlers.Remove(this);
    }

    IEnumerator ReinitLoop()
    {
        float t = 0f;
        while (!SteamDRM.IsEntitled && t < maxWaitSeconds)
        {
            SteamDRM.TryInitLive(steamAppId, ttlDays);
            yield return new WaitForSeconds(retrySeconds);
            t += retrySeconds;
        }
    }
}
