---
name: gpt-chan
description: 用户明确要在 Windows 上召唤、检查或找回 GPT Chan 防御龙桌宠时使用。
---

安装后首次启用需要用户在 Codex 自行审查 SessionStart 钩子。不得替用户信任钩子。用户明确要唤起桌宠时，用 PowerShell 从本技能目录定位 ../../runtime/GPTChan.exe，验证路径后用 Start-Process -FilePath 启动，使用 -WindowStyle Hidden。重复启动可召回。仅在用户需要排查时运行该程序的 --doctor 或 --inspect，转述可用能力。不要读取密钥、用户消息或替用户开启 AI 吐槽。
