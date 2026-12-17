# Contra Prototype

Unity/团结引擎制作的横版跑射像素原型，包含 5 个主题关卡、主菜单/选关/暂停、Boss 战与多种敌人。

## 当前状态速览

| 项 | 现状 |
|---|---|
| 引擎 | 团结引擎 2022.3.62t17（Unity 2022.3 兼容），URP 2D + Pixel Perfect（16 PPU / 384×216 参考分辨率） |
| 内容 | 5 关：草地 / 雪地 / 沙漠 / 洞穴 / 工厂，终点旗串联；第一关末尾有 Boss，第五关末尾有直升机 Boss「钢铁旋翼」；每关 2 个固定炮台；击杀积分累计到第 5 关结算 |
| 操作 | 左摇杆移动 + 8 向瞄准；FIRE 点按开关连发（标签显示 AUTO），JUMP 跳跃；右上角暂停 |
| 平台 | Android（ARM64 / IL2CPP / OpenGLES3 / ASTC），release 包约 37.6 MB |
| 内容管线 | 编辑器批处理程序化生成：`PrototypeBuilder`（场景）+ `PixelArt`（像素美术） |

## 关卡

| 关卡 | 主题 | 特点 | 出口 |
|---|---|---|---|
| Stage01 | 草地 | 高清地面装饰（杂草/灌木/石头）；终点 Boss「丛林重炮」 | → Stage02 |
| Stage02 | 雪地 | 雪花粒子、冰台；**盾牌兵**（正面免伤，需跳射/背击） | → Stage03 |
| Stage03 | 沙漠 | 飘沙、砂岩平台；**飞行兵**（悬浮漂移、瞄准射击） | → Stage04 |
| Stage04 | 洞穴 | 暗色光照、钟乳石、水晶、矿井木质平台 | → Stage05 |
| Stage05 | 工厂 | 金属地面/警示条、管道桁架、货箱油桶；最终关，终点前直升机 Boss「钢铁旋翼」 | STAGE CLEAR |

### Boss：丛林重炮（Stage01）
- 玩家进入 x≈166 的竞技场后触发：入口封锁、顶部显示 Boss 血条与名称
- 攻击：瞄准三连点射 + 5/7 发扇形弹幕；半血进入二阶段（更快、更密）
- 死亡：爆炸、镜头震动、解除出口门禁并激活终点旗
- 盾牌兵、飞行兵的实现分别在 `Enemy.cs`（盾）与 `FlyingEnemy.cs`

### Boss：钢铁旋翼（Stage05）
- 玩家进入 x≈163 的工厂竞技场后触发：封锁入口与出口、顶部显示 Boss 血条
- 在天空中左右往返巡逻；攻击为瞄准点射、扇形弹幕和落弹，半血进入二阶段
- 死亡：爆炸、镜头震动、解除出口门禁并激活终点结算，+50 分
- 三帧旋翼动画与像素机体在 `PixelArt.HelicopterBossFrames()`，行为在 `HelicopterBoss.cs`

## 玩家与战斗

- 每条命是一整条 5 格血；默认 3 条命（HUD 显示 ×3）；血条见底消耗一条命并回满，只有切换命数时获得无敌帧；每过一关命数 +1；命数归零弹出死亡画面（重新游戏 / 返回主页）
- 4 帧跑步循环、上升/下落独立姿势、落地扬尘
- 默认武器：8 发/秒；玩家子弹使用对象池，命中敌人/ Boss /地面后回收
- 玩家子弹为外部 GIF 抽帧特效（第一种蓝色能量弹，20 帧循环）
- 敌人死亡产生碎片、受击闪红；玩家受伤有镜头震动
- 击杀敌人 +10 分、Boss +50 分；HUD 左上方显示累计分数，跨关保留，第 5 关结算页显示总分

## UI

- 主菜单：开始游戏（绿）/ 选择关卡（红）/ 退出游戏（橙），华丽金属宝石风格
- 选关：显示关卡命名与程序化风格预览图，支持左右滑动/箭头切换
- 暂停：右上角方形金属按钮；暂停面板为同风格金属边框，按钮居中
- HUD：FPS、血量条、关卡标签、Boss 血条；中文字体 Noto Sans SC

## 工程结构

```
Assets/Editor/PrototypeBuilder.cs   场景/关卡/UI/预制体批量构建
Assets/Editor/PixelArt.cs           程序化像素美术生成
Assets/Scripts/Combat/              Bullet / Enemy / EnemyBullet / Gun / Boss / FlyingEnemy / SpriteBurst
Assets/Scripts/Player/              PlayerController / CharacterAnimator
Assets/Scripts/UI/                  菜单、选关、暂停、摇杆、按钮、血条
Assets/Scripts/World/               ParallaxLayer / Snowfall
Assets/Art/Generated/               程序化生成的像素美术
Assets/Art/GroundDecor/             第一关高清地面装饰（32 PPU）
Assets/Art/UI/                      华丽按钮/暂停面板/摇杆/开火/跳跃素材
Assets/Art/BulletEffect/            玩家子弹特效序列帧
```

## 构建与调试

编辑器路径（本机）：

```
D:\应用程序下载方向\tuanjian work\安装位置\2022.3.62t17\Editor\Tuanjie.exe
```

