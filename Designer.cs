namespace WxSj
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.txtSource = new System.Windows.Forms.TextBox();
            this.btnSelectSource = new System.Windows.Forms.Button();
            this.txtUdisk = new System.Windows.Forms.TextBox();
            this.btnSelectUdisk = new System.Windows.Forms.Button();
            this.txtTarget = new System.Windows.Forms.TextBox();
            this.btnSelectTarget = new System.Windows.Forms.Button();
            this.btnDownloadToUdisk = new System.Windows.Forms.Button();
            this.btnUploadData = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.SuspendLayout();
            // 
            // txtSource
            // 
            this.txtSource.Location = new System.Drawing.Point(120, 30);
            this.txtSource.Name = "txtSource";
            this.txtSource.Size = new System.Drawing.Size(300, 21);
            this.txtSource.TabIndex = 0;
            // 
            // btnSelectSource
            // 
            this.btnSelectSource.Location = new System.Drawing.Point(430, 28);
            this.btnSelectSource.Name = "btnSelectSource";
            this.btnSelectSource.Size = new System.Drawing.Size(75, 23);
            this.btnSelectSource.TabIndex = 1;
            this.btnSelectSource.Text = "选择";
            this.btnSelectSource.UseVisualStyleBackColor = true;
            this.btnSelectSource.Click += new System.EventHandler(this.btnSelectSource_Click);
            // 
            // txtUdisk
            // 
            this.txtUdisk.Location = new System.Drawing.Point(120, 70);
            this.txtUdisk.Name = "txtUdisk";
            this.txtUdisk.Size = new System.Drawing.Size(300, 21);
            this.txtUdisk.TabIndex = 2;
            // 
            // btnSelectUdisk
            // 
            this.btnSelectUdisk.Location = new System.Drawing.Point(430, 68);
            this.btnSelectUdisk.Name = "btnSelectUdisk";
            this.btnSelectUdisk.Size = new System.Drawing.Size(75, 23);
            this.btnSelectUdisk.TabIndex = 3;
            this.btnSelectUdisk.Text = "选择";
            this.btnSelectUdisk.UseVisualStyleBackColor = true;
            this.btnSelectUdisk.Click += new System.EventHandler(this.btnSelectUdisk_Click);
            // 
            // txtTarget
            // 
            this.txtTarget.Location = new System.Drawing.Point(120, 110);
            this.txtTarget.Name = "txtTarget";
            this.txtTarget.Size = new System.Drawing.Size(300, 21);
            this.txtTarget.TabIndex = 4;
            // 
            // btnSelectTarget
            // 
            this.btnSelectTarget.Location = new System.Drawing.Point(430, 108);
            this.btnSelectTarget.Name = "btnSelectTarget";
            this.btnSelectTarget.Size = new System.Drawing.Size(75, 23);
            this.btnSelectTarget.TabIndex = 5;
            this.btnSelectTarget.Text = "选择";
            this.btnSelectTarget.UseVisualStyleBackColor = true;
            this.btnSelectTarget.Click += new System.EventHandler(this.btnSelectTarget_Click);
            // 
            // btnDownloadToUdisk
            // 
            this.btnDownloadToUdisk.Location = new System.Drawing.Point(120, 150);
            this.btnDownloadToUdisk.Name = "btnDownloadToUdisk";
            this.btnDownloadToUdisk.Size = new System.Drawing.Size(150, 40);
            this.btnDownloadToUdisk.TabIndex = 6;
            this.btnDownloadToUdisk.Text = "下载卫星数据至U盘";
            this.btnDownloadToUdisk.UseVisualStyleBackColor = true;
            this.btnDownloadToUdisk.Click += new System.EventHandler(this.btnDownloadToUdisk_Click);
            // 
            // btnUploadData
            // 
            this.btnUploadData.Location = new System.Drawing.Point(280, 150);
            this.btnUploadData.Name = "btnUploadData";
            this.btnUploadData.Size = new System.Drawing.Size(150, 40);
            this.btnUploadData.TabIndex = 7;
            this.btnUploadData.Text = "上传卫星数据";
            this.btnUploadData.UseVisualStyleBackColor = true;
            this.btnUploadData.Click += new System.EventHandler(this.btnUploadData_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(30, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(89, 12);
            this.label1.TabIndex = 8;
            this.label1.Text = "卫星数据源：";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(30, 73);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 12);
            this.label2.TabIndex = 9;
            this.label2.Text = "U盘位置：";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(30, 113);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 12);
            this.label3.TabIndex = 10;
            this.label3.Text = "上传目标：";
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(120, 200);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(300, 23);
            this.progressBar1.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.progressBar1.TabIndex = 11;
            this.progressBar1.Visible = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(534, 241);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnUploadData);
            this.Controls.Add(this.btnDownloadToUdisk);
            this.Controls.Add(this.btnSelectTarget);
            this.Controls.Add(this.txtTarget);
            this.Controls.Add(this.btnSelectUdisk);
            this.Controls.Add(this.txtUdisk);
            this.Controls.Add(this.btnSelectSource);
            this.Controls.Add(this.txtSource);
            this.Name = "Form1";
            this.Text = "卫星数据管理工具";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtSource;
        private System.Windows.Forms.Button btnSelectSource;
        private System.Windows.Forms.TextBox txtUdisk;
        private System.Windows.Forms.Button btnSelectUdisk;
        private System.Windows.Forms.TextBox txtTarget;
        private System.Windows.Forms.Button btnSelectTarget;
        private System.Windows.Forms.Button btnDownloadToUdisk;
        private System.Windows.Forms.Button btnUploadData;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ProgressBar progressBar1;
    }
}
