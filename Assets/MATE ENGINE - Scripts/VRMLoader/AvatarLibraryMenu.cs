using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Newtonsoft.Json;
using UnityEngine.Events;
using System.Linq;
using UnityEngine.Audio;
using System.Collections;
using System;

public class AvatarLibraryMenu : MonoBehaviour
{
    [Header("Default Model")]
    public GameObject defaultAvatarPrefab;
    public Texture2D defaultAvatarThumbnail;
    public string defaultAvatarDisplayName = "Zome";
    public string defaultAvatarAuthor = "Yorshka";
    public string defaultAvatarVersion = "1.0";
    public string defaultAvatarFileType = "Built-in";


    [Header("UI References")]
    public GameObject avatarItemPrefab;
    public GameObject avatarItemPrefabDLC;
    public Transform contentParent;
    public GameObject libraryPanel;

    [Header("DLC Avatars")]
    public List<DLCEntry> dlcAvatars = new List<DLCEntry>();

    private Coroutine liveUpdateRoutine;
    [SerializeField] private float liveUpdateInterval = 3f;


    private string avatarsJsonPath => Path.Combine(Application.persistentDataPath, "avatars.json");
    private string thumbnailsFolder => Path.Combine(Application.persistentDataPath, "Thumbnails");

    private List<AvatarEntry> avatarEntries = new List<AvatarEntry>();

    [System.Serializable]
    public class DLCEntry
    {
        public GameObject prefab;
        public string displayName;
        public string author;
        public string version;
        public string fileType;
        public Texture2D thumbnail;
    }

    [System.Serializable]
    public class AvatarEntry
    {
        public string displayName;
        public string author;
        public string version;
        public string fileType;
        public string filePath;
        public string thumbnailPath;
        public int polygonCount;
        public bool isSteamWorkshop = false;
        public ulong steamFileId = 0;
        public bool isNSFW = false;

        public bool isOwner = false;
    }


    private AvatarLibraryView view;

    private void Start()
    {
        view = libraryPanel.AddComponent<AvatarLibraryView>();
        view.Bind(this);
    }

    public void OpenLibrary()
    {
        libraryPanel.SetActive(true);

        var auto = FindAnyObjectByType<SteamWorkshopAutoLoader>();
        if (auto != null)
        {
            auto.RefreshWorkshopAvatars();
        }

        if (liveUpdateRoutine != null) StopCoroutine(liveUpdateRoutine);
        liveUpdateRoutine = StartCoroutine(LiveUpdateWhileOpen());
    }

    public void CloseLibrary()
    {
        libraryPanel.SetActive(false);
        if (liveUpdateRoutine != null) { StopCoroutine(liveUpdateRoutine); liveUpdateRoutine = null; }
    }

    private IEnumerator LiveUpdateWhileOpen()
    {
        var auto = FindAnyObjectByType<SteamWorkshopAutoLoader>();
        while (libraryPanel != null && libraryPanel.activeInHierarchy)
        {
            if (auto != null)
            {
                auto.RefreshWorkshopAvatars();
                if (auto.hadChangesLastRun)
                {
                    ReloadAvatars();
                }
            }

            yield return new WaitForSeconds(liveUpdateInterval);
        }
    }

