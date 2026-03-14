using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WxSj
{
    public partial class Form1 : Form
    {
        private string lastSourceFolder = "";
        private string lastUdiskFolder = "";
        private string lastTargetFolder = "";
        
        public Form1()
        {
            InitializeComponent();
            LoadSettings();
        }
        private void LoadSettings()
        {
            try
            {
                if (File.Exists("settings.txt"))
                {
                    string[] lines = File.ReadAllLines("settings.txt");
                    if (lines.Length >= 3)
                    {
                        lastSourceFolder = lines[0];
                        lastUdiskFolder = lines[1];
                        lastTargetFolder = lines[2];
                        
                        if (Directory.Exists(lastSourceFolder))
                            txtSource.Text = lastSourceFolder;
                        if (Directory.Exists(lastUdiskFolder))
                            txtUdisk.Text = lastUdiskFolder;
                        if (Directory.Exists(lastTargetFolder))
                            txtTarget.Text = lastTargetFolder;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载设置失败: " + ex.Message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void SaveSettings()
        {
            try
            {
                File.WriteAllLines("settings.txt", new string[] 
                { 
                    txtSource.Text, 
                    txtUdisk.Text,
                    txtTarget.Text 
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("保存设置失败: " + ex.Message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void btnSelectSource_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = "选择卫星数据源文件夹";
                if (!string.IsNullOrEmpty(lastSourceFolder) && Directory.Exists(lastSourceFolder))
                    dialog.SelectedPath = lastSourceFolder;
                    
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtSource.Text = dialog.SelectedPath;
                    lastSourceFolder = dialog.SelectedPath;
                }
            }
        }
        private void btnSelectUdisk_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = "选择U盘文件夹";
                if (!string.IsNullOrEmpty(lastUdiskFolder) && Directory.Exists(lastUdiskFolder))
                    dialog.SelectedPath = lastUdiskFolder;
                    
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtUdisk.Text = dialog.SelectedPath;
                    lastUdiskFolder = dialog.SelectedPath;
                }
            }
        }
        private void btnSelectTarget_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = "选择目标文件夹";
                if (!string.IsNullOrEmpty(lastTargetFolder) && Directory.Exists(lastTargetFolder))
                    dialog.SelectedPath = lastTargetFolder;
                    
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtTarget.Text = dialog.SelectedPath;
                    lastTargetFolder = dialog.SelectedPath;
                }
            }
        }
        private void btnDownloadToUdisk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSource.Text) || !Directory.Exists(txtSource.Text))
            {
                MessageBox.Show("请选择有效的卫星数据源文件夹", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(txtUdisk.Text) || !Directory.Exists(txtUdisk.Text))
            {
                MessageBox.Show("请选择有效的U盘文件夹", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var result = MessageBox.Show("确定要将卫星数据下载到U盘吗？\n\n源文件夹: " + txtSource.Text + "\nU盘: " + txtUdisk.Text, 
                    "确认下载", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                
                if (result != DialogResult.Yes)
                    return;

                btnDownloadToUdisk.Enabled = false;
                btnUploadData.Enabled = false;
                progressBar1.Visible = true;
                progressBar1.Style = ProgressBarStyle.Marquee;
                
                Task.Run(() =>
                {
                    try
                    {
                        SafeCopyDirectory(txtSource.Text, txtUdisk.Text);
                        
                        this.Invoke(new Action(() =>
                        {
                            progressBar1.Visible = false;
                            btnDownloadToUdisk.Enabled = true;
                            btnUploadData.Enabled = true;
                            MessageBox.Show("卫星数据下载至U盘完成！", "完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            SaveSettings();
                        }));
                    }
                    catch (Exception ex)
                    {
                        this.Invoke(new Action(() =>
                        {
                            progressBar1.Visible = false;
                            btnDownloadToUdisk.Enabled = true;
                            btnUploadData.Enabled = true;
                            MessageBox.Show("下载失败: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }));
                    }
                });
            }
            catch (Exception ex)
            {
                btnDownloadToUdisk.Enabled = true;
                btnUploadData.Enabled = true;
                progressBar1.Visible = false;
                MessageBox.Show("下载失败: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnUploadData_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUdisk.Text) || !Directory.Exists(txtUdisk.Text))
            {
                MessageBox.Show("请选择有效的U盘文件夹", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(txtTarget.Text) || !Directory.Exists(txtTarget.Text))
            {
                MessageBox.Show("请选择有效的目标文件夹", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var result = MessageBox.Show("确定要将U盘数据上传到目标文件夹吗？\n\n重要：此操作只会移动U盘中的文件到目标文件夹，不会删除U盘文件夹本身。\n\nU盘: " + txtUdisk.Text + "\n目标: " + txtTarget.Text, 
                "确认上传", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (result != DialogResult.Yes)
                return;

            try
            {
                btnDownloadToUdisk.Enabled = false;
                btnUploadData.Enabled = false;
                progressBar1.Visible = true;
                progressBar1.Style = ProgressBarStyle.Marquee;
                
                Task.Run(() =>
                {
                    try
                    {
                        UltraSafeMoveFromUdisk(txtUdisk.Text, txtTarget.Text);
                        
                        this.Invoke(new Action(() =>
                        {
                            progressBar1.Visible = false;
                            btnDownloadToUdisk.Enabled = true;
                            btnUploadData.Enabled = true;
                            MessageBox.Show("卫星数据上传完成！U盘文件夹保持不变。", "完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            SaveSettings();
                        }));
                    }
                    catch (Exception ex)
                    {
                        this.Invoke(new Action(() =>
                        {
                            progressBar1.Visible = false;
                            btnDownloadToUdisk.Enabled = true;
                            btnUploadData.Enabled = true;
                            MessageBox.Show("上传失败: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }));
                    }
                });
            }
            catch (Exception ex)
            {
                btnDownloadToUdisk.Enabled = true;
                btnUploadData.Enabled = true;
                progressBar1.Visible = false;
                MessageBox.Show("上传失败: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void SafeCopyDirectory(string sourceDir, string targetDir)
        {
            if (!Directory.Exists(targetDir))
            {
                Directory.CreateDirectory(targetDir);
            }

            string[] files = Directory.GetFiles(sourceDir);
            foreach (string file in files)
            {
                string fileName = Path.GetFileName(file);
                string destFile = Path.Combine(targetDir, fileName);
                
                try
                {
                    if (File.Exists(destFile))
                    {
                        File.Delete(destFile);
                    }
                    File.Copy(file, destFile);
                }
                catch (Exception ex)
                {
                    throw new Exception("复制文件失败: " + file + " -> " + destFile + "\n错误: " + ex.Message);
                }
            }

            string[] subDirs = Directory.GetDirectories(sourceDir);
            foreach (string subDir in subDirs)
            {
                string dirName = Path.GetFileName(subDir);
                string destSubDir = Path.Combine(targetDir, dirName);
                SafeCopyDirectory(subDir, destSubDir);
            }
        }
        private void UltraSafeMoveFromUdisk(string uDiskDir, string targetDir)
        {
            if (!Directory.Exists(targetDir))
            {
                Directory.CreateDirectory(targetDir);
            }

            string originalUDiskPath = uDiskDir;

            string[] files = Directory.GetFiles(uDiskDir);
            foreach (string file in files)
            {
                string fileName = Path.GetFileName(file);
                string destFile = Path.Combine(targetDir, fileName);
                
                try
                {
                    if (File.Exists(destFile))
                    {
                        File.Delete(destFile);
                    }
                    File.Move(file, destFile);
                }
                catch (Exception ex)
                {
                    throw new Exception("移动文件失败: " + file + " -> " + destFile + "\n错误: " + ex.Message);
                }
            }

            string[] subDirs = Directory.GetDirectories(uDiskDir);
            foreach (string subDir in subDirs)
            {
                string dirName = Path.GetFileName(subDir);
                string destSubDir = Path.Combine(targetDir, dirName);
                UltraSafeMoveFromUdisk(subDir, destSubDir);
            }

            string[] remainingDirs = Directory.GetDirectories(uDiskDir);
            bool isUDiskEmpty = true;
            foreach (string dir in remainingDirs)
            {
                if (Directory.GetFiles(dir).Length > 0 || Directory.GetDirectories(dir).Length > 0)
                {
                    isUDiskEmpty = false;
                    break;
                }
            }

            if (isUDiskEmpty)
            {
                foreach (string dir in remainingDirs)
                {
                    try
                    {
                        if (Directory.GetFiles(dir).Length == 0 && Directory.GetDirectories(dir).Length == 0)
                        {
                            Directory.Delete(dir, false);
                        }
                    }
                    catch
                    {
                    }
                }
            }

            if (!Directory.Exists(originalUDiskPath))
            {
                throw new Exception("安全错误：U盘文件夹被意外删除！操作已中止。");
            }
        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveSettings();
        }
    }
}
