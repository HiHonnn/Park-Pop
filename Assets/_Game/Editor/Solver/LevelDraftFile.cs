using System;
using System.IO;
using System.Text;

namespace CarMatch.Editor.Solver
{
    internal static class LevelDraftFile
    {
        private static readonly Encoding Utf8 = new UTF8Encoding(false, true);

        // JSON nháp và CSV đều nằm ngoài thư mục dữ liệu phát hành.
        internal static string CheckPath(string path, string extension = ".json")
        {
            if (string.IsNullOrWhiteSpace(path) || !Path.IsPathRooted(path) ||
                (Path.DirectorySeparatorChar == '\\' && Path.GetPathRoot(path).Length < 3))
                throw new ArgumentException($"Hãy chọn đường dẫn đầy đủ đến tệp {extension}.");

            string fullPath = Path.GetFullPath(path);
            if (!string.Equals(Path.GetExtension(fullPath), extension, StringComparison.OrdinalIgnoreCase) ||
                Path.GetFileName(fullPath).IndexOf(':') >= 0)
                throw new ArgumentException($"Chỉ hỗ trợ tệp {extension}.");

            for (var dir = new FileInfo(fullPath).Directory; dir != null; dir = dir.Parent)
            {
                string name = dir.Name.TrimEnd(' ', '.');
                if (name.Equals("Assets", StringComparison.OrdinalIgnoreCase) ||
                    name.Equals("Resources", StringComparison.OrdinalIgnoreCase) ||
                    name.Equals("Packages", StringComparison.OrdinalIgnoreCase) ||
                    name.Equals("ProjectSettings", StringComparison.OrdinalIgnoreCase) ||
                    name.Equals(".git", StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentException("Hãy chọn bản nháp ngoài Assets, Resources và thư mục cấu hình.");
                if (dir.Exists && (dir.Attributes & FileAttributes.ReparsePoint) != 0)
                    throw new ArgumentException("Không dùng thư mục liên kết cho bản nháp.");
            }
            return fullPath;
        }

        internal static LevelDraft Load(string path)
        {
            string source = CheckPath(path);
            if ((File.GetAttributes(source) & FileAttributes.ReparsePoint) != 0)
                throw new ArgumentException("Không mở tệp liên kết.");
            string json = Utf8.GetString(File.ReadAllBytes(source));
            if (json.Length > 0 && json[0] == '\uFEFF')
                json = json.Substring(1);
            return LevelDraft.Parse(Path.GetFileName(source), json);
        }

        internal static void SaveNew(string path, LevelDraft draft)
        {
            string destination = CheckPath(path);
            byte[] bytes = Utf8.GetBytes(draft.Export());
            // CreateNew vẫn từ chối ghi đè nếu tên tệp bị chiếm sau khi đóng hộp thoại.
            using var stream = new FileStream(destination, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            stream.Write(bytes, 0, bytes.Length);
        }
    }
}
