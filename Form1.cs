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
                MessageBox.Show($"加载设置失败: {ex.Message}", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                MessageBox.Show($"保存设置失败: {ex.Message}", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                // 显示确认对话框
                var result = MessageBox.Show($"确定要将卫星数据下载到U盘吗？\n\n源文件夹: {txtSource.Text}\nU盘: {txtUdisk.Text}", 
                    "确认下载", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                
                if (result != DialogResult.Yes)
                    return;

                btnDownloadToUdisk.Enabled = false;
                btnUploadData.Enabled = false;
                
                // 显示进度
                progressBar1.Visible = true;
                progressBar1.Style = ProgressBarStyle.Marquee;
                
                // 异步执行复制操作
                Task.Run(() =>
                {
                    try
                    {
                        SafeCopyDirectory(txtSource.Text, txtUdisk.Text);
                        
                        // 回到UI线程更新界面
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
                            MessageBox.Show($"下载失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }));
                    }
                });
            }
            catch (Exception ex)
            {
                btnDownloadToUdisk.Enabled = true;
                btnUploadData.Enabled = true;
                progressBar1.Visible = false;
                MessageBox.Show($"下载失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

            // 确认对话框 - 特别强调不会删除U盘文件夹
            var result = MessageBox.Show($"确定要将U盘数据上传到目标文件夹吗？\n\n重要：此操作只会移动U盘中的文件到目标文件夹，不会删除U盘文件夹本身。\n\nU盘: {txtUdisk.Text}\n目标: {txtTarget.Text}", 
                "确认上传", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (result != DialogResult.Yes)
                return;

            try
            {
                btnDownloadToUdisk.Enabled = false;
                btnUploadData.Enabled = false;
                
                // 显示进度
                progressBar1.Visible = true;
                progressBar1.Style = ProgressBarStyle.Marquee;
                
                // 异步执行移动操作
                Task.Run(() =>
                {
                    try
                    {
                        // 使用完全安全的移动方法，确保不删除U盘文件夹
                        UltraSafeMoveFromUdisk(txtUdisk.Text, txtTarget.Text);
                        
                        // 回到UI线程更新界面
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
                            MessageBox.Show($"上传失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }));
                    }
                });
            }
            catch (Exception ex)
            {
                btnDownloadToUdisk.Enabled = true;
                btnUploadData.Enabled = true;
                progressBar1.Visible = false;
                MessageBox.Show($"上传失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 安全的复制目录方法
        private void SafeCopyDirectory(string sourceDir, string targetDir)
        {
            // 确保目标目录存在
            if (!Directory.Exists(targetDir))
            {
                Directory.CreateDirectory(targetDir);
            }

            // 复制所有文件
            string[] files = Directory.GetFiles(sourceDir);
            foreach (string file in files)
            {
                string fileName = Path.GetFileName(file);
                string destFile = Path.Combine(targetDir, fileName);
                
                try
                {
                    File.Copy(file, destFile, true); // 覆盖已存在的文件
                }
                catch (Exception ex)
                {
                    throw new Exception($"复制文件失败: {file} -> {destFile}\n错误: {ex.Message}");
                }
            }

            // 递归复制所有子目录
            string[] subDirs = Directory.GetDirectories(sourceDir);
            foreach (string subDir in subDirs)
            {
                string dirName = Path.GetFileName(subDir);
                string destSubDir = Path.Combine(targetDir, dirName);
                SafeCopyDirectory(subDir, destSubDir);
            }
        }

        // 完全安全的从U盘移动操作 - 绝对不会删除U盘文件夹
        private void UltraSafeMoveFromUdisk(string uDiskDir, string targetDir)
        {
            // 重要：确保目标目录存在
            if (!Directory.Exists(targetDir))
            {
                Directory.CreateDirectory(targetDir);
            }

            // 记录U盘目录的原始路径（用于验证）
            string originalUDiskPath = uDiskDir;

            // 移动所有文件（不会删除U盘目录）
            string[] files = Directory.GetFiles(uDiskDir);
            foreach (string file in files)
            {
                string fileName = Path.GetFileName(file);
                string destFile = Path.Combine(targetDir, fileName);
                
                try
                {
                    // 如果目标文件已存在，先删除（只删除同名文件）
                    if (File.Exists(destFile))
                    {
                        File.Delete(destFile);
                    }
                    
                    // 移动文件
                    File.Move(file, destFile);
                }
                catch (Exception ex)
                {
                    throw new Exception($"移动文件失败: {file} -> {destFile}\n错误: {ex.Message}");
                }
            }

            // 递归处理U盘子目录 - 使用安全的递归移动
            string[] subDirs = Directory.GetDirectories(uDiskDir);
            foreach (string subDir in subDirs)
            {
                string dirName = Path.GetFileName(subDir);
                string destSubDir = Path.Combine(targetDir, dirName);
                
                // 递归移动子目录内容
                UltraSafeMoveFromUdisk(subDir, destSubDir);
            }

            // 关键安全措施：绝对不删除U盘根目录
            // 只尝试删除U盘目录中的空子目录，但保留U盘根目录
            
            // 检查U盘目录是否为空（只包含空子目录）
            bool isUDiskEmpty = true;
            string[] remainingFiles = Directory.GetFiles(uDiskDir);
            string[] remainingDirs = Directory.GetDirectories(uDiskDir);
            
            if (remainingFiles.Length > 0)
            {
                isUDiskEmpty = false;
            }
            else
            {
                // 检查子目录是否都为空
                foreach (string dir in remainingDirs)
                {
                    if (Directory.GetFiles(dir).Length > 0 || Directory.GetDirectories(dir).Length > 0)
                    {
                        isUDiskEmpty = false;
                        break;
                    }
                }
            }

            // 如果U盘目录为空，可以选择删除空子目录，但保留根目录
            if (isUDiskEmpty)
            {
                // 只删除空子目录，不删除U盘根目录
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
                        // 忽略删除失败
                    }
                }
            }

            // 最终验证：U盘目录必须仍然存在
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
