using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace TinyExpedition.Game
{
    /// <summary>
    /// StreamingAssets 파일 읽기. Windows·에디터에서는 일반 파일이라 File로 읽지만,
    /// Android에서는 StreamingAssets가 APK 안(jar:file://...)에 들어 있어 File.Exists가 항상 false다.
    /// 그래서 경로가 URL이면 UnityWebRequest로 읽는다(로컬 APK 읽기라 끝날 때까지 기다려도 짧다).
    /// 테스트가 임시 폴더를 넣는 경우를 포함해, 일반 경로는 지금까지처럼 File을 그대로 쓴다.
    /// </summary>
    public static class StreamingFiles
    {
        // 없는 파일을 매번 다시 요청하지 않도록 URL 결과만 기억한다 (APK 안 파일은 실행 중 바뀌지 않는다).
        private static readonly Dictionary<string, byte[]> UrlCache = new Dictionary<string, byte[]>();

        public static bool IsUrl(string path) => path.Contains("://");

        /// <summary>파일이 있으면 내용, 없으면 null.</summary>
        public static byte[] TryReadAllBytes(string path)
        {
            if (!IsUrl(path)) return File.Exists(path) ? File.ReadAllBytes(path) : null;
            if (UrlCache.TryGetValue(path, out var cached)) return cached;
            byte[] bytes = null;
            using (var req = UnityWebRequest.Get(path))
            {
                var op = req.SendWebRequest();
                while (!op.isDone) System.Threading.Thread.Sleep(1);
                if (req.result == UnityWebRequest.Result.Success) bytes = req.downloadHandler.data;
            }
            UrlCache[path] = bytes;
            return bytes;
        }

        public static string TryReadAllText(string path)
        {
            var bytes = TryReadAllBytes(path);
            return bytes == null ? null : Encoding.UTF8.GetString(StripBom(bytes));
        }

        /// <summary>없으면 FileNotFoundException (기획 데이터처럼 꼭 있어야 하는 파일용).</summary>
        public static string ReadAllText(string path)
        {
            if (!IsUrl(path)) return File.ReadAllText(path);
            return TryReadAllText(path) ?? throw new FileNotFoundException("StreamingAssets 파일 없음: " + path, path);
        }

        private static byte[] StripBom(byte[] b)
        {
            if (b.Length >= 3 && b[0] == 0xEF && b[1] == 0xBB && b[2] == 0xBF)
            {
                var r = new byte[b.Length - 3];
                System.Array.Copy(b, 3, r, 0, r.Length);
                return r;
            }
            return b;
        }
    }
}
