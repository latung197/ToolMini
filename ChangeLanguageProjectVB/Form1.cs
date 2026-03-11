using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace ChangeLanguageProjectVB
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            string projectPath = @"D:\RobotcomFa\20-MILT\Source\GoldCoast_PC\SysMain\src";

            ExportText2(projectPath);
        }

        private void btnImPort_Click(object sender, EventArgs e)
        {
            string projectPath = @"D:\RobotcomFa\20-MILT\Source\GoldCoast_PC\SysMain\src";
            string csvFile = @"D:\Source\ToolsMini\ChangeLanguageProjectVB\bin\Debug\net8.0-windows\export_ui21.csv";
            ImportTranslationVB2(projectPath, csvFile);
        }


        private void button1_Click(object sender, EventArgs e)
        {

        }

        static void ExportText2(string projectPath)
        {
            var files = Directory.GetFiles(projectPath, "*Designer.vb", SearchOption.AllDirectories);
            var lines = new List<string>();

            lines.Add("FormName,ControlName,OriginalText,TranslatedText");

            Regex regex = new Regex(@"Me\.(.*?)\.Text\s*=\s*""(.*?)""");
            Regex dgvRegex = new Regex(@"Me\.(.*?)\.HeaderText\s*=\s*""(.*?)""");

            foreach (var file in files)
            {
                string formName = Path.GetFileNameWithoutExtension(file).Replace(".Designer", "");

                foreach (var line in File.ReadAllLines(file))
                {
                    var match = regex.Match(line);

                    if (match.Success)
                    {
                        string control = match.Groups[1].Value;
                        string text = match.Groups[2].Value;

                        lines.Add($"{formName},{control},{text},");
                        continue;
                    }

                    var dgvMatch = dgvRegex.Match(line);

                    if (dgvMatch.Success)
                    {
                        string control = dgvMatch.Groups[1].Value;
                        string text = dgvMatch.Groups[2].Value;

                        lines.Add($"{formName},{control},{text},");
                    }
                }
            }

            File.WriteAllLines("export_ui2.csv", lines);
        }

        // ---------------- EXPORT ----------------
        static void ExportText(string projectPath)
        {
            var files = Directory.GetFiles(projectPath, "*FrmCustomer.Designer.vb", SearchOption.AllDirectories);
            var lines = new List<string>();

            lines.Add("FormName,ControlName,OriginalText,TranslatedText");

            Regex regex = new Regex(@"Me\.(.*?)\.Text\s*=\s*""(.*?)""");

            foreach (var file in files)
            {
                string formName = Path.GetFileNameWithoutExtension(file).Replace(".Designer", "");

                foreach (var line in File.ReadAllLines(file))
                {
                    var match = regex.Match(line);

                    if (match.Success)
                    {
                        string control = match.Groups[1].Value;
                        string text = match.Groups[2].Value;

                        lines.Add($"{formName},{control},{text},");
                    }
                }
            }

            File.WriteAllLines("export_ui2.csv", lines);
        }

        // ---------------- IMPORT ----------------
        static void ImportTranslationVB(string projectPath, string csvFile)
        {
            var dict = LoadDictionary(csvFile);

            var files = Directory.GetFiles(projectPath, "*Designer.vb", SearchOption.AllDirectories);

            foreach (var file in files)
            {
                var lines = File.ReadAllLines(file, System.Text.Encoding.UTF8);

                for (int i = 0; i < lines.Length; i++)
                {
                    foreach (var kv in dict)
                    {
                        string pattern = $"Me.{kv.Key}.Text";

                        if (lines[i].Contains(pattern))
                        {
                            int start = lines[i].IndexOf("\"");
                            int end = lines[i].LastIndexOf("\"");

                            if (start >= 0 && end > start)
                            {
                                lines[i] =
                                    lines[i].Substring(0, start + 1) +
                                    kv.Value +
                                    lines[i].Substring(end);
                            }
                        }
                    }
                }

                File.WriteAllLines(file, lines, System.Text.Encoding.UTF8);
            }
        }

        static void ImportTranslationVB2(string projectPath, string csvFile)
        {
            var dict = LoadDictionary(csvFile);

            var files = Directory.GetFiles(projectPath, "*.Designer.vb", SearchOption.AllDirectories);

            foreach (var file in files)
            {
                string formName = Path.GetFileName(file).Replace(".Designer.vb", "");

                var lines = File.ReadAllLines(file, System.Text.Encoding.UTF8);

                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i];

                    if (!line.Contains(".Text =") && !line.Contains(".HeaderText ="))
                        continue;

                    int startName = line.IndexOf("Me.") + 3;

                    int endName;

                    if (line.Contains(".Text"))
                        endName = line.IndexOf(".Text");
                    else
                        endName = line.IndexOf(".HeaderText");

                    if (startName < 3 || endName < startName)
                        continue;

                    string controlName = line.Substring(startName, endName - startName);

                    string key = $"{formName}.{controlName}";

                    if (!dict.ContainsKey(key))
                        continue;

                    int startQuote = line.IndexOf("\"");
                    int endQuote = line.LastIndexOf("\"");

                    if (startQuote >= 0 && endQuote > startQuote)
                    {
                        lines[i] =
                            line.Substring(0, startQuote + 1) +
                            dict[key] +
                            line.Substring(endQuote);
                    }
                }

                File.WriteAllLines(file, lines, System.Text.Encoding.UTF8);
            }
        }

        static Dictionary<string, string> LoadDictionary(string csv)
        {
            var dict = new Dictionary<string, string>();

            var lines = File.ReadAllLines(csv, System.Text.Encoding.UTF8);

            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                    continue;

                var parts = lines[i].Split(',');

                if (parts.Length < 4)
                    continue;

                string formName = parts[0].Trim();
                string controlName = parts[1].Trim();
                string translated = parts[3].Trim();

                if (string.IsNullOrEmpty(translated))
                    continue;

                string key = $"{formName}.{controlName}";

                if (!dict.ContainsKey(key))
                    dict.Add(key, translated);
            }

            return dict;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string projectPath = @"D:\RobotcomFa\20-MILT\Source\GoldCoast_PC\SysMain\src";
            string csvFile = @"D:\Source\ScannerImg\ScannerImg\bin\Debug\net8.0-windows\export_ui_texts.csv";
            ImportTranslationVB(projectPath, csvFile);
        }

        //private void button3_Click(object sender, EventArgs e)
        //{
        //    string inputFile = @"C:\Users\RFVNPC\Desktop\Book2.xlsx";
        //    string outputFile = @"D:\Source\ScannerImg\ScannerImg\bin\Debug\net8.0-windows\output.xlsx";

        //    using (var wb = new XLWorkbook(inputFile))
        //    {
        //        var ws = wb.Worksheet(1);

        //        var rows = ws.RowsUsed();

        //        foreach (var row in rows)
        //        {
        //            var cell = row.Cell(4); // cột thứ 4

        //            if (!cell.IsEmpty())
        //            {
        //                string text = cell.GetString();
        //                cell.Value = RemoveVietnameseDiacritics(text);
        //            }
        //        }

        //        wb.SaveAs(outputFile);
        //    }

        //}

        public static string RemoveVietnameseDiacritics(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            string normalized = text.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder();

            foreach (char c in normalized)
            {
                if (Char.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }

            string result = sb.ToString().Normalize(NormalizationForm.FormC);
            result = result.Replace('đ', 'd').Replace('Đ', 'D');

            return result;
        }
    }
}
