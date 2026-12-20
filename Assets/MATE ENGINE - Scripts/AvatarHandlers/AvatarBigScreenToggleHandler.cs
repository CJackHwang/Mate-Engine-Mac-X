using UnityEngine;
using System.Collections.Generic;
using System;
#if UNITY_EDITOR
using UnityEditor;
#endif

[Serializable]
public class BigScreenToggleSetting
{
    public string componentTypeName;
    public bool disableInBigScreen = false;
}

public class AvatarBigScreenToggleHandler : MonoBehaviour
{
    public List<BigScreenToggleSetting> settings = new List<BigScreenToggleSetting>();

    private AvatarBigScreenHandler bigScreenHandler;
    private Dictionary<Behaviour, bool> wasEnabledBefore = new Dictionary<Behaviour, bool>();

    private bool applied;

    void Start()
    {
        bigScreenHandler = GetComponent<AvatarBigScreenHandler>();
    }

    void Update()
    {
        bool active = bigScreenHandler && bigScreenHandler.IsBigScreenActive;
        if (active == applied) return;
        if (!active)
        {
            RestoreComponents();
            return;
        }

        applied = true;
        foreach (var component in GetComponents<Behaviour>())
        {
            if (!component || component == this || component == bigScreenHandler) continue;
            var typeName = component.GetType().FullName;
            if (settings == null || !settings.Exists(s => s != null && s.disableInBigScreen && s.componentTypeName == typeName)) continue;
            wasEnabledBefore[component] = component.enabled;
            component.enabled = false;
        }
    }

    void OnDisable() => RestoreComponents();

    private void RestoreComponents()
    {
        applied = false;
        foreach (var pair in wasEnabledBefore)
            if (pair.Key) pair.Key.enabled = pair.Value;
        wasEnabledBefore.Clear();
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(AvatarBigScreenToggleHandler))]
public class AvatarBigScreenToggleHandlerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        var tgt = (AvatarBigScreenToggleHandler)target;

        var behaviours = tgt.GetComponents<Behaviour>();
        var already = new HashSet<string>();
        foreach (var b in behaviours)
        {
            if (!b || b == tgt || b == tgt.GetComponent<AvatarBigScreenHandler>()) continue;
            already.Add(b.GetType().FullName);
            var entry = tgt.settings.Find(e => e != null && e.componentTypeName == b.GetType().FullName);
            if (entry == null)
            {
                entry = new BigScreenToggleSetting() { componentTypeName = b.GetType().FullName, disableInBigScreen = false };
                tgt.settings.Add(entry);
            }
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(b.GetType().Name, GUILayout.Width(200));
            entry.disableInBigScreen = EditorGUILayout.ToggleLeft("disable in BigScreen", entry.disableInBigScreen, GUILayout.Width(180));
            EditorGUILayout.EndHorizontal();
        }

        tgt.settings.RemoveAll(e => e == null || !already.Contains(e.componentTypeName));

        if (GUI.changed)
            EditorUtility.SetDirty(tgt);
    }
}
#endif
