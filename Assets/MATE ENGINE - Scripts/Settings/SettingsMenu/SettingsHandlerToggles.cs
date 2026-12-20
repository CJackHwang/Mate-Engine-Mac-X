using Kirurobo;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization.Components;

public class SettingsHandlerToggles : MonoBehaviour
{
    [Header("Toggles")]
    public Toggle enableDancingToggle;
    public Toggle enableMouseTrackingToggle;
    public Toggle isTopmostToggle;
    public Toggle enableParticlesToggle;
    public Toggle bloomToggle;
    public Toggle dayNightToggle;
    public Toggle enableWindowSittingToggle;
    public Toggle enableDiscordRPCToggle;
    public Toggle enableHandHoldingToggle;
    public Toggle ambientOcclusionToggle;
    public Toggle enableIKToggle;
    public Toggle enableDanceSwitchToggle;
    public Toggle followMusicToggle;
    public Toggle enableRandomMessagesToggle;
    public Toggle enableHusbandoModeToggle;
    public Toggle enableAutoMemoryTrimToggle;
    public Toggle enableMinecraftMessagesToggle;
    public Toggle enableFeedSystemToggle;
    public Toggle enableRandomAvatarToggle;
    public Toggle enableLocomotionToggle;
    private Toggle happiWalkToggle;

    [Header("External Objects")]
    public GameObject bloomObject;
    public GameObject dayNightObject;
    public GameObject ambientOcclusionObject;
    public GameObject uniWindowControllerObject;

    private UniWindowController uniWindowController;
    private AvatarParticleHandler currentParticleHandler;

    void Start()
    {
        if (uniWindowControllerObject != null)
            uniWindowController = uniWindowControllerObject.GetComponent<UniWindowController>();
        else
            uniWindowController = FindAnyObjectByType<UniWindowController>();
        enableDancingToggle?.onValueChanged.AddListener(OnEnableDancingChanged);
        enableMouseTrackingToggle?.onValueChanged.AddListener(OnEnableMouseTrackingChanged);
        isTopmostToggle?.onValueChanged.AddListener(OnIsTopmostChanged);
        enableParticlesToggle?.onValueChanged.AddListener(OnEnableParticlesChanged);
        bloomToggle?.onValueChanged.AddListener(OnBloomChanged);
        dayNightToggle?.onValueChanged.AddListener(OnDayNightChanged);
        enableWindowSittingToggle?.onValueChanged.AddListener(OnEnableWindowSittingChanged);
        enableDiscordRPCToggle?.onValueChanged.AddListener(OnEnableDiscordRPCChanged);
        enableHandHoldingToggle?.onValueChanged.AddListener(OnEnableHandHoldingChanged);
        ambientOcclusionToggle?.onValueChanged.AddListener(OnAmbientOcclusionChanged);
        enableIKToggle?.onValueChanged.AddListener(OnEnableIKChanged);
        enableDanceSwitchToggle?.onValueChanged.AddListener(OnEnableDanceSwitchChanged);
        EnsureFollowMusicToggle();
        followMusicToggle?.onValueChanged.AddListener(OnFollowMusicChanged);
        enableRandomMessagesToggle?.onValueChanged.AddListener(OnEnableRandomMessagesChanged);
        enableHusbandoModeToggle?.onValueChanged.AddListener(OnEnableHusbandoModeChanged);
        enableAutoMemoryTrimToggle?.onValueChanged.AddListener(OnEnableAutoMemoryTrimChanged);
        enableMinecraftMessagesToggle?.onValueChanged.AddListener(OnEnableMinecraftMessagesChanged);
        enableFeedSystemToggle?.onValueChanged.AddListener(OnEnableFeedSystemChanged);
        enableRandomAvatarToggle?.onValueChanged.AddListener(OnEnableRandomAvatarChanged);
#if UNITY_STANDALONE_OSX || UNITY_EDITOR_OSX
        if (enableWindowSittingToggle)
        {
            if (!enableLocomotionToggle)
                enableLocomotionToggle = CloneRow(enableWindowSittingToggle, "DESKTOP_WALK", "桌面行走");
            happiWalkToggle = CloneRow(enableLocomotionToggle, "HAPPI_WALK", "轻快行走与转身");
            happiWalkToggle.onValueChanged.AddListener(value =>
            {
                SaveLoadHandler.Instance.data.happiWalk = value;
                SaveLoadHandler.Instance.ApplyWalking();
                Save();
            });
        }
#endif
        enableLocomotionToggle?.onValueChanged.AddListener(OnEnableLocomotionChanged);
        LoadSettings();
        ApplySettings();
    }

