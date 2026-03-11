# 卫星数据管理工具打包脚本
param(
    [string]$Configuration = "Release",
    [string]$OutputDir = ".\publish"
)

Write-Host "=== 卫星数据管理工具打包程序 ===" -ForegroundColor Green
Write-Host "目标平台: WIN7/WIN10兼容" -ForegroundColor Yellow
Write-Host "配置: $Configuration" -ForegroundColor Cyan

# 检查.NET环境
Write-Host "
1. 检查.NET环境..." -ForegroundColor Green
$dotnetVersion = dotnet --version
if ($LASTEXITCODE -ne 0) {
    Write-Host "错误: 未安装.NET SDK，请先安装.NET Framework 4.7.2或更高版本" -ForegroundColor Red
    exit 1
}
Write-Host "检测到.NET版本: $dotnetVersion" -ForegroundColor Green

# 清理输出目录
Write-Host "
2. 清理输出目录..." -ForegroundColor Green
if (Test-Path $OutputDir) {
    Remove-Item -Path $OutputDir -Recurse -Force
}
New-Item -ItemType Directory -Path $OutputDir -Force | Out-Null

# 恢复NuGet包
Write-Host "
3. 恢复NuGet包..." -ForegroundColor Green
dotnet restore
if ($LASTEXITCODE -ne 0) {
    Write-Host "错误: NuGet包恢复失败" -ForegroundColor Red
    exit 1
}

# 构建项目
Write-Host "
4. 构建项目..." -ForegroundColor Green
dotnet build --configuration $Configuration --verbosity minimal
if ($LASTEXITCODE -ne 0) {
    Write-Host "错误: 项目构建失败" -ForegroundColor Red
    exit 1
}

# 发布单文件应用程序
Write-Host "
5. 发布单文件应用程序..." -ForegroundColor Green
dotnet publish --configuration $Configuration --runtime win-x86 --self-contained true --output $OutputDir /p:PublishSingleFile=true
if ($LASTEXITCODE -ne 0) {
    Write-Host "错误: 发布失败" -ForegroundColor Red
    exit 1
}

# 检查生成的文件
Write-Host "
6. 检查生成的文件..." -ForegroundColor Green
$exePath = Join-Path $OutputDir "SatelliteDataTransfer.exe"
if (Test-Path $exePath) {
    $fileSize = (Get-Item $exePath).Length / 1MB
    Write-Host "生成的可执行文件: $exePath" -ForegroundColor Green
    Write-Host "文件大小: $([math]::Round($fileSize, 2)) MB" -ForegroundColor Yellow
} else {
    Write-Host "错误: 可执行文件未生成" -ForegroundColor Red
    exit 1
}

Write-Host "
=== 打包完成 ===" -ForegroundColor Green
Write-Host "可执行文件位置: $exePath" -ForegroundColor Yellow
Write-Host "
使用说明:" -ForegroundColor Green
Write-Host "1. 将publish文件夹中的SatelliteDataTransfer.exe复制到目标计算机" -ForegroundColor White
Write-Host "2. 程序支持WIN7 SP1和WIN10系统" -ForegroundColor White
Write-Host "3. 无需安装.NET Framework，程序已包含运行时" -ForegroundColor White