    private void LoadAvatarList()
    {
        avatarEntries.Clear();

        if (File.Exists(avatarsJsonPath))
        {
            try
            {
                string json = File.ReadAllText(avatarsJsonPath);
                avatarEntries = JsonConvert.DeserializeObject<List<AvatarEntry>>(json) ?? new List<AvatarEntry>();
            }
            catch (System.Exception e)
            {
                Debug.LogError("[AvatarLibraryMenu] Failed to load avatars.json: " + e.Message);
            }
        }

        try
        {
            string workshopDir = Path.GetFullPath(Path.Combine(Application.persistentDataPath, "Steam Workshop"));
            bool changed = false;

            foreach (var e in avatarEntries)
            {
                if (e != null && !e.isOwner)
                {
                    string full = string.IsNullOrEmpty(e.filePath) ? "" : Path.GetFullPath(e.filePath);
                    bool isLocal = !string.IsNullOrEmpty(full) && File.Exists(full) &&
                                   !full.StartsWith(workshopDir, StringComparison.OrdinalIgnoreCase);

                    if (!e.isSteamWorkshop && e.steamFileId == 0 && isLocal)
                    {
                        e.isOwner = true;
                        changed = true;
                    }
                }
            }

            if (changed)
            {
                string newJson = JsonConvert.SerializeObject(avatarEntries, Formatting.Indented);
                File.WriteAllText(avatarsJsonPath, newJson);
            }
        }
        catch { }
    }


    internal IEnumerator Populate()
    {
        LoadAvatarList();
        if (defaultAvatarPrefab != null)
        {
            GameObject item = Instantiate(
                avatarItemPrefabDLC != null ? avatarItemPrefabDLC : avatarItemPrefab,
                contentParent
            );
            SetupDefaultAvatarItem(item);
        }

        foreach (var dlc in dlcAvatars)
        {
            if (dlc.prefab == null) continue;
            GameObject item = Instantiate(avatarItemPrefabDLC != null ? avatarItemPrefabDLC : avatarItemPrefab, contentParent);
            SetupDLCItem(item, dlc);
        }
        int added = 0;
        foreach (var entry in avatarEntries)
        {
            if (entry == null || string.IsNullOrEmpty(entry.filePath)) continue;
            GameObject item = Instantiate(avatarItemPrefab, contentParent);
            SetupAvatarItem(item, entry);
            if (++added % 10 == 0) yield return null;
        }
    }


