using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection.Metadata;
using System.Text;
using WordConvert = Microsoft.Office.Interop.Word;
namespace ConverPDFtoWord
{
    internal class Pdf2DocxService
    {
        private readonly string _exePath;

        public Pdf2DocxService(string exePath)
        {
            _exePath = exePath;
        }

        public async Task<string> ConverWithWord(string pdfPath, CancellationToken token)
        {
            if (!File.Exists(pdfPath))
                throw new Exception("File không tồn tại: " + pdfPath);

            string docxPath = Path.ChangeExtension(pdfPath, ".docx");

            return await Task.Run(() =>
            {
                token.ThrowIfCancellationRequested();

                WordConvert.Application wordApp = null;
                WordConvert.Document doc = null;

                try
                {
                    object missing = Type.Missing;
                    object fileName = pdfPath;
                    object readOnly = true;
                    object isVisible = false;

                    wordApp = new WordConvert.Application
                    {
                        Visible = false,
                        DisplayAlerts = WordConvert.WdAlertLevel.wdAlertsNone
                    };

                    doc = wordApp.Documents.Open(
                        ref fileName,
                        ref missing,
                        ref readOnly,
                        ref missing,
                        ref missing,
                        ref missing,
                        ref missing,
                        ref missing,
                        ref missing,
                        ref missing,
                        ref missing,
                        ref isVisible
                    );

                    object outputFile = docxPath;
                    object format = WordConvert.WdSaveFormat.wdFormatXMLDocument;

                    doc.SaveAs2(ref outputFile, ref format);

                    return docxPath;
                }
                finally
                {
                    if (doc != null)
                    {
                        doc.Close(false);
                        System.Runtime.InteropServices.Marshal.ReleaseComObject(doc);
                    }

                    if (wordApp != null)
                    {
                        wordApp.Quit(false);
                        System.Runtime.InteropServices.Marshal.ReleaseComObject(wordApp);
                    }

                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                }

            }, token);
        }

        public async Task ConverWithPythontAsync(string pdfPath, CancellationToken token)
        {

            if (!File.Exists(pdfPath))
                throw new Exception("File không tồn tại: " + pdfPath);

            var startInfo = new ProcessStartInfo
            {
                FileName = Path.Combine(Application.StartupPath, "..", "..", "..", "Paython", "dist", "convert.exe"),
                Arguments = $"\"{pdfPath}\"",
                WorkingDirectory = Application.StartupPath,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using var process = new Process { StartInfo = startInfo };

            process.Start();

            string output = await process.StandardOutput.ReadToEndAsync();
            string error = await process.StandardError.ReadToEndAsync();

            await process.WaitForExitAsync(token);

            if (process.ExitCode != 0)
            {
                throw new Exception(
                    $"ExitCode: {process.ExitCode}\nOutput: {output}\nError: {error}");
            }
        }
    }
}