    #region Toggle Callbacks

    private void OnEnableDancingChanged(bool v) { SaveLoadHandler.Instance.data.enableDancing = v; ApplySettings(); Save(); }
    private void OnEnableMouseTrackingChanged(bool v) { SaveLoadHandler.Instance.data.enableMouseTracking = v; ApplySettings(); Save(); }
    private void OnIsTopmostChanged(bool v) { SaveLoadHandler.Instance.data.isTopmost = v; ApplySettings(); Save(); }
    private void OnEnableParticlesChanged(bool v) { SaveLoadHandler.Instance.data.enableParticles = v; ApplySettings(); Save(); }
    private void OnBloomChanged(bool v) { SaveLoadHandler.Instance.data.bloom = v; ApplySettings(); Save(); }
    private void OnDayNightChanged(bool v) { SaveLoadHandler.Instance.data.dayNight = v; ApplySettings(); Save(); }
    private void OnEnableWindowSittingChanged(bool v) { SaveLoadHandler.Instance.data.enableWindowSitting = v; ApplySettings(); if (!v) { var handlers = FindObjectsByType<AvatarWindowHandler>(FindObjectsInactive.Include); foreach (var handler in handlers) handler.ForceExitWindowSitting(); } Save(); }
    private void OnEnableDiscordRPCChanged(bool v) { SaveLoadHandler.Instance.data.enableDiscordRPC = v; ApplySettings(); Save(); }
    private void OnEnableHandHoldingChanged(bool v) { SaveLoadHandler.Instance.data.enableHandHolding = v; ApplySettings(); Save(); }
    private void OnAmbientOcclusionChanged(bool v) { SaveLoadHandler.Instance.data.ambientOcclusion = v; ApplySettings(); Save(); }
    private void OnEnableIKChanged(bool v) { SaveLoadHandler.Instance.data.enableIK = v; ApplySettings(); Save(); }
    private void OnEnableDanceSwitchChanged(bool v) { SaveLoadHandler.Instance.data.enableDanceSwitch = v; Save(); }
    private void OnFollowMusicChanged(bool v)
    {
        SaveLoadHandler.Instance.data.followMusic = v;
        Save(); // pushes avatar.followMusic via ApplyAllSettingsToAllAvatars
    }
    private void OnEnableAutoMemoryTrimChanged(bool v) { SaveLoadHandler.Instance.data.enableAutoMemoryTrim = v; ApplySettings(); Save(); }
    private void OnEnableRandomMessagesChanged(bool v)
    {
        SaveLoadHandler.Instance.data.enableRandomMessages = v;
        ApplySettings();
        Save();
    }
    private void OnEnableHusbandoModeChanged(bool v)
    {
        SaveLoadHandler.Instance.data.enableHusbandoMode = v;
        ApplySettings();
        Save();
    }
    private void OnEnableMinecraftMessagesChanged(bool v)
    {
        SaveLoadHandler.Instance.data.enableMinecraftMessages = v;
        ApplySettings();
        Save();
    }
    private void OnEnableFeedSystemChanged(bool v)
    {
        SaveLoadHandler.Instance.data.enableFeedSystem = v;
        ApplySettings();
        Save();
    }
    private void OnEnableRandomAvatarChanged(bool v) { SaveLoadHandler.Instance.data.enableRandomAvatar = v; Save(); }
    private void OnEnableLocomotionChanged(bool v) { SaveLoadHandler.Instance.data.enableLocomotion = v; ApplySettings(); Save(); }

    #endregion

    private void EnsureFollowMusicToggle()
    {
        if (followMusicToggle || !enableDanceSwitchToggle) return;
        followMusicToggle = CloneRow(enableDanceSwitchToggle, "FOLLOW_MUSIC", "跟随音乐自动跳舞");
        followMusicToggle.name = "FollowMusic";
        var tip = followMusicToggle.GetComponent<UiTooltip>();
        if (!tip) return;
        tip.locKey = "TIP_FOLLOW_MUSIC";
        tip.tooltipText = "开启时跟随系统音乐跳舞，关闭时直接跳舞。";
    }

