# Codex Switch Plus

在 Windows 上管理 Codex 桌面端的多个登录，查看不同工作区的剩余额度和本地重置时间。

[中文说明](#快速开始) · [English](README.en.md) · [安全说明](SECURITY.md) · [MIT](LICENSE)

![使用虚构账号的界面预览](docs/zh.png)

基于 [Gerson369/chatgpt-codex-switch v0.1.0](https://github.com/Gerson369/chatgpt-codex-switch/tree/v0.1.0) 的独立社区分支，与 OpenAI 无隶属关系。感谢原作者提供账号存储、切换恢复和额度查询功能。

## 界面语言

首次启动时，中文系统使用简体中文，其他系统使用英文。点击标题栏右侧的 **English** 或 **简体中文** 即可切换。切换会重建工具窗口并刷新额度，不会重启 Codex。操作进行中请等待完成。语言偏好保存在 `%LOCALAPPDATA%\CodexLocalSwitcher\language.txt`，与账号分开。用户备注和外部登录窗口保留原语言。

演示模式可使用 `--preview --zh` 或 `--preview --en`，不会修改已保存的选择。

## Plus 版改动

- 单列布局将账号、工作区和额度并排显示，适配 Windows 显示缩放。可按邮箱、备注或套餐搜索。
- 支持 Pro Lite、Plus、Pro 等套餐。未识别的套餐保留有效的原始名称，避免默认标成团队。工作区标签根据套餐推断，不代表组织权限。
- 刷新后，底栏汇总**任一窗口剩余不足 20%** 的工作区数量，单独统计未获取到额度的工作区。只显示服务返回的窗口，不在后台轮询。
- 右键账号或点击行末菜单，选择 **复制额度摘要**。只复制额度窗口、剩余比例和有效的重置时间，不复制邮箱、备注、账号 ID 或报错原文。

## 快速开始

适用于 Windows 10/11 x64、.NET Framework 4.8 和 Microsoft Store 版 Codex。需使用 ChatGPT 文件登录。API Key、系统密钥环和临时登录模式不适用。

1. 在 Codex 中正常登录。按下方步骤构建并运行 `dist\CodexSwitchPlus.exe`。首次启动会将已有的有效登录保存到本机加密存档。
2. 选择「添加账号」，按 Codex 登录提示完成授权。点击「刷新额度」查看各工作区。凭据过期时可重新添加对应账号。
3. **先保存工作并结束运行中的任务。** 切换会关闭识别到的 Codex 桌面端及相关后台进程并重新启动，不会自动恢复任务。
4. 选中目标账号并切换。回到 Codex 核实身份和工作区，然后点击「确认切换成功」。如有异常，选择「恢复切换前账号」。

本工具与原版共享账号存档，请勿同时运行。切换账号沿用同一份本地项目、对话和配置，不能用来隔离不同用户的数据。云端可见内容由服务端决定。

## 从源码构建

在仓库根目录打开 PowerShell，运行以下命令。使用 Windows 自带的 .NET Framework 64 位 C# 编译器，无需安装 NuGet 包。

```powershell
.\build.ps1
.\dist\CodexSwitchPlus.exe --preview
```

第一条命令生成程序并运行模拟凭据、恢复、额度和套餐测试。第二条用虚构数据预览界面。去掉 `--preview` 即可正常运行。

## 贡献

界面代码在 `src/DarkUi.cs`、`src/CardUi.cs` 和 `src/Theme.cs`。额度解析和匿名摘要分别在 `src/QuotaDisplay.cs` 和 `src/QuotaSummary.cs`。提交改动前请运行测试，截图请使用演示模式。不要提交真实账号数据。

保留原作者 Gerson369 的 [MIT 许可声明](LICENSE)。发行包也应附带 LICENSE。
