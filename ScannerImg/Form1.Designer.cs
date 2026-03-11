namespace ScannerImg
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.PictureBox pictureBoxOriginal;
        private System.Windows.Forms.PictureBox pictureBoxResult;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnProcess;
        private System.Windows.Forms.Button btnSave;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBoxOriginal = new PictureBox();
            pictureBoxResult = new PictureBox();
            btnLoad = new Button();
            btnProcess = new Button();
            btnSave = new Button();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxOriginal).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxResult).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxOriginal
            // 
            pictureBoxOriginal.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxOriginal.Location = new Point(20, 70);
            pictureBoxOriginal.Name = "pictureBoxOriginal";
            pictureBoxOriginal.Size = new Size(551, 511);
            pictureBoxOriginal.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxOriginal.TabIndex = 0;
            pictureBoxOriginal.TabStop = false;
            // 
            // pictureBoxResult
            // 
            pictureBoxResult.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxResult.Location = new Point(577, 70);
            pictureBoxResult.Name = "pictureBoxResult";
            pictureBoxResult.Size = new Size(602, 511);
            pictureBoxResult.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxResult.TabIndex = 1;
            pictureBoxResult.TabStop = false;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(20, 20);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(120, 35);
            btnLoad.TabIndex = 2;
            btnLoad.Text = "Load Image";
            btnLoad.Click += btnLoad_Click;
            // 
            // btnProcess
            // 
            btnProcess.Location = new Point(160, 20);
            btnProcess.Name = "btnProcess";
            btnProcess.Size = new Size(120, 35);
            btnProcess.TabIndex = 3;
            btnProcess.Text = "Process";
            btnProcess.Click += btnProcess_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(300, 20);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 35);
            btnSave.TabIndex = 4;
            btnSave.Text = "Save";
            btnSave.Click += btnSave_Click;
            // 
            // button1
            // 
            button1.Location = new Point(38, 627);
            button1.Name = "button1";
            button1.Size = new Size(120, 35);
            button1.TabIndex = 5;
            button1.Text = "btn Export";
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(188, 627);
            button2.Name = "button2";
            button2.Size = new Size(120, 35);
            button2.TabIndex = 6;
            button2.Text = "btn Import";
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(363, 627);
            button3.Name = "button3";
            button3.Size = new Size(120, 35);
            button3.TabIndex = 7;
            button3.Text = "btn Import";
            button3.Click += button3_Click;
            // 
            // Form1
            // 
            ClientSize = new Size(1206, 674);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(pictureBoxOriginal);
            Controls.Add(pictureBoxResult);
            Controls.Add(btnLoad);
            Controls.Add(btnProcess);
            Controls.Add(btnSave);
            Name = "Form1";
            Text = "Offline Document Scanner";
            ((System.ComponentModel.ISupportInitialize)pictureBoxOriginal).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxResult).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
    }
}