    private static Toggle CloneRow(Toggle source, string key, string fallback)
    {
        var row = Instantiate(source, source.transform.parent);
        row.name = key;
        row.transform.SetSiblingIndex(source.transform.GetSiblingIndex() + 1);
        row.onValueChanged = new Toggle.ToggleEvent();
        // “窗口坐下”的说明仅适用于原行，克隆时同步收回其布局高度。
        var warning = row.transform.Find("Warn");
        if (warning)
        {
            warning.gameObject.SetActive(false);
            if (row.TryGetComponent<LayoutElement>(out var layout)) layout.preferredHeight = 32;
        }
        var tip = row.GetComponent<UiTooltip>();
        if (tip && key != "FOLLOW_MUSIC") tip.enabled = false;
        var label = row.GetComponentInChildren<TMPro.TextMeshProUGUI>(true) as Component
            ?? row.GetComponentInChildren<Text>(true);
        if (!label) return row;
        if (label.TryGetComponent<LocalizeStringEvent>(out var localization)) localization.enabled = false;
        var binder = label.GetComponent<LocTextBinder>() ?? label.gameObject.AddComponent<LocTextBinder>();
        binder.key = key;
        binder.fallback = fallback;
        binder.Apply();
        return row;
    }

    public void LoadSettings()
    {
        var data = SaveLoadHandler.Instance.data;
        enableDancingToggle?.SetIsOnWithoutNotify(data.enableDancing);
        enableMouseTrackingToggle?.SetIsOnWithoutNotify(data.enableMouseTracking);
        isTopmostToggle?.SetIsOnWithoutNotify(data.isTopmost);
        enableParticlesToggle?.SetIsOnWithoutNotify(data.enableParticles);
        bloomToggle?.SetIsOnWithoutNotify(data.bloom);
        dayNightToggle?.SetIsOnWithoutNotify(data.dayNight);
        enableWindowSittingToggle?.SetIsOnWithoutNotify(data.enableWindowSitting);
        enableDiscordRPCToggle?.SetIsOnWithoutNotify(data.enableDiscordRPC);
        enableHandHoldingToggle?.SetIsOnWithoutNotify(data.enableHandHolding);
        ambientOcclusionToggle?.SetIsOnWithoutNotify(data.ambientOcclusion);
        enableIKToggle?.SetIsOnWithoutNotify(data.enableIK);
        enableDanceSwitchToggle?.SetIsOnWithoutNotify(data.enableDanceSwitch);
        followMusicToggle?.SetIsOnWithoutNotify(data.followMusic);
        enableRandomMessagesToggle?.SetIsOnWithoutNotify(data.enableRandomMessages);
        enableHusbandoModeToggle?.SetIsOnWithoutNotify(data.enableHusbandoMode);
        enableAutoMemoryTrimToggle?.SetIsOnWithoutNotify(data.enableAutoMemoryTrim);
        enableMinecraftMessagesToggle?.SetIsOnWithoutNotify(data.enableMinecraftMessages);
        enableFeedSystemToggle?.SetIsOnWithoutNotify(SaveLoadHandler.Instance.data.enableFeedSystem);
        enableRandomAvatarToggle?.SetIsOnWithoutNotify(SaveLoadHandler.Instance.data.enableRandomAvatar);
        enableLocomotionToggle?.SetIsOnWithoutNotify(data.enableLocomotion);
        happiWalkToggle?.SetIsOnWithoutNotify(data.happiWalk);
        ApplySettings();
    }

