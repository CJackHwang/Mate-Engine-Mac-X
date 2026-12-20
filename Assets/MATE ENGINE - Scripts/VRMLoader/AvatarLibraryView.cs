using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

// 模型库面板会由多个按钮直接切换可见性，以面板生命周期管理缩略图。
public sealed class AvatarLibraryView : MonoBehaviour
{
    private AvatarLibraryMenu menu;
    private ScrollRect scroll;
    private readonly List<Preview> previews = new();
    private bool changed;

    public void Bind(AvatarLibraryMenu owner)
    {
        menu = owner;
        scroll = GetComponent<ScrollRect>();
        scroll.onValueChanged.AddListener(OnScroll);
        if (isActiveAndEnabled) Refresh();
    }

    private void OnEnable()
    {
        if (menu) Refresh();
    }

    public void Refresh()
    {
        Clear();
        StartCoroutine(menu.Populate());
    }

    public void Track(RawImage image, string path)
    {
        if (string.IsNullOrEmpty(path)) return;
        previews.Add(new Preview(image, path));
        changed = true;
    }

    private void OnScroll(Vector2 position) => changed = true;

    private void LateUpdate()
    {
        if (!changed) return;
        changed = false;
        var viewport = scroll.viewport;
        foreach (var preview in previews) preview.UpdateVisibility(viewport);
    }

    private void OnDisable() => Clear();

    private void Clear()
    {
        StopAllCoroutines();
        foreach (var preview in previews) preview.Release();
        previews.Clear();
        if (!menu || !menu.contentParent) return;
        foreach (Transform child in menu.contentParent) Destroy(child.gameObject);
    }

    private sealed class Preview
    {
        private readonly RawImage image;
        private readonly string path;
        private Texture2D texture;
        private bool visible;

        public Preview(RawImage image, string path)
        {
            this.image = image;
            this.path = path;
        }

        public void UpdateVisibility(RectTransform viewport)
        {
            if (!image) return;
            var rect = image.rectTransform;
            var center = viewport.InverseTransformPoint(rect.TransformPoint(rect.rect.center));
            var range = viewport.rect;
            // 在视口两边各预读一张，避免滚动边缘闪烁。
            bool show = center.y >= range.yMin - rect.rect.height && center.y <= range.yMax + rect.rect.height;
            if (show == visible) return;
            visible = show;
            if (show) Load();
            else Release();
        }

        private void Load()
        {
            if (!File.Exists(path)) return;
            try
            {
                var bytes = File.ReadAllBytes(path);
                texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                if (texture.LoadImage(bytes, true)) image.texture = texture;
                else Release();
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                Debug.LogWarning("无法读取模型缩略图 " + e.Message);
            }
        }

        public void Release()
        {
            if (!texture) return;
            if (image && image.texture == texture) image.texture = null;
            Destroy(texture);
            texture = null;
        }
    }
}
