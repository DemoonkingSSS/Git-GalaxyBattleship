# Git-GalaxyBattleship

![release](https://img.shields.io/github/v/release/DemoonkingSSS/Git-GalaxyBattleship?color=orange)
![commits](https://img.shields.io/github/commit-activity/m/DemoonkingSSS/Git-GalaxyBattleship)
![unity](https://img.shields.io/badge/Unity-2022.3.62f3c1-black)
![platform](https://img.shields.io/badge/platform-Windows-blue)

俯视角 2D 动作小游戏：骑士在封闭房间里翻滚、射击，躲开史莱姆，把金币捡干净。

> **游戏工程在 `UnityProject/` 子目录。** 根目录的 `111`、`3434.txt`、`9178.txt`、`haha` 是仓库早期留下的文件，与游戏无关，忽略即可。

---

## 下载即玩（不装 Unity）

进 [Releases](../../releases/latest) 下载 `KnightAndSlimes-win64.zip`（约 28 MB），**解压整个文件夹**后运行 `KnightAndSlimes.exe`。

⚠️ 只拷贝 exe 单个文件打不开，程序依赖同目录的 `KnightAndSlimes_Data` 和 `UnityPlayer.dll`。

## 操作

| 按键 | 功能 |
|---|---|
| `W` `A` `S` `D` | 移动 |
| `Shift` | 翻滚（带无敌帧与冷却） |
| 鼠标左键 | 射击，子弹朝准星方向飞出 |
| `Esc` | 暂停（含音量调节） |
| 长按 `R` | 重开本局，需按住两秒防误触 |
| `T` | 调试键，自己扣一点血 |

## 玩法规则

- 房间里散布着史莱姆和金币，史莱姆会追你并在近距离冲刺撞击
- **打光史莱姆不会结束游戏**，房间清空后你可以继续活动
- **只有把金币全部捡完才算通关**，此时弹出胜利面板
- 被史莱姆撞到会扣血，血量归零弹死亡面板

右上角「剩余史莱姆」只是计数，不是通关条件。

## 开发环境

**Unity 2022.3.62f3c1（中国版）**，Windows 10/11。

版本号必须一致。中国版与官方版混用，Unity Hub 会提示升级，可能引发包解析问题。

```
Unity Hub → Add → 选 UnityProject/ 文件夹
打开 Assets/Scenes/Intro.unity → 点 Play
```

**第一次打开会导入几分钟**，因为 `Library/` 不进仓库、需要本地重建，不是卡死。

编辑器里按 Play 会自动从 `Intro` 场景开始（`PlayFromIntro` 脚本负责），不管当前打开的是哪个场景。想直接测某个场景，用菜单 `Tools / 运行起始场景 清除`。

## 目录结构

```
UnityProject/
├── Assets/
│   ├── Scenes/       Intro（开始菜单）/ MainScene（主游戏）/ Exercise（练习场景）
│   ├── Script/
│   │   ├── PlayerController.cs        玩家移动、翻滚、射击、受伤
│   │   ├── Item/                      史莱姆 AI、子弹、金币
│   │   ├── GameEvent/                 事件系统、生成器、流程控制、音量
│   │   └── UI/                        金币计数、运行时 UI 构建、镜头震动等
│   ├── Editor/                        场景/地图/UI 生成器，场景自检
│   ├── Animation/                     动画片段与状态机
│   ├── Sprite/  Audio/  Prefabs/       素材与预制体
├── Packages/
└── ProjectSettings/
```

## 协作规矩（重要）

1. **`Library/` 和 `Temp/` 绝对不要提交。** 已在 `.gitignore` 排除，别手动加回来。提交一次会让仓库从 2 MB 涨到几 GB。
2. **`.meta` 文件必须提交。** Unity 靠它认资源引用，漏一个就是一片粉色丢失贴图。
3. **场景文件禁止多人同时改。** `.unity` 和 `.prefab` 本质是 YAML，两人同时改同一个场景，git 冲突几乎解不干净。开工前说清谁负责哪个场景。

## 分工表

| 模块 | 负责人 | 备注 |
|---|---|---|
| 场景与关卡 | 待定 | MainScene 由谁独占修改 |
| 玩家与战斗 | 待定 | PlayerController、子弹 |
| 敌人 AI | 待定 | MonsterTrack、生成器 |
| UI 与流程 | 待定 | 面板、计分、音效 |
| 美术与音效 | 待定 | 精灵图、音效替换 |

## 变更记录

### v0.1.1 — 2026-12-02

- **胜利条件改为只认金币**：`WinManager` 新增 `victoryGroupName`，史莱姆清零不再触发胜利
- **子弹放大**：视觉由 0.16 格放大到 0.51 格，碰撞箱同步调整
- **编辑器按 Play 从 Intro 开始**：新增 `PlayFromIntro`，与打包版行为一致
- **玩家碰撞箱收紧**：胶囊由 0.62×1.15 改为 0.5×0.88，一格宽的缝道可以通过

### v0.1.0 — 2026-11-27

- 首个可玩版本：玩家、史莱姆、金币、子弹、四套界面、音效

## 已知问题

| 现象 | 原因与处理 |
|---|---|
| Unity Hub 一直转圈打不开工程 | Hub 登录态过期。绕过 Hub，直接启动 `Unity.exe`，编辑器里 File → Open Project |
| clone / push 超时 | 访问 github.com 需代理；代理不稳时重跑两三次即可 |
| 地图看起来是纯色方块 | 瓦片是程序生成的 16×16 素色砖，原始素材图里没有可平铺的独立地砖 |
| 游戏全屏后切不出来 | 默认 1280×720 窗口化；若被改成全屏，按 Alt+Enter 或 Alt+F4 |

有 bug 或建议，直接在本仓库提 issue，写清复现步骤。
