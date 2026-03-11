using ClosedXML.Excel;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using System;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ScannerImg
{
    public partial class Form1 : Form
    {
        Mat sourceImage;
        Mat processedImage;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Images|*.jpg;*.png;*.jpeg";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                sourceImage = Cv2.ImRead(dlg.FileName);
                pictureBoxOriginal.Image = BitmapConverter.ToBitmap(sourceImage);
            }
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            if (sourceImage == null) return;

            Mat doc = DetectDocument(sourceImage);
            processedImage = BrightenFullImage(doc);// Enhance(doc);

            pictureBoxResult.Image = BitmapConverter.ToBitmap(processedImage);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (processedImage == null) return;

            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "JPEG|*.jpg";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                Cv2.ImWrite(dlg.FileName, processedImage);
            }
        }

        // Detect document edges
        Mat DetectDocument(Mat src)
        {
            Mat gray = new Mat();
            Cv2.CvtColor(src, gray, ColorConversionCodes.BGR2GRAY);

            Mat blur = new Mat();
            Cv2.GaussianBlur(gray, blur, new OpenCvSharp.Size(5, 5), 0);

            Mat edges = new Mat();
            Cv2.Canny(blur, edges, 50, 150);

            // Không crop nữa
            return src;
        }

        Mat BrightenFullImage(Mat src)
        {
            // 1. Chuyển sang Lab để tách độ sáng (L)
            Mat lab = new Mat();
            Cv2.CvtColor(src, lab, ColorConversionCodes.BGR2Lab);
            Mat[] channels = Cv2.Split(lab);
            Mat L = channels[0];

            // 2. Làm phẳng nền (Divide) - Bước này khử bóng đổ
            Mat background = new Mat();
            Cv2.GaussianBlur(L, background, new OpenCvSharp.Size(0, 0), 65);
            Cv2.Divide(L, background, L, scale: 255);

            // 3. TẠO MẶT NẠ NỀN TRẮNG (Cực kỳ quan trọng)
            // Những gì > 210 sẽ được coi là nền, giúp bảo vệ vùng này không bị ám màu/xám
            Mat whiteMask = new Mat();
            Cv2.Threshold(L, whiteMask, 250, 255, ThresholdTypes.Binary);

            // 4. LÀM ĐẬM NỘI DUNG (Chữ, Con dấu, Ảnh chân dung)
            // Dùng CLAHE để tăng tương phản vùng tối mà không cháy vùng sáng
            using (var clahe = Cv2.CreateCLAHE(clipLimit: 3.0, tileGridSize: new OpenCvSharp.Size(8, 8)))
            {
                clahe.Apply(L, L);
            }

            // 5. KHÓA NỀN TRẮNG TINH
            // Ép toàn bộ vùng đã xác định là nền ở bước 3 về trắng tuyệt đối (255)
            // Việc này loại bỏ hoàn toàn hiện tượng nền bị ám xám hoặc màu lạ
            L.SetTo(new Scalar(255), whiteMask);

            // 6. LÀM RÕ ĐƯỜNG NÉT (Sharpen)
            Mat finalL = new Mat();
            Cv2.GaussianBlur(L, finalL, new OpenCvSharp.Size(0, 0), 1.5);
            Cv2.AddWeighted(L, 1.8, finalL, -0.8, 0, L);

            // 7. Gộp lại và chuyển về BGR
            channels[0] = L;
            Cv2.Merge(channels, lab);
            Mat result = new Mat();
            Cv2.CvtColor(lab, result, ColorConversionCodes.Lab2BGR);
            return result;
        }

        // làm trắng loại 1
        Mat BrightenFullImage1(Mat src)
        {
            // 1. Chuyển sang grayscale
            Mat gray = new Mat();
            Cv2.CvtColor(src, gray, ColorConversionCodes.BGR2GRAY);

            // 2. Ước lượng nền (Blur rất lớn để lấy tone màu nền)
            Mat background = new Mat();
            Cv2.GaussianBlur(gray, background, new OpenCvSharp.Size(0, 0), 50);

            // 3. Chuẩn hóa: Kết quả sẽ là ảnh grayscale có nền trắng tinh nhưng vẫn giữ được chi tiết
            Mat normalized = new Mat();
            Cv2.Divide(gray, background, normalized, scale: 255);

            // 4. (Quan trọng) Áp dụng lại độ sáng/màu vào ảnh gốc
            // Thay vì SetTo, ta dùng phép nhân hoặc hòa trộn để giữ lại màu sắc con dấu/ảnh chân dung
            Mat result = new Mat();
            Cv2.CvtColor(normalized, result, ColorConversionCodes.GRAY2BGR); // Chuyển lại sang BGR để giữ màu

            // Nếu bạn muốn giữ nguyên màu gốc của ảnh/con dấu nhưng nền trắng:
            // Dùng phép Divide trực tiếp trên các kênh màu của src
            Mat finalResult = new Mat();
            Mat bgBGR = new Mat();
            Cv2.GaussianBlur(src, bgBGR, new OpenCvSharp.Size(0, 0), 50);
            Cv2.Divide(src, bgBGR, finalResult, scale: 255);

            return finalResult;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string projectPath = @"D:\RobotcomFa\20-MILT\Source\GoldCoast_PC\SysMain\src";

            ExportText(projectPath);
        }

        // ---------------- EXPORT ----------------
        static void ExportText(string projectPath)
        {
            var files = Directory.GetFiles(projectPath, "*.Designer.vb", SearchOption.AllDirectories);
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

            File.WriteAllLines("export_ui_texts.csv", lines);
        }

        // ---------------- IMPORT ----------------
        static void ImportTranslationVB(string projectPath, string csvFile)
        {
            var dict = LoadDictionary(csvFile);

            var files = Directory.GetFiles(projectPath, "*.Designer.vb", SearchOption.AllDirectories);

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
        static Dictionary<string, string> LoadDictionary(string csv)
        {
            var dict = new Dictionary<string, string>();

            var lines = File.ReadAllLines(csv, System.Text.Encoding.UTF8);

            for (int i = 1; i < lines.Length; i++)
            {
                var parts = lines[i].Split(',');

                if (parts.Length >= 4)
                {
                    string controlName = parts[1].Trim();
                    string translated = parts[3].Trim();

                    if (!string.IsNullOrEmpty(translated))
                    {
                        dict[controlName] = translated;
                    }
                }
            }

            return dict;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string projectPath = @"D:\RobotcomFa\20-MILT\Source\GoldCoast_PC\SysMain\src";
            string csvFile = @"D:\Source\ScannerImg\ScannerImg\bin\Debug\net8.0-windows\export_ui_texts.csv";
            ImportTranslationVB(projectPath, csvFile);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string inputFile = @"C:\Users\RFVNPC\Desktop\Book2.xlsx";
            string outputFile = @"D:\Source\ScannerImg\ScannerImg\bin\Debug\net8.0-windows\output.xlsx";

            using (var wb = new XLWorkbook(inputFile))
            {
                var ws = wb.Worksheet(1);

                var rows = ws.RowsUsed();

                foreach (var row in rows)
                {
                    var cell = row.Cell(4); // cột thứ 4

                    if (!cell.IsEmpty())
                    {
                        string text = cell.GetString();
                        cell.Value = RemoveVietnameseDiacritics(text);
                    }
                }

                wb.SaveAs(outputFile);
            }

        }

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