    public void ApplySettings()
    {
        var data = SaveLoadHandler.Instance.data;

        // Random Messages
        foreach (var arm in Resources.FindObjectsOfTypeAll<AvatarRandomMessages>())
        {
            arm.enableRandomMessages = data.enableRandomMessages;
            if (data.enableRandomMessages && arm.isActiveAndEnabled)
            {
                arm.StopAllCoroutines();
                arm.StartCoroutine("RandomMessageLoop");
            }
            else
            {
                arm.StopAllCoroutines();
            }
        }

        foreach (var mt in Resources.FindObjectsOfTypeAll<MemoryTrim>())
            mt.SetAutoTrimEnabled(data.enableAutoMemoryTrim);


        // Visuals
        if (bloomObject != null) bloomObject.SetActive(data.bloom);
        if (dayNightObject != null) dayNightObject.SetActive(data.dayNight);
        if (ambientOcclusionObject != null) ambientOcclusionObject.SetActive(data.ambientOcclusion);

        // Window
        if (uniWindowController == null)
            uniWindowController = FindAnyObjectByType<UniWindowController>();
        if (uniWindowController != null)
            uniWindowController.isTopmost = data.isTopmost;

        // Food
        foreach (var c in Resources.FindObjectsOfTypeAll<AvatarFoodController>())
            c.SetFeatureEnabled(SaveLoadHandler.Instance.data.enableFeedSystem);


        // Particles
        if (currentParticleHandler == null)
        {
            var handlers = FindObjectsByType<AvatarParticleHandler>(FindObjectsInactive.Include);
            currentParticleHandler = handlers.Length > 0 ? handlers[0] : null;
        }
        if (currentParticleHandler != null)
        {
            currentParticleHandler.featureEnabled = data.enableParticles;
            currentParticleHandler.enabled = data.enableParticles;
        }
        PetVoiceReactionHandler.GlobalHoverObjectsEnabled = data.enableParticles;

        foreach (var amm in Resources.FindObjectsOfTypeAll<AvatarMinecraftMessages>())
            amm.enableMinecraftMessages = data.enableMinecraftMessages;

        SaveLoadHandler.Instance.ApplyWalking();
        if (happiWalkToggle) happiWalkToggle.interactable = data.enableLocomotion;

    }

    public void ResetToDefaults()
    {
        enableDancingToggle?.SetIsOnWithoutNotify(true);
        enableMouseTrackingToggle?.SetIsOnWithoutNotify(true);
        isTopmostToggle?.SetIsOnWithoutNotify(false);
        enableParticlesToggle?.SetIsOnWithoutNotify(true);
        bloomToggle?.SetIsOnWithoutNotify(true);
        dayNightToggle?.SetIsOnWithoutNotify(true);
        enableWindowSittingToggle?.SetIsOnWithoutNotify(true);
        enableDiscordRPCToggle?.SetIsOnWithoutNotify(true);
        enableHandHoldingToggle?.SetIsOnWithoutNotify(true);
        ambientOcclusionToggle?.SetIsOnWithoutNotify(true);
        enableIKToggle?.SetIsOnWithoutNotify(true);
        enableDanceSwitchToggle?.SetIsOnWithoutNotify(true);
        followMusicToggle?.SetIsOnWithoutNotify(true);
        enableRandomMessagesToggle?.SetIsOnWithoutNotify(false);
        enableHusbandoModeToggle?.SetIsOnWithoutNotify(false);
        enableAutoMemoryTrimToggle?.SetIsOnWithoutNotify(false);
        enableMinecraftMessagesToggle?.SetIsOnWithoutNotify(false);
        enableFeedSystemToggle?.SetIsOnWithoutNotify(false);
        enableRandomAvatarToggle?.SetIsOnWithoutNotify(false);
        enableLocomotionToggle?.SetIsOnWithoutNotify(false);
        SaveLoadHandler.Instance.data.enableLocomotion = false;
        happiWalkToggle?.SetIsOnWithoutNotify(false);
        SaveLoadHandler.Instance.data.happiWalk = false;


        var data = SaveLoadHandler.Instance.data;
        data.enableDancing = true;
        data.enableMouseTracking = true;
        data.isTopmost = false;
        data.enableParticles = true;
        data.bloom = true;
        data.dayNight = true;
        data.enableWindowSitting = true;
        data.enableDiscordRPC = true;
        data.enableHandHolding = true;
        data.ambientOcclusion = true;
        data.enableIK = true;
        data.enableDanceSwitch = true;
        data.followMusic = true;
        data.enableRandomMessages = false;
        data.enableHusbandoMode = false;
        data.enableAutoMemoryTrim = false;
        data.enableFeedSystem = false;
        data.enableMinecraftMessages = false;
        SaveLoadHandler.Instance.SaveToDisk();
        ApplySettings();
    }

    private void Save()
    {
        SaveLoadHandler.Instance.SaveToDisk();
        SaveLoadHandler.ApplyAllSettingsToAllAvatars();
    }
}