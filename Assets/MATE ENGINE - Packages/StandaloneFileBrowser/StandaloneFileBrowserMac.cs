#if UNITY_STANDALONE_OSX || UNITY_EDITOR_OSX

using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Linq;

namespace SFB {
    public class StandaloneFileBrowserMac : IStandaloneFileBrowser {
        private static string helperPath;

        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Initialize() {
#if UNITY_EDITOR_OSX
            helperPath = Path.GetFullPath("Library/MateNative/matesfbhelper");
#else
            var root = new DirectoryInfo(UnityEngine.Application.dataPath);
            while (root != null && root.Name != "Contents") root = root.Parent;
            if (root != null) helperPath = Path.Combine(root.FullName, "MacOS/matesfbhelper");
#endif
        }

        private static ProcessStartInfo Dialog(string mode, string title, string directory) {
            var info = new ProcessStartInfo {
                FileName = helperPath,
                RedirectStandardOutput = true,
                UseShellExecute = false,
                StandardOutputEncoding = Encoding.UTF8
            };
            info.EnvironmentVariables["MATE_MODE"] = mode;
            info.EnvironmentVariables["MATE_TITLE"] = title ?? "";
            info.EnvironmentVariables["MATE_DIR"] = directory ?? "";
            return info;
        }

        private static void SetTypes(ProcessStartInfo info, ExtensionFilter[] filters) {
            info.EnvironmentVariables["MATE_TYPES"] = filters == null ? "" :
                string.Join(",", filters.SelectMany(f => f.Extensions ?? Array.Empty<string>()));
        }

        private static string[] Run(ProcessStartInfo info) {
            if (string.IsNullOrEmpty(info.FileName)) return Array.Empty<string>();
            try {
                using (var process = Process.Start(info)) {
                    string output = process.StandardOutput.ReadToEnd();
                    process.WaitForExit();
                    if (process.ExitCode == 0)
                        return output.Split(new[] { (char)0 }, StringSplitOptions.RemoveEmptyEntries);
                    Console.Error.WriteLine("文件选择器异常退出 " + process.ExitCode);
                }
            }
            catch (System.ComponentModel.Win32Exception ex) {
                Console.Error.WriteLine("无法启动文件选择器 " + ex.Message);
            }
            return Array.Empty<string>();
        }

        public string[] OpenFilePanel(string title, string directory, ExtensionFilter[] extensions, bool multiselect) {
            var info = Dialog("open", title, directory);
            info.EnvironmentVariables["MATE_MULTI"] = multiselect ? "1" : "0";
            SetTypes(info, extensions);
            return Run(info);
        }

        public void OpenFilePanelAsync(string title, string directory, ExtensionFilter[] extensions, bool multiselect, Action<string[]> cb) {
            ThreadPool.QueueUserWorkItem(_ => {
                string[] paths = OpenFilePanel(title, directory, extensions, multiselect);
                if (cb != null) cb(paths);
            });
        }

        public string[] OpenFolderPanel(string title, string directory, bool multiselect) {
            var info = Dialog("folder", title, directory);
            info.EnvironmentVariables["MATE_MULTI"] = multiselect ? "1" : "0";
            return Run(info);
        }

        public void OpenFolderPanelAsync(string title, string directory, bool multiselect, Action<string[]> cb) {
            ThreadPool.QueueUserWorkItem(_ => {
                string[] paths = OpenFolderPanel(title, directory, multiselect);
                if (cb != null) cb(paths);
            });
        }

        public string SaveFilePanel(string title, string directory, string defaultName, ExtensionFilter[] extensions) {
            var info = Dialog("save", title, directory);
            info.EnvironmentVariables["MATE_NAME"] = defaultName ?? "";
            SetTypes(info, extensions);
            return Run(info).FirstOrDefault() ?? "";
        }

        public void SaveFilePanelAsync(string title, string directory, string defaultName, ExtensionFilter[] extensions, Action<string> cb) {
            ThreadPool.QueueUserWorkItem(_ => {
                string path = SaveFilePanel(title, directory, defaultName, extensions);
                if (cb != null) cb(path);
            });
        }
    }
}

#endif
