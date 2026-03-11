using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ConverPDFtoWord
{
    public partial class Main : Form
    {
        private readonly Pdf2DocxService _service;
        private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(3); // 3 file song song
        private CancellationTokenSource _cts;

        public Main()
        {
            InitializeComponent();

            _service = new Pdf2DocxService("convert.exe");

            AllowDrop = true;
            DragEnter += Form1_DragEnter;
            DragDrop += Form1_DragDrop;

            SetupGrid();
        }

        private void SetupGrid()
        {
            gridFiles.Columns.Add("File", "File");
            gridFiles.Columns.Add("Status", "Status");
            gridFiles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void Form1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
        }

        private void Form1_DragDrop(object sender, DragEventArgs e)
        {
            var files = (string[])e.Data.GetData(DataFormats.FileDrop);

            foreach (var file in files.Where(f => Path.GetExtension(f).ToLower() == ".pdf"))
            {
                gridFiles.Rows.Add(file, "Waiting");
            }
        }

        private async void btnConvert_Click(object sender, EventArgs e)
        {
            btnConvert.Enabled = false;
            progressBar.Value = 0;
            progressBar.Maximum = gridFiles.Rows.Count;

            _cts = new CancellationTokenSource();

            var tasks = new List<Task>();

            for (int i = 0; i < gridFiles.Rows.Count; i++)
            {
                int rowIndex = i;
                string file = gridFiles.Rows[i].Cells[0].Value.ToString();

                tasks.Add(ProcessFileAsync(file, rowIndex));
            }

            await Task.WhenAll(tasks);

            lblStatus.Text = "Hoàn tất!";
            btnConvert.Enabled = true;
        }

        private async Task ProcessFileAsync(string file, int rowIndex)
        {
            await _semaphore.WaitAsync();

            try
            {
                UpdateStatus(rowIndex, "Processing...");

                await _service.ConverWithPythontAsync(file, _cts.Token);

                UpdateStatus(rowIndex, "Done");
            }
            catch (Exception ex)
            {
                UpdateStatus(rowIndex, "Error");
            }
            finally
            {
                Invoke(() =>
                {
                    progressBar.Value += 1;
                });

                _semaphore.Release();
            }
        }

        private void UpdateStatus(int rowIndex, string status)
        {
            Invoke(() =>
            {
                gridFiles.Rows[rowIndex].Cells[1].Value = status;
            });
        }
    }
}