    private void SetupDefaultAvatarItem(GameObject item)
    {
        RawImage thumbnail = item.transform.Find("RawImage").GetComponent<RawImage>();
        TMP_Text titleText = item.transform.Find("Title").GetComponent<TMP_Text>();
        TMP_Text authorText = item.transform.Find("Author").GetComponent<TMP_Text>();
        TMP_Text versionText = item.transform.Find("Version").GetComponent<TMP_Text>();
        TMP_Text fileTypeText = item.transform.Find("File Type").GetComponent<TMP_Text>();
        TMP_Text polygonText = item.transform.Find("Polygons")?.GetComponent<TMP_Text>();
        Button loadButton = item.transform.Find("Button").GetComponent<Button>();

        if (thumbnail != null && defaultAvatarThumbnail != null)
            thumbnail.texture = defaultAvatarThumbnail;
        if (titleText != null) titleText.text = "Name: " + defaultAvatarDisplayName;
        if (authorText != null) authorText.text = "Author: " + defaultAvatarAuthor;
        if (versionText != null) versionText.text = "Version: " + defaultAvatarVersion;
        if (fileTypeText != null) fileTypeText.text = "Format: " + defaultAvatarFileType;
        if (polygonText != null && defaultAvatarPrefab != null)
        {
            int polyCount = 0;
            foreach (var mesh in defaultAvatarPrefab.GetComponentsInChildren<MeshFilter>(true))
                if (mesh.sharedMesh != null) polyCount += mesh.sharedMesh.triangles.Length / 3;
            foreach (var smr in defaultAvatarPrefab.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                if (smr.sharedMesh != null) polyCount += smr.sharedMesh.triangles.Length / 3;
            polygonText.text = "Polygons: " + polyCount;
        }
        loadButton.onClick.RemoveAllListeners();
        loadButton.onClick.AddListener(() => {
            var loader = FindAnyObjectByType<VRMLoader>();
            if (loader != null)
                loader.ActivateDefaultModel();
        });
    }




    private void SetupDLCItem(GameObject item, DLCEntry dlc)
    {
        RawImage thumbnail = item.transform.Find("RawImage").GetComponent<RawImage>();
        TMP_Text titleText = item.transform.Find("Title").GetComponent<TMP_Text>();
        TMP_Text authorText = item.transform.Find("Author").GetComponent<TMP_Text>();
        TMP_Text versionText = item.transform.Find("Version").GetComponent<TMP_Text>();
        TMP_Text fileTypeText = item.transform.Find("File Type").GetComponent<TMP_Text>();
        TMP_Text polygonText = item.transform.Find("Polygons")?.GetComponent<TMP_Text>();
        Button loadButton = item.transform.Find("Button").GetComponent<Button>();
        Button removeButton = item.transform.Find("Remove")?.GetComponent<Button>();
        Button uploadButton = item.transform.Find("Upload")?.GetComponent<Button>();
        Slider uploadSlider = item.transform.Find("UploadBar")?.GetComponent<Slider>();

        if (titleText != null) titleText.text = "Name: " + (!string.IsNullOrEmpty(dlc.displayName) ? dlc.displayName : dlc.prefab.name);
        if (authorText != null) authorText.text = "Author: " + dlc.author;
        if (versionText != null) versionText.text = "Version: " + dlc.version;
        if (fileTypeText != null) fileTypeText.text = "Format: " + dlc.fileType;

        int polyCount = 0;
        foreach (var mesh in dlc.prefab.GetComponentsInChildren<MeshFilter>(true))
            if (mesh.sharedMesh != null) polyCount += mesh.sharedMesh.triangles.Length / 3;
        foreach (var smr in dlc.prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            if (smr.sharedMesh != null) polyCount += smr.sharedMesh.triangles.Length / 3;
        if (polygonText != null) polygonText.text = "Polygons: " + polyCount;

        if (thumbnail != null && dlc.thumbnail != null)
        {
            thumbnail.texture = dlc.thumbnail;
        }

        loadButton.onClick.RemoveAllListeners();
        loadButton.onClick.AddListener(() => LoadAvatar(dlc.prefab.name));

        if (uploadSlider != null) uploadSlider.gameObject.SetActive(false);
    }

    private void SetupAvatarItem(GameObject item, AvatarEntry entry)
    {
        RawImage thumbnail = item.transform.Find("RawImage").GetComponent<RawImage>();
        TMP_Text titleText = item.transform.Find("Title").GetComponent<TMP_Text>();
        TMP_Text authorText = item.transform.Find("Author").GetComponent<TMP_Text>();
        TMP_Text versionText = item.transform.Find("Version").GetComponent<TMP_Text>();
        TMP_Text fileTypeText = item.transform.Find("File Type").GetComponent<TMP_Text>();
        TMP_Text polygonText = item.transform.Find("Polygons")?.GetComponent<TMP_Text>();
        Button loadButton = item.transform.Find("Button").GetComponent<Button>();
        Button removeButton = item.transform.Find("Remove").GetComponent<Button>();
        Button uploadButton = item.transform.Find("Upload")?.GetComponent<Button>();
        Slider uploadSlider = item.transform.Find("UploadBar")?.GetComponent<Slider>();
        Toggle nsfwToggle = item.transform.Find("NSFW")?.GetComponent<Toggle>();
        if (nsfwToggle != null)
        {
            nsfwToggle.isOn = entry.isNSFW;
            nsfwToggle.onValueChanged.RemoveAllListeners();
            nsfwToggle.onValueChanged.AddListener((val) =>
            {
                entry.isNSFW = val;
                var match = avatarEntries.FirstOrDefault(e => e?.filePath == entry.filePath);
                if (match != null)
                {
                    match.isNSFW = val;
                    SaveAvatars();
                }
            });

        }

        if (titleText != null) titleText.text = "Name: " + entry.displayName;
        if (authorText != null) authorText.text = "Author: " + entry.author;
        if (versionText != null) versionText.text = "Version: " + entry.version;
        if (fileTypeText != null) fileTypeText.text = "Format: " + entry.fileType;
        if (polygonText != null) polygonText.text = "Polygons: " + entry.polygonCount;

        if (thumbnail) view.Track(thumbnail, entry.thumbnailPath);

        loadButton.onClick.RemoveAllListeners();
        loadButton.onClick.AddListener(() => LoadAvatar(entry.filePath));
        var holdHandler = removeButton.GetComponent<DeleteButtonHoldHandler>();
        if (holdHandler == null)
            holdHandler = removeButton.gameObject.AddComponent<DeleteButtonHoldHandler>();
        holdHandler.entry = entry;
        holdHandler.labelText = removeButton.GetComponentInChildren<TMP_Text>();
        holdHandler.audioSource = item.GetComponentInChildren<AudioSource>();

        if (uploadButton != null) uploadButton.gameObject.SetActive(entry.isOwner);
        if (uploadSlider != null) uploadSlider.gameObject.SetActive(false);
        if (uploadButton != null && uploadButton.gameObject.activeSelf)
        {
            uploadButton.onClick.RemoveAllListeners();
            uploadButton.onClick.AddListener(() =>
            {
                if (nsfwToggle != null)
                    entry.isNSFW = nsfwToggle.isOn;

                var match = avatarEntries.FirstOrDefault(e => e?.filePath == entry.filePath);
                if (match != null)
                {
                    match.isNSFW = entry.isNSFW;
                    SaveAvatars();
                    SteamWorkshopHandler.Instance.UploadToWorkshop(match, uploadSlider);
                }
            });

            var handler = uploadButton.GetComponent<UploadButtonHoldHandler>();
            if (handler != null)
            {
                handler.entry = entry;

                handler.progressSlider = uploadSlider;
                handler.labelText = uploadButton.GetComponentInChildren<TMP_Text>();
            }
        }


        if (uploadSlider != null)
        {
            uploadSlider.gameObject.SetActive(false);
        }
    }



    private void LoadAvatar(string path)
    {
        var loader = FindAnyObjectByType<VRMLoader>();
        if (loader != null)
        {
            loader.LoadVRM(path);
        }
        else
        {
            Debug.LogError("[AvatarLibraryMenu] VRMLoader not found in scene!");
        }
    }

    internal static string ModelKey(string filePath)
    {
        using (var hash = System.Security.Cryptography.SHA256.Create())
        {
            var bytes = System.Text.Encoding.UTF8.GetBytes(Path.GetFullPath(filePath));
            return BitConverter.ToString(hash.ComputeHash(bytes)).Replace("-", "");
        }
    }

    internal static string ThumbnailPath(string folder, string filePath)
    {
        return Path.Combine(folder, ModelKey(filePath) + "_thumb.png");
    }

    internal static bool ThumbnailInUse(IEnumerable<AvatarEntry> entries, AvatarEntry removed)
    {
        return entries.Any(e => e != null && e != removed &&
            string.Equals(e.thumbnailPath, removed.thumbnailPath, StringComparison.OrdinalIgnoreCase));
    }

    public static void AddAvatarToLibrary(string displayName, string author, string version, string fileType, string filePath, Texture2D thumbnail, int polygonCount)
    {
        string avatarsJsonPath = Path.Combine(Application.persistentDataPath, "avatars.json");
        string thumbnailsFolder = Path.Combine(Application.persistentDataPath, "Thumbnails");

        if (!Directory.Exists(thumbnailsFolder))
            Directory.CreateDirectory(thumbnailsFolder);

        List<AvatarEntry> entries = new List<AvatarEntry>();

        if (File.Exists(avatarsJsonPath))
        {
            try
            {
                string json = File.ReadAllText(avatarsJsonPath);
                entries = JsonConvert.DeserializeObject<List<AvatarEntry>>(json);
            }
            catch (JsonException ex)
            {
                Debug.LogWarning("模型库读取失败，已保留原文件。" + ex.Message);
                return;
            }
        }
        if (entries == null) return;
        var existing = entries.FirstOrDefault(e => e?.filePath == filePath);
        // 已有自定义缩略图保持原样，仅在旧记录共用同一图片时拆分。
        if (existing != null && (thumbnail == null || !ThumbnailInUse(entries, existing))) return;

        string thumbnailPath = ThumbnailPath(thumbnailsFolder, filePath);
        if (thumbnail != null) File.WriteAllBytes(thumbnailPath, thumbnail.EncodeToPNG());
        if (existing != null)
            existing.thumbnailPath = thumbnailPath;
        else
            entries.Add(new AvatarEntry
            {
                displayName = displayName,
                author = author,
                version = version,
                fileType = fileType,
                filePath = filePath,
                thumbnailPath = thumbnailPath,
                polygonCount = polygonCount,
                isOwner = true
            });

        string newJson = JsonConvert.SerializeObject(entries, Formatting.Indented);
        File.WriteAllText(avatarsJsonPath, newJson);
    }

    public void ReloadAvatars()
    {
        if (view && view.isActiveAndEnabled) view.Refresh();
    }

    private static bool SameModelPath(string a, string b)
    {
        if (string.IsNullOrWhiteSpace(a) || string.IsNullOrWhiteSpace(b)) return false;
        try
        {
            var comparison = Application.platform == RuntimePlatform.WindowsPlayer
                ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
            return string.Equals(Path.GetFullPath(a), Path.GetFullPath(b), comparison);
        }
        catch (Exception ex) when (ex is ArgumentException || ex is NotSupportedException || ex is PathTooLongException)
        {
            return false;
        }
    }

    internal void RemoveAvatar(AvatarEntry entryToRemove)
    {
        if (entryToRemove == null) return;
        string avatarsJsonPath = Path.Combine(Application.persistentDataPath, "avatars.json");

        if (!File.Exists(avatarsJsonPath))
            return;

        List<AvatarEntry> entries = new List<AvatarEntry>();

        try
        {
            string json = File.ReadAllText(avatarsJsonPath);
            entries = JsonConvert.DeserializeObject<List<AvatarEntry>>(json);
        }
        catch (JsonException ex)
        {
            Debug.LogWarning("模型库读取失败，已取消删除。" + ex.Message);
            return;
        }
        if (entries == null || entries.RemoveAll(e => SameModelPath(e?.filePath, entryToRemove.filePath)) == 0) return;

        if (entryToRemove.isSteamWorkshop && File.Exists(entryToRemove.filePath))
        {
            try
            {
                File.Delete(entryToRemove.filePath);
                Debug.Log("[AvatarLibraryMenu] Deleted Workshop model file: " + entryToRemove.filePath);
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("[AvatarLibraryMenu] Could not delete Workshop model file: " + e.Message);
            }
        }

        if (File.Exists(entryToRemove.thumbnailPath) && !ThumbnailInUse(entries, entryToRemove))
        {
            try
            {
                File.Delete(entryToRemove.thumbnailPath);
            }
            catch { }
        }

        string newJson = JsonConvert.SerializeObject(entries, Formatting.Indented);
        File.WriteAllText(avatarsJsonPath, newJson);

        var settings = SaveLoadHandler.Instance;
        if (settings && SameModelPath(settings.data?.selectedModelPath, entryToRemove.filePath))
        {
            var loader = FindAnyObjectByType<VRMLoader>();
            if (loader) loader.ActivateDefaultModel();
            else
            {
                settings.data.selectedModelPath = "";
                settings.SaveToDisk();
            }
        }
        ReloadAvatars();
    }
    private void SaveAvatars()
    {
        string avatarsJsonPath = Path.Combine(Application.persistentDataPath, "avatars.json");
        string newJson = JsonConvert.SerializeObject(avatarEntries, Formatting.Indented);
        File.WriteAllText(avatarsJsonPath, newJson);
    }

}