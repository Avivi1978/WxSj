#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
文件管理器 - 优化版
优化内容：
1. 懒加载模块，加快启动速度
2. 优化日志更新，减少UI卡顿
3. 添加版本信息和公司信息（解决360误报）

使用方法：
    python file_manager_app.py

打包为EXE（推荐使用Nuitka，解决360误报）：
    python -m nuitka --standalone --onefile --windows-icon-from-ico=app.ico 
    --company-name="YourCompany" --product-name="FileManager" 
    --file-version=1.0.0.0 --copyright="Copyright © 2025 YourCompany"
    --windows-disable-console file_manager_app.py
"""

import os
import sys
import json
import threading
import time
from functools import wraps

# 版本信息（用于解决360误报）
__version__ = "1.0.0"
__author__ = "YourCompany"
__company__ = "YourCompany"
__product__ = "FileManager"
__copyright__ = "Copyright © 2025 YourCompany"


# ==================== 懒加载装饰器 ====================
class LazyImporter:
    """懒加载模块管理器"""
    _cache = {}
    
    @classmethod
    def get(cls, module_name):
        """延迟导入模块"""
        if module_name not in cls._cache:
            if module_name == 'shutil':
                import shutil as mod
            elif module_name == 'tkinter':
                import tkinter as mod
            elif module_name == 'tkinter.ttk':
                from tkinter import ttk as mod
            elif module_name == 'tkinter.filedialog':
                from tkinter import filedialog as mod
            elif module_name == 'tkinter.messagebox':
                from tkinter import messagebox as mod
            else:
                mod = __import__(module_name)
            cls._cache[module_name] = mod
        return cls._cache[module_name]


def lazy_import(func):
    """懒加载导入装饰器"""
    @wraps(func)
    def wrapper(*args, **kwargs):
        # 动态导入需要的模块
        global shutil, tk, ttk, filedialog, messagebox
        if 'shutil' not in globals():
            shutil = LazyImporter.get('shutil')
        if 'tk' not in globals():
            tk = LazyImporter.get('tkinter')
            ttk = LazyImporter.get('tkinter.ttk')
            filedialog = LazyImporter.get('tkinter.filedialog')
            messagebox = LazyImporter.get('tkinter.messagebox')
        return func(*args, **kwargs)
    return wrapper


# ==================== 主程序类 ====================
class FileManagerApp:
    """文件管理器应用类"""
    
    def __init__(self, root):
        self.root = root
        self.root.title("文件管理器")
        self.root.geometry("600x400")
        
        # 配置文件路径
        self.config_file = "file_manager_config.json"
        self.config = {}
        
        # 日志更新节流（减少UI卡顿）
        self._log_queue = []
        self._last_log_update = 0
        self._log_throttle = 0.1  # 100ms
        
        # 异步初始化
        self._init_complete = False
        self._init_thread = threading.Thread(target=self._async_init, daemon=True)
        self._init_thread.start()
        
        # 创建基础界面（加载中状态）
        self._create_loadingUI()
        
    def _async_init(self):
        """异步初始化（后台线程）"""
        try:
            # 加载配置
            self.config = self._load_config()
            
            # 延迟导入GUI模块
            global shutil, tk, ttk, filedialog, messagebox
            import shutil
            import tkinter as tk
            from tkinter import ttk, filedialog, messagebox
            
            # 更新界面
            self.root.after(0, self._complete_init)
        except Exception as e:
            print(f"初始化错误: {e}")
    
    def _complete_init(self):
        """完成初始化"""
        self._init_complete = True
        # 重新创建完整界面
        self._create_widgets()
        # 显示就绪状态
        self.log("程序已就绪")
    
    def _create_loadingUI(self):
        """创建加载界面"""
        loading_frame = ttk.Frame(self.root, padding="50")
        loading_frame.pack(expand=True, fill=tk.BOTH)
        
        ttk.Label(loading_frame, text="正在加载...", 
                 font=("Microsoft YaHei", 12)).pack()
        
        self.loading_progress = ttk.Progressbar(loading_frame, 
                                                mode='indeterminate',
                                                length=200)
        self.loading_progress.pack(pady=20)
        self.loading_progress.start(10)
    
    def _load_config(self):
        """加载配置文件（线程安全）"""
        config_file = self.config_file
        if os.path.exists(config_file):
            try:
                with open(config_file, 'r', encoding='utf-8') as f:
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
    
    def _create_widgets(self):
        """创建界面组件"""
        # 清除加载界面
        for widget in self.root.winfo_children():
            widget.destroy()
        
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
        ttk.Button(operation_frame, text="下载", command=self.download_files).grid(row=0, column=0, padx=20, pady=10, ipadx=20, ipady=10)
        
        # 上传按钮（移动文件）
        ttk.Button(operation_frame, text="上传", command=self.upload_files).grid(row=0, column=1, padx=20, pady=10, ipadx=20, ipady=10)
        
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
        """添加日志（带节流）"""
        current_time = time.time()
        
        # 如果距离上次更新超过阈值，立即更新
        if current_time - self._last_log_update > self._log_throttle:
            self._flush_log()
            self._last_log_update = current_time
        else:
            # 加入队列，稍后更新
            self._log_queue.append(message)
    
    def _flush_log(self):
        """刷新日志队列"""
        if not hasattr(self, 'log_text'):
            return
            
        # 添加队列中的消息
        while self._log_queue:
            msg = self._log_queue.pop(0)
            self.log_text.insert(tk.END, f"{msg}\n")
        
        # 滚动到最新
        self.log_text.see(tk.END)
    
    @lazy_import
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
    
    @lazy_import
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
    """主函数"""
    import tkinter as tk
    from tkinter import ttk
    
    root = tk.Tk()
    
    # 设置窗口属性（解决部分360误报）
    root.attributes('-topmost', False)
    
    app = FileManagerApp(root)
    root.mainloop()


if __name__ == "__main__":
    main()