批处理入口：

- `PrototypeBuilder.SetupBatch`：生成美术、重建全部场景与预制体
- `PrototypeBuilder.VerifyBatch`：校验各场景精灵/瓦片引用
- `PrototypeBuilder.InspectBatch` / `InspectMenuBatch` / `InspectBossBatch` / `InspectDecorBatch`：只读诊断
- `PrototypeBuilder.BuildReleaseApkBatch`：输出 `Builds/android/Prototype-release.apk`

**打包路径注意**：主工程路径含中文，Android 打包会失败。当前流程是同步到 ASCII 副本 `D:\1\unity_game_build` 再执行打包，然后把产物复制回 `Builds/android/Prototype.apk`。

**脚本导入缓存**：偶尔出现 `MonoScript class did not resolve` 或首轮 `CS0246`，`EnsureScriptClasses` 会自动重导入；通常再跑一次 SetupBatch 即可。

## 优化方向

### 已完成（本轮及近期）
- ✅ 5 个主题关卡、主菜单/选关/暂停
- ✅ 华丽 UI（主菜单按钮、暂停面板、摇杆、开火/跳跃键）
- ✅ 玩家 4 帧跑动、上升/下落姿势、落地扬尘
- ✅ 玩家子弹特效、对象池
- ✅ 第一关 Boss 战、盾牌兵、飞行兵
- ✅ 第五关直升机 Boss「钢铁旋翼」：空中左右巡逻、二阶段弹幕、击败后开启结算
- ✅ 每关固定炮台（瞄准连发、独立血条）
- ✅ 盾牌耐久：正面挡下若干发后破碎，破盾后可正常射杀
- ✅ 飞行兵血条
- ✅ 击杀积分（小兵 +10 / Boss +50）、跨关累计与最终结算
- ✅ 3 条命机制：一条命一整条血、命数 HUD、过关 +1、生命归零死亡画面
- ✅ 第一关高清地面装饰（2× 像素密度）
- ✅ 逐关敌人参数递增（射速/射程/数量）

### 高优先级
1. **音频（完全缺失）**：BGM、射击/跳跃/受击/死亡/拾取/通关 SFX、UI 点击；`AudioManager` + 音量设置
2. **其余关卡的 Boss**：Stage02~04 各设计一个主题 Boss；Stage05 已做直升机 Boss
3. **结算与重玩**：击杀数/用时/剩余血量；重玩本关 / 下一关 / 返回主页；生命数用尽整关重来
4. **武器系统 + 掉落**：散弹/激光/手雷；敌人掉武器箱与血包（新增 Pickup 脚本）
5. **更多敌人类型**：炮台（固定高射速）、跳跃兵（跳扑）、盾兵扩展到其他关卡

### 中优先级
6. **玩家动作**：趴下射击、滑铲、二段跳、空中变向；射击后座/受击/死亡帧
7. **检查点**：显式旗帜/门，替代当前"最后落脚点"重生
8. **关卡节奏**：限时/追逐段；雪地冰面低摩擦物理
9. **分数与连击**：击杀计数、倍率，为结算界面提供数据
10. **设置界面**：音量、按键大小、自动开火默认状态
11. **敌人开火预警帧**：让玩家能预判射击（当前只有子弹和音效缺失）

### 性能优化
12. **雪花/飘沙**：当前为逐 GameObject 移动（雪地 70、沙漠 40），建议改 `ParticleSystem` 或 GPU Instancing
13. **地面装饰**：每关约 100 个独立 SpriteRenderer（高清装饰更多），可做静态合批或并入 Tilemap
14. **背景大图**：`mountains.png`、`treeline.png` 等 4096 宽纹理解压前约 2 MB/张，可降 2048 或改 ASTC
15. **真机基准**：逐关跑图记录 FPS/发热，中端机目标 60 FPS、低端机 30 FPS 兜底

### 低优先级 / 远期
16. **LevelSpec 数据化**：从硬编码 C# 迁移到 ScriptableObject/JSON，便于调关卡
17. **运行时生成 / 无尽模式**：将 BuildLevel 从 EditorSceneManager 解耦
18. **CI 自动化**：ASCII 路径同步 → 批处理构建 → APK artifact；注意引擎许可
19. **生成式场景版本控制**：场景与 Generated 资源可考虑 .gitignore，仅入库生成器
20. **调试入口**：直接传送到指定关卡/敌人位置，便于真机逐项验证（当前测试需完整跑图）
21. **美术预览拆分**：`art_preview.png` 已超长，可拆成角色/瓦片与长条背景两张

## 已知事项

- 主工程路径含中文，打包必须走 ASCII 副本（见上）
- 手机左侧挖孔导致 SafeArea 内容整体右移；暂停弹窗已改到全屏 Canvas 以屏幕居中
- 第一关 Boss 头顶的原平台已移除，避免遮挡 Boss/弹道
- 插画角色方案已放弃，项目内仍有未引用的插画素材（`Assets/Art/Player`、`PlayerVisualAnimator.cs`）
- 真机 ADB 调试需要手机端授权；`adb devices` 显示 unauthorized 时需在手机上确认

*文档随迭代更新；改动较大时同步"当前状态"与"优化方向"的勾选状态。*
