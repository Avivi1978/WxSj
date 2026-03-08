import os
import shutil
import tkinter as tk
from tkinter import filedialog, messagebox, ttk
import json

class FileManagerApp:
    def __init__(self, root):
        self.root = root
        self.root.title("文件管理器")
        self.root.geometry("1024x768")
        
        # 配置文件路径
        self.config_file = "file_manager_config.json"
        self.config = self.load_config()
        
        # 创建界面
        self.create_widgets()
        
    def load_config(self):
        """加载配置文件"""
        if os.path.exists(self.config_file):
            try:
                with open(self.config_file, 'r', encoding='utf-8') as f:
                    return json.load(f)
            except:
                return {"source_folder": "", "target_folder": "", "upload_folder": ""}
        return {"source_folder": "", "target_folder": "", "upload_folder": ""}
    
    def save_config(self):
        """保存配置文件"""
        try:
            with open(self.config_file, 'w', encoding='utf-8') as f:
                json.dump(self.config, f, ensure_ascii=False, indent=2)
            return True
        except:
            return False
    
    def create_widgets(self):
        """创建界面组件"""
        # 主框架
        main_frame = ttk.Frame(self.root, padding="10")
        main_frame.grid(row=0, column=0, sticky=(tk.W, tk.E, tk.N, tk.S))
        
        # 配置区域
        config_frame = ttk.LabelFrame(main_frame, text="配置设置", padding="10")
        config_frame.grid(row=0, column=0, columnspan=2, sticky=(tk.W, tk.E), pady=5)
        
        # 源文件夹配置
        ttk.Label(config_frame, text="源文件夹:").grid(row=0, column=0, sticky=tk.W, pady=2)
        self.source_var = tk.StringVar(value=self.config.get("source_folder", ""))
        ttk.Entry(config_frame, textvariable=self.source_var, width=50).grid(row=0, column=1, padx=5)
        ttk.Button(config_frame, text="浏览", command=self.browse_source).grid(row=0, column=2)
        
        # 目标文件夹配置
        ttk.Label(config_frame, text="下载文件夹:").grid(row=1, column=0, sticky=tk.W, pady=2)
        self.target_var = tk.StringVar(value=self.config.get("target_folder", ""))
        ttk.Entry(config_frame, textvariable=self.target_var, width=50).grid(row=1, column=1, padx=5)
        ttk.Button(config_frame, text="浏览", command=self.browse_target).grid(row=1, column=2)
        
        # 上传文件夹配置
        ttk.Label(config_frame, text="上传文件夹:").grid(row=2, column=0, sticky=tk.W, pady=2)
        self.upload_var = tk.StringVar(value=self.config.get("upload_folder", ""))
        ttk.Entry(config_frame, textvariable=self.upload_var, width=50).grid(row=2, column=1, padx=5)
        ttk.Button(config_frame, text="浏览", command=self.browse_upload).grid(row=2, column=2)
        
        # 保存配置按钮
        ttk.Button(config_frame, text="保存配置", command=self.save_configuration).grid(row=3, column=1, pady=10)
        
        # 操作区域
        operation_frame = ttk.LabelFrame(main_frame, text="文件操作", padding="10")
        operation_frame.grid(row=1, column=0, columnspan=2, sticky=(tk.W, tk.E), pady=5)
        
        # 下载按钮（复制文件）
        ttk.Button(operation_frame, text="下载", command=self.download_files, 
                  style="Accent.TButton").grid(row=0, column=0, padx=20, pady=10, ipadx=20, ipady=10)
        
        # 上传按钮（移动文件）
        ttk.Button(operation_frame, text="上传", command=self.upload_files, 
                  style="Accent.TButton").grid(row=0, column=1, padx=20, pady=10, ipadx=20, ipady=10)
        
        # 日志区域
        log_frame = ttk.LabelFrame(main_frame, text="操作日志", padding="10")
        log_frame.grid(row=2, column=0, columnspan=2, sticky=(tk.W, tk.E, tk.N, tk.S), pady=5)
        
        # 日志文本框
        self.log_text = tk.Text(log_frame, height=10, width=70)
        scrollbar = ttk.Scrollbar(log_frame, orient="vertical", command=self.log_text.yview)
        self.log_text.configure(yscrollcommand=scrollbar.set)
        
        self.log_text.grid(row=0, column=0, sticky=(tk.W, tk.E, tk.N, tk.S))
        scrollbar.grid(row=0, column=1, sticky=(tk.N, tk.S))
        
        # 配置网格权重
        main_frame.columnconfigure(0, weight=1)
        main_frame.rowconfigure(2, weight=1)
        log_frame.columnconfigure(0, weight=1)
        log_frame.rowconfigure(0, weight=1)
        
    def browse_source(self):
        """浏览选择源文件夹"""
        folder = filedialog.askdirectory(title="选择源文件夹")
        if folder:
            self.source_var.set(folder)
    
    def browse_target(self):
        """浏览选择目标文件夹"""
        folder = filedialog.askdirectory(title="选择下载文件夹")
        if folder:
            self.target_var.set(folder)
    
    def browse_upload(self):
        """浏览选择上传文件夹"""
        folder = filedialog.askdirectory(title="选择上传文件夹")
        if folder:
            self.upload_var.set(folder)
    
    def save_configuration(self):
        """保存配置"""
        self.config["source_folder"] = self.source_var.get()
        self.config["target_folder"] = self.target_var.get()
        self.config["upload_folder"] = self.upload_var.get()
        
        if self.save_config():
            messagebox.showinfo("成功", "配置已保存！")
            self.log("配置已保存")
        else:
            messagebox.showerror("错误", "保存配置失败！")
    
    def log(self, message):
        """添加日志"""
        self.log_text.insert(tk.END, f"{message}\n")
        self.log_text.see(tk.END)
        self.root.update()
    
    def download_files(self):
        """下载功能：复制源文件夹所有文件到目标文件夹"""
        source = self.source_var.get()
        target = self.target_var.get()
        
        if not source or not target:
            messagebox.showerror("错误", "请先配置源文件夹和目标文件夹！")
            return
        
        if not os.path.exists(source):
            messagebox.showerror("错误", "源文件夹不存在！")
            return
        
        if not os.path.exists(target):
            try:
                os.makedirs(target)
                self.log(f"创建目标文件夹: {target}")
            except:
                messagebox.showerror("错误", "无法创建目标文件夹！")
                return
        
        try:
            files_copied = 0
            for filename in os.listdir(source):
                source_path = os.path.join(source, filename)
                target_path = os.path.join(target, filename)
                
                if os.path.isfile(source_path):
                    shutil.copy2(source_path, target_path)
                    self.log(f"复制: {filename}")
                    files_copied += 1
            
            messagebox.showinfo("完成", f"下载完成！共复制 {files_copied} 个文件")
            self.log(f"下载操作完成，共复制 {files_copied} 个文件")
            
        except Exception as e:
            messagebox.showerror("错误", f"下载过程中发生错误: {str(e)}")
            self.log(f"错误: {str(e)}")
    
    def upload_files(self):
        """上传功能：移动目标文件夹所有文件到上传文件夹（覆盖）"""
        source = self.target_var.get()
        target = self.upload_var.get()
        
        if not source or not target:
            messagebox.showerror("错误", "请先配置下载文件夹和上传文件夹！")
            return
        
        if not os.path.exists(source):
            messagebox.showerror("错误", "下载文件夹不存在！")
            return
        
        if not os.path.exists(target):
            try:
                os.makedirs(target)
                self.log(f"创建上传文件夹: {target}")
            except:
                messagebox.showerror("错误", "无法创建上传文件夹！")
                return
        
        try:
            files_moved = 0
            for filename in os.listdir(source):
                source_path = os.path.join(source, filename)
                target_path = os.path.join(target, filename)
                
                if os.path.isfile(source_path):
                    # 如果目标文件已存在，先删除
                    if os.path.exists(target_path):
                        os.remove(target_path)
                    
                    shutil.move(source_path, target_path)
                    self.log(f"移动: {filename}")
                    files_moved += 1
            
            messagebox.showinfo("完成", f"上传完成！共移动 {files_moved} 个文件")
            self.log(f"上传操作完成，共移动 {files_moved} 个文件")
            
        except Exception as e:
            messagebox.showerror("错误", f"上传过程中发生错误: {str(e)}")
            self.log(f"错误: {str(e)}")

def main():
    root = tk.Tk()
    app = FileManagerApp(root)
    root.mainloop()

if __name__ == "__main__":
    main()
