# GPT Chan · 防御龙

Windows 版 Codex 的白龙娘桌宠。戳脸会叠甲，摸头会续期。默认启动保持龙娘形态，切换推理等级不会变身。

[下载 Windows 版](https://github.com/sharrrr/GPT-Chan/releases/latest) · [素材与署名](CREDITS.md) · [Whale Chan](https://github.com/sharrrr/Whale-Chan)

## 项目缘起与致谢

我们太喜欢 [KCFindstr 的 Hagemi Pet](https://github.com/KCFindstr/hagemi-pet-agy) 了，也想在 Codex 里有一只这样的桌宠，于是做了 GPT Chan。

摸头时的回弹、贴边倚靠、看上下文吐槽、悬停信息卡和设置界面，都大量参考了 Hagemi Pet 的设计。感谢原作者开源分享！如果你也用 Antigravity，推荐去试试原作。

我们为 Codex 做了会话联动和额度卡片，也给防御龙写了一套专属台词。连续摸三下头，她连撒娇都要先叠三层甲。

> 「我注意到你正在摸我。」<br>
> 「但这不意味着我喜欢。」<br>
> 「……也不意味着你应该停。」

这是一个非官方、非营利的社区项目，欢迎免费使用。立绘和动作的作者、来源及许可见[素材与署名](CREDITS.md)。

<p align="center"><img width="172" alt="白龙娘" src="plugins/gpt-chan/runtime/assets/gpt/idle.png"> <img width="172" alt="小龙崽" src="plugins/gpt-chan/runtime/assets/gpt-onesie/idle.png"> <img width="172" alt="举盾" src="plugins/gpt-chan/runtime/assets/shield.png"> <img width="172" alt="抱尾巴" src="plugins/gpt-chan/runtime/assets/reject.png"></p>

## 给第一次安装的用户

适用于 Windows 10 / 11 x64 和 Microsoft Store 版 Codex 桌面客户端。先准备 [.NET 8 桌面运行时 x64](https://dotnet.microsoft.com/download/dotnet/8.0)、[Node.js 24 或更高版本](https://nodejs.org/) 和 [Codex CLI](https://developers.openai.com/codex/cli/)。Git 安装还需要 [Git for Windows](https://git-scm.com/download/win)。发布包自带从本仓库源码编译的未签名程序，不需要安装编译器。

1. 从 Releases 下载 `GPT-Chan-v0.1.3-windows-x64.zip`，完整解压到一个长期保留的目录。先打开 Codex 桌面版，双击 `launch.cmd` 即可试用。
2. 想随本地会话自动启动，双击 `install.cmd`。也可以在终端选择下方 Git 安装，两种方式选一种。
3. 到 Codex 的设置 → Hooks，或在 CLI 输入 `/hooks`。查看并信任 GPT Chan 的 SessionStart 命令，再开一个本地会话。此步骤需要本人操作。[官方钩子说明](https://learn.chatgpt.com/docs/hooks)
4. 桌宠右键可换装、开关吐槽、调大小或退出。出现位置异常时，再次运行 `launch.cmd` 可召回。

### Git 安装

```powershell
codex plugin marketplace add sharrrr/GPT-Chan@v0.1.3
codex plugin add gpt-chan@sharrrr-pets
```

## 怎么玩

- 按住她慢慢拖向窗口左边或右边，最多能藏住半个身子。只要有一点越过边缘，松手就会倚在那一侧。往窗口内拖就能离开。
- 快速甩向左右边缘，她会弹回来，晕乎乎地站稳。开启「减少动效」后会直接移到落点。
- 正常模式下，穿降智龙崽连点脸七次，再摸头两次。其他三套衣服各有自己的表情。
- 正常模式下连续摸头可触发 12 句循环台词。右键或按住 Ctrl 滚轮调整大小。
- 悬停查看额度快照、工作区、上下文估计和最近完整轮次。整轮均速含工具等待，缓存比例按最近一次请求的缓存输入与总输入计算。没有依据时显示横线。

### 周额度与口水龙

读到每周剩余额度 ≤ 25% 时，龙龙会临时穿上连体衣，白着眼睛发呆。这时戳脸相当于给她派活。她会从歪头、托腮、抱尾巴，一路努力到第九下，最后叉着腰宣布「我不知道。」接下来的 15 秒，继续戳脸或摸头只会轻轻回弹，不会改口，也不会延长这 15 秒。

想哄她的话，在第七或第八下改摸头，连续摸三次。降智模式有自己的摸头台词，不进入举盾或重连流程。两滴口水跟着动作慢半拍，选择「减少动效」后静止。

只使用已有的本机每周额度信息，不额外请求模型。5 小时额度不会触发变身。周额度恢复、已知重置时间到达或读数失效后，自动恢复你选的服装。形象仅作趣味提示，和实际模型能力无关。

### 新龙，别搞！

<p align="center"><img width="172" alt="口水龙待机" src="plugins/gpt-chan/runtime/assets/gpt-onesie/aba-idle.png"> <img width="172" alt="我不知道。" src="plugins/gpt-chan/runtime/assets/gpt-onesie/blank.png"> <img width="172" alt="新龙，别搞！" src="plugins/gpt-chan/runtime/assets/fresh.png"></p>

从降智模式恢复时，她会闭眼叉腰，挺起胸脯说「新龙，别搞！」前 10 下戳脸和摸头合并计数，只会回弹，拖动不计。第 11 下按正常模式从头开始。普通启动、重复的高额度读数或无重置时间的旧读数失效，都不会触发这段互动。

### 摸头彩蛋

正常模式下，普通摸头时有 1% 的概率听到「我注意到你是中国人。」再摸三下，听听防御龙怎么把话圆回来。每次间隔别超过 7 秒，戳脸会打断这段对话。说完后接着原来的 12 句循环，触发后 10 分钟内不会重复出现。

如果你不是中国人，请忽略这句玩笑。它是写好的固定台词，在本机随机触发，不会判断你的国籍或所在地，也不调用 AI。

## 安全与兼容

钩子只负责尝试启动本地窗口，不使用钩子输入。桌宠通过独立 WPF 窗口跟随可信的 Codex 应用包，不改客户端。仅对前台的唯一匹配会话，读取本机 `CODEX_HOME` 下的会话索引和新增事件。悬停时按需读取有限长度的会话尾部统计。不会将历史发言补发为吐槽。

AI 吐槽与短摘录默认关闭。启用后临时调用当前用户登录的 Codex CLI，可能消耗订阅用量或相应账户额度。默认仅提供发言事件。打开简短摘录后会向模型发送经过基本过滤的内容，过滤不能保证清除一切敏感信息。请勿在保密工作中启用。点击、摸头和看状态卡不调用生成模型。偏好和调用计数位于 `%LOCALAPPDATA%\GPTChan`。

本机开发验证过 Codex 桌面包 26.1218.6710.0、CLI 0.180.0-alpha.5.1。版本变化时按功能探测进程、UI 标记、索引字段及事件。识别不清时停止会话联动，保留可信窗口上的本地动作。找不到宿主时不显示。新版 CLI、应用包身份、权限政策或事件协议变化仍可能需要新版插件。

打开设置 → 关于可以查看当前兼容状态。完整解压后可在 PowerShell 运行 `./plugins/gpt-chan/runtime/GPTChan.exe --doctor | Out-String` 检查运行时资源，`--inspect` 查看前台窗口识别结果。

## 卸载和升级

先从桌宠右键退出。关闭或卸载插件可以阻止后续启动，已启动的独立窗口需要单独退出。双击 `uninstall.cmd`，或执行下面命令。保留本地偏好。

```powershell
codex plugin remove gpt-chan@sharrrr-pets
codex plugin marketplace remove sharrrr-pets
```

升级时退出旧版，移除旧插件与市场后安装新版本，按提示重新审查钩子。不要在同一账号同时运行其他版本的同款桌宠。

## 从源码构建

在装有 .NET 8 SDK、Node.js 24+ 的 Windows x64 上运行 `./build.ps1`，编译到插件运行目录并执行离线测试。源码在 `app/`，事件读取器在 `plugins/gpt-chan/runtime/host/`。原始软件及素材许可分别见 [LICENSE](LICENSE) 和 [CREDITS.md](CREDITS.md)。本项目为非官方社区作品。
