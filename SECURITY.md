# Security / 安全说明

- Windows DPAPI protects saved profiles for the current Windows user. Other processes running as that user may still decrypt them. Active login files and temporary sign-in files may contain plaintext credentials. Notes and plan labels are not encrypted.
- The switcher uses the local Codex CLI to sign in and request quota information. Use a trusted installation. Do not share your Windows profile, Codex home, vault, recovery files or login output.
- 凭据存档位于本机 CodexLocalSwitcher 目录。切换时会替换当前登录文件，确认成功后删除本次恢复备份。切换前应保存工作。
- 请勿公开上传真实日志、授权链接、设备码、登录文件、账号截图或可复现凭据泄露的细节。若仓库启用了私密漏洞报告，请通过 GitHub Security 私下联系维护者。使用模拟数据描述问题。
