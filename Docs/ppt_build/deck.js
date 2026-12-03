const PptxGenJS = require("pptxgenjs");

const pres = new PptxGenJS();
pres.layout = "LAYOUT_WIDE";
pres.author = "wjp";
pres.company = "Course Project";
pres.title = "Contra Prototype - 期末大作业";
pres.subject = "横版跑射像素原型：关卡设计、体验度量与 AI 成本";

const A = "D:/1/项目/unity_game/Docs/ppt_assets/";
const F = { cn: "Microsoft YaHei", en: "Arial", mono: "Courier New" };
const C = {
  bg: "FFFFFF",
  card: "F4F6FA",
  card2: "EBEFF5",
  line: "D5DCE6",
  text: "1A2430",
  body: "3D4A59",
  muted: "6B7787",
  gold: "B47B1F",
  red: "C93A2E",
  green: "3F9142",
  blue: "1F7FBF",
  orange: "C26E20",
  dark: "080D14",
};

// ---------- helpers ----------
function marker(slide) {
  slide.addShape(pres.ShapeType.rect, {
    x: 0.6, y: 0.43, w: 0.09, h: 0.09,
    fill: { color: C.gold }, line: { color: C.gold, width: 0 },
  });
}

function eyebrow(slide, text) {
  marker(slide);
  slide.addText(text, {
    x: 0.78, y: 0.34, w: 7.4, h: 0.28, margin: 0,
    fontFace: F.en, fontSize: 9.5, bold: true, color: C.gold,
    charSpacing: 1.6, valign: "middle",
  });
}

function title(slide, text) {
  slide.addText(text, {
    x: 0.6, y: 0.66, w: 12.1, h: 0.62, margin: 0,
    fontFace: F.cn, fontSize: 29, bold: true, color: C.text,
    valign: "middle",
  });
}

function footer(slide, n, note) {
  if (note) {
    slide.addText(note, {
      x: 0.6, y: 7.08, w: 10.9, h: 0.22, margin: 0,
      fontFace: F.cn, fontSize: 7.5, color: "8793A5", valign: "middle",
    });
  }
  slide.addText(`${String(n).padStart(2, "0")} / 11`, {
    x: 11.9, y: 7.08, w: 0.85, h: 0.22, margin: 0,
    fontFace: F.en, fontSize: 8, color: "8793A5", align: "right", valign: "middle",
  });
}

function card(slide, x, y, w, h, fill = C.card, line = C.line, radius = 0.07) {
  slide.addShape(pres.ShapeType.roundRect, {
    x, y, w, h,
    fill: { color: fill },
    line: { color: line, width: 0.75 },
    rectRadius: radius,
  });
}

function text(slide, t, x, y, w, h, opts = {}) {
  slide.addText(t, {
    x, y, w, h, margin: 0,
    fontFace: F.cn, fontSize: 11, color: C.body,
    valign: "top",
    ...opts,
  });
}

function page(n, eyebrowText, titleText, note) {
  const s = pres.addSlide();
  s.background = { color: C.bg };
  eyebrow(s, eyebrowText);
  title(s, titleText);
  footer(s, n, note);
  return s;
}

function pill(slide, label, x, y, w, fill, color, fontSize = 8.5) {
  slide.addShape(pres.ShapeType.roundRect, {
    x, y, w, h: 0.26,
    fill: { color: fill },
    line: { color: fill, width: 0 },
    rectRadius: 0.13,
  });
  slide.addText(label, {
    x, y, w, h: 0.26, margin: 0,
    fontFace: F.en, fontSize, bold: true, color,
    align: "center", valign: "middle",
  });
}

function bullet(slide, mark, color, body, x, y, w, size = 10.5, gap = 0.36) {
  slide.addText([
    { text: mark + "  ", options: { color, bold: true, fontSize: size + 0.5 } },
    { text: body, options: { color: C.body, fontSize: size } },
  ], {
    x, y, w, h: gap - 0.04, margin: 0,
    fontFace: F.cn, valign: "middle",
  });
}

// =====================================================================
// 01 — Title
// =====================================================================
{
  const s = pres.addSlide();
  s.background = { color: C.bg };

  // left copy
  s.addText("期末大作业 · GAME DESIGN & PRODUCTION", {
    x: 0.6, y: 0.62, w: 6.1, h: 0.26, margin: 0,
    fontFace: F.en, fontSize: 9, bold: true, color: C.gold, charSpacing: 1.8,
  });
  s.addText("CONTRA", {
    x: 0.6, y: 0.98, w: 6.1, h: 0.6, margin: 0,
    fontFace: F.en, fontSize: 42, bold: true, color: C.text, valign: "middle",
  });
  s.addText("PROTOTYPE", {
    x: 0.6, y: 1.5, w: 6.1, h: 0.6, margin: 0,
    fontFace: F.en, fontSize: 42, bold: true, color: C.gold, valign: "middle",
  });
  s.addText("横版跑射像素原型", {
    x: 0.6, y: 2.2, w: 5.8, h: 0.4, margin: 0,
    fontFace: F.cn, fontSize: 22, bold: true, color: C.text,
  });
  s.addText("5 个主题关卡 · Boss 战 · 触屏 8 向射击 · Android 真机可玩", {
    x: 0.6, y: 2.66, w: 5.9, h: 0.3, margin: 0,
    fontFace: F.cn, fontSize: 11.5, color: C.muted,
  });
  s.addText("选品  /  关卡设计  /  美术表达  /  体验度量  /  成本复盘  /  版本管理", {
    x: 0.6, y: 3.02, w: 5.9, h: 0.26, margin: 0,
    fontFace: F.cn, fontSize: 9.5, color: C.gold,
  });

  s.addText("本场重点", {
    x: 0.6, y: 3.78, w: 1.2, h: 0.22, margin: 0,
    fontFace: F.cn, fontSize: 8.5, bold: true, color: C.gold, charSpacing: 0.6,
  });
  s.addText("重点 1 · 关卡设计：5 关怎么递进、Boss 与新兵种", {
    x: 0.6, y: 4.08, w: 5.8, h: 0.26, margin: 0,
    fontFace: F.cn, fontSize: 10.5, color: C.body,
  });
  s.addText("重点 2 · 用户体验：埋点、量化指标与爽点", {
    x: 0.6, y: 4.44, w: 5.8, h: 0.26, margin: 0,
    fontFace: F.cn, fontSize: 10.5, color: C.body,
  });

  // stats
  const stats = [
    ["5", "主题关卡"],
    ["1", "Boss 战"],
    ["60", "帧率（真机）"],
  ];
  stats.forEach(([num, label], i) => {
    const x = 0.6 + i * 1.85;
    s.addText(num, {
      x, y: 5.52, w: 1.1, h: 0.55, margin: 0,
      fontFace: F.en, fontSize: 30, bold: true, color: C.gold, valign: "middle",
    });
    s.addText(label, {
      x: x + 0.02, y: 6.04, w: 1.45, h: 0.24, margin: 0,
      fontFace: F.cn, fontSize: 9, color: C.muted,
    });
  });
  s.addText("2026.12  ·  课程期末汇报", {
    x: 0.6, y: 6.86, w: 5.6, h: 0.22, margin: 0,
    fontFace: F.cn, fontSize: 8.5, color: "8793A5",
  });

  // right screenshot card
  card(s, 6.72, 1.08, 6.02, 2.94, C.card, C.line, 0.1);
  s.addImage({ path: A + "shot_stage1_fight.png", x: 6.84, y: 1.2, w: 5.78, h: 2.6 });
  s.addText("第一关 · 草地 / 高清地面装饰 + 终点 Boss 竞技场", {
    x: 6.84, y: 3.88, w: 5.78, h: 0.24, margin: 0,
    fontFace: F.cn, fontSize: 8.5, color: C.muted,
  });

  s.addText("五个主题世界", {
    x: 6.84, y: 4.3, w: 3.0, h: 0.24, margin: 0,
    fontFace: F.cn, fontSize: 9.5, bold: true, color: C.text,
  });
  const previewNames = ["草地", "雪地", "沙漠", "洞穴", "工厂"];
  previewNames.forEach((name, i) => {
    const x = 6.84 + i * 1.18;
    s.addImage({ path: A + `preview${i + 1}.png`, x, y: 4.62, w: 1.1, h: 0.62 });
    s.addText(name, {
      x, y: 5.26, w: 1.1, h: 0.2, margin: 0,
      fontFace: F.cn, fontSize: 7.5, color: C.muted, align: "center",
    });
  });

  s.addText("从『能跑』到『像个游戏』：一个可玩的竖切片", {
    x: 6.84, y: 5.9, w: 5.7, h: 0.4, margin: 0,
    fontFace: F.cn, fontSize: 13, bold: true, color: C.gold,
  });
  s.addNotes("开场：这是一个可玩的横版跑射竖切片。今天用六个部分讲清楚：为什么选它、5 关怎么设计、美术想传达什么、体验怎么度量、AI 花了多少钱、版本怎么管理。");
}

// =====================================================================
// 02 — Selection 1/2
// =====================================================================
{
  const s = page(2, "01 / 选品 · 为什么做这个", "选品：用一个短反馈闭环，练完整的关卡设计",
    "参考：Contra 系列的『跑射』语法；关卡、素材与实现均为原创。");

  text(s, "横版跑射的每一步都立刻给反馈：跑、跳、射、挨打。它能在有限周期里，把『关卡—操作—反馈』完整走一遍。",
    0.6, 1.55, 5.95, 0.62, { fontSize: 12.5, color: C.body, lineSpacing: 18 });

  const reasons = [
    ["1", "反馈最短", "移动、跳跃、8 向射击、受击都在 1 秒内闭环；手感问题能立刻被发现、被修正。"],
    ["2", "美术可控", "16 PPU 像素 + 程序化生成：换主题只换调色板与瓦片，精力可以留给玩法。"],
    ["3", "设计空间大", "平台、坑、掩体与兵种组合，能做出清晰的难度曲线和明确的高潮。"],
  ];
  reasons.forEach(([num, head, body], i) => {
    const y = 2.52 + i * 1.12;
    s.addShape(pres.ShapeType.ellipse, {
      x: 0.6, y: y + 0.02, w: 0.38, h: 0.38,
      fill: { color: C.gold }, line: { color: C.gold, width: 0 },
    });
    s.addText(num, {
      x: 0.6, y: y + 0.02, w: 0.38, h: 0.38, margin: 0,
      fontFace: F.en, fontSize: 12, bold: true, color: "1A1408",
      align: "center", valign: "middle",
    });
    s.addText(head, {
      x: 1.12, y: y, w: 4.9, h: 0.3, margin: 0,
      fontFace: F.cn, fontSize: 14, bold: true, color: C.text,
    });
    s.addText(body, {
      x: 1.12, y: y + 0.33, w: 5.25, h: 0.56, margin: 0,
      fontFace: F.cn, fontSize: 10, color: C.body, lineSpacing: 15,
    });
  });

  text(s, "不做复刻：目标是验证手机触屏下的瞄准与连发手感，以及它能否撑起 5 关的内容量。",
    0.6, 6.3, 6.0, 0.4, { fontSize: 9.5, color: C.muted });

  // right screenshot
  card(s, 6.72, 1.38, 6.02, 2.92, C.card, C.line, 0.1);
  s.addImage({ path: A + "shot_stage1_fight.png", x: 6.84, y: 1.5, w: 5.78, h: 2.6 });
  s.addText("第一关：明亮草地 + 高清装饰，先建立『想跑起来』的冲动", {
    x: 6.84, y: 4.12, w: 5.78, h: 0.22, margin: 0,
    fontFace: F.cn, fontSize: 8.5, color: C.muted,
  });

  card(s, 6.72, 4.55, 6.02, 1.55, "F0F3F8", "D8DFE8", 0.08);
  s.addText("验证问题", {
    x: 6.95, y: 4.7, w: 2.0, h: 0.24, margin: 0,
    fontFace: F.cn, fontSize: 9, bold: true, color: C.gold, charSpacing: 0.5,
  });
  s.addText("在手机上，左手摇杆 + 右手连发，\n能否在 30 秒内打出第一次击杀？", {
    x: 6.95, y: 5.0, w: 5.55, h: 0.9, margin: 0,
    fontFace: F.cn, fontSize: 14, bold: true, color: C.text, lineSpacing: 23,
  });
  s.addNotes("选品理由：横版跑射的反馈链路最短，适合在有限时间里做完整的关卡设计练习。三个理由：反馈、美术可控、设计空间。第一关的教学目标是让玩家 30 秒内完成第一次击杀。");
}

// =====================================================================
// 03 — Selection 2/2
// =====================================================================
{
  const s = page(3, "01 / 选品 · 范围", "范围：一个能打通、能上真机的竖切片",
    "数据：README 与 PrototypeBuilder.cs；APK 为 release 构建。");

  const stats = [
    ["5", "个主题关卡", "草地 → 雪地 → 沙漠 → 洞穴 → 工厂"],
    ["1", "场 Boss 战", "第一关末：丛林重炮 + 竞技场"],
    ["10", "个特殊敌人", "5 盾兵 + 5 飞行兵"],
    ["37.6", "MB · release APK", "ARM64 / IL2CPP / 真机 60 FPS"],
  ];
  stats.forEach(([num, unit, sub], i) => {
    const x = 0.6 + i * 3.08;
    card(s, x, 1.45, 2.94, 1.28);
    s.addText([
      { text: num, options: { fontFace: F.en, fontSize: 26, bold: true, color: C.gold } },
      { text: "  " + unit, options: { fontFace: F.cn, fontSize: 10, bold: true, color: C.text } },
    ], {
      x: x + 0.18, y: 1.58, w: 2.62, h: 0.48, margin: 0, valign: "middle",
    });
    s.addText(sub, {
      x: x + 0.18, y: 2.1, w: 2.62, h: 0.5, margin: 0,
      fontFace: F.cn, fontSize: 8, color: C.muted, lineSpacing: 11,
    });
  });

  // menu screenshot
  card(s, 0.6, 3.02, 5.62, 2.92, C.card, C.line, 0.1);
  s.addImage({ path: A + "shot_menu.png", x: 0.72, y: 3.14, w: 5.38, h: 2.42 });
  s.addText("主菜单：金属宝石按钮，统一整套 UI 的语言", {
    x: 0.72, y: 5.62, w: 5.38, h: 0.2, margin: 0,
    fontFace: F.cn, fontSize: 8, color: C.muted,
  });

  // done / not done
  s.addText("做了", {
    x: 6.55, y: 3.0, w: 2.9, h: 0.3, margin: 0,
    fontFace: F.cn, fontSize: 13, bold: true, color: C.green,
  });
  const did = [
    "完整循环：主菜单 → 5 关 → 通关",
    "触屏摇杆 + 8 向瞄准 + FIRE 连发",
    "选关 / 暂停 / 通关标签",
    "数据化关卡管线，一键重建",
  ];
  did.forEach((t, i) => bullet(s, "✓", C.green, t, 6.55, 3.42 + i * 0.4, 2.95, 9.5, 0.38));

  s.addText("刻意不做", {
    x: 9.8, y: 3.0, w: 2.9, h: 0.3, margin: 0,
    fontFace: F.cn, fontSize: 13, bold: true, color: C.red,
  });
  const notDid = [
    "音效 / BGM",
    "武器系统与掉落",
    "结算 / 存档 / 重玩",
    "其余 4 关的 Boss",
  ];
  notDid.forEach((t, i) => bullet(s, "✕", C.red, t, 9.8, 3.42 + i * 0.4, 2.9, 9.5, 0.38));

  card(s, 6.55, 5.42, 6.18, 0.9, "F0F3F8", "D8DFE8", 0.07);
  s.addText("取舍标准：先保证『完整可玩』，内容量让位于闭环质量。", {
    x: 6.78, y: 5.58, w: 5.7, h: 0.55, margin: 0,
    fontFace: F.cn, fontSize: 11, bold: true, color: C.gold, valign: "middle",
  });
  s.addNotes("范围控制：5 关、1 个 Boss、10 个特殊敌人、完整的菜单/暂停/选关，以及一个能装到手机上的 release APK。刻意不做音效、武器、结算和更多 Boss，先把闭环质量做扎实。");
}

// =====================================================================
// 04 — Level design overview (key point 1)
// =====================================================================
{
  const s = page(4, "02 / 关卡设计 · 重点 1", "5 个关卡：主题、机制、难度三条线一起走",
    "参数来源：PrototypeBuilder.cs 的 LevelSpec（Stage1–Stage5）。");

  const levels = [
    ["01", "草地", "基础跑射\n+ 终点 Boss", "30"],
    ["02", "雪地", "盾牌兵：\n正面免伤", "3E6B8C"],
    ["03", "沙漠", "飞行兵：\n空对地", "C08A4A"],
    ["04", "洞穴", "暗光 + 钟乳石\n垂直平台", "6A6FA8"],
    ["05", "工厂", "金属/管道\n综合压力", "8A6A4A"],
  ];
  levels.forEach(([num, name, gimmick, accent], i) => {
    const x = 0.6 + i * 2.47;
    card(s, x, 1.42, 2.3, 2.33);
    s.addImage({ path: A + `preview${i + 1}.png`, x: x + 0.08, y: 1.5, w: 2.14, h: 1.2 });
    s.addText(num, {
      x: x + 0.08, y: 2.84, w: 0.35, h: 0.2, margin: 0,
      fontFace: F.en, fontSize: 8, bold: true, color: C.gold,
    });
    s.addText(name, {
      x: x + 0.42, y: 2.8, w: 1.7, h: 0.28, margin: 0,
      fontFace: F.cn, fontSize: 13, bold: true, color: C.text,
    });
    s.addText(gimmick, {
      x: x + 0.08, y: 3.12, w: 2.1, h: 0.55, margin: 0,
      fontFace: F.cn, fontSize: 8.5, color: C.muted, lineSpacing: 12,
    });
  });

  // chart
  s.addChart(pres.ChartType.bar, [{
    name: "敌人数量",
    labels: ["01 草地", "02 雪地", "03 沙漠", "04 洞穴", "05 工厂"],
    values: [20, 30, 34, 35, 35],
  }], {
    x: 0.55, y: 3.95, w: 6.15, h: 2.55,
    barDir: "bar",
    barGapWidthPct: 45,
    chartColors: [C.gold],
    showLegend: false,
    showTitle: true,
    title: "地面敌人数量（不含飞行兵）",
    titleFontFace: F.cn,
    titleFontSize: 10,
    titleColor: C.muted,
    showValue: true,
    dataLabelPosition: "outEnd",
    dataLabelColor: C.text,
    dataLabelFontFace: F.en,
    dataLabelFontSize: 9,
    catAxisLabelColor: C.muted,
    catAxisLabelFontFace: F.cn,
    catAxisLabelFontSize: 8.5,
    valAxisLabelColor: C.muted,
    valAxisLabelFontSize: 7.5,
    valGridLine: { color: "D9E0E8", size: 0.5 },
    catGridLine: { style: "none" },
    valAxisMinVal: 0,
    valAxisMaxVal: 40,
    valAxisMajorUnit: 10,
  });

  // design method
  s.addText("怎么设计", {
    x: 6.95, y: 3.92, w: 3.0, h: 0.3, margin: 0,
    fontFace: F.cn, fontSize: 13, bold: true, color: C.gold,
  });
  const methods = [
    ["数据化：", "LevelSpec 描述地形、敌人与调参；5 关由同一套 Builder 生成，改参数即可重生成。"],
    ["节奏：", "每关分引入、组合、高潮三段；坑与平台控制推进和停顿。"],
    ["加压：", "地面敌人 20→35、射速 2.6→2.1s、射程 10→12，三条轴同时递增。"],
    ["变化：", "第 2 关盾兵、第 3 关飞行兵，各引入一个新动词。"],
  ];
  methods.forEach(([head, body], i) => {
    const y = 4.3 + i * 0.58;
    s.addText([
      { text: head, options: { bold: true, color: C.text, fontSize: 10 } },
      { text: body, options: { color: C.body, fontSize: 9.5 } },
    ], {
      x: 6.95, y, w: 5.7, h: 0.54, margin: 0,
      fontFace: F.cn, valign: "top", lineSpacing: 13,
    });
  });
  s.addText("Boss：60 HP，半血二阶段；玩家 5 HP / 8 发每秒。", {
    x: 6.95, y: 6.55, w: 5.7, h: 0.22, margin: 0,
    fontFace: F.cn, fontSize: 8, color: C.muted,
  });
  s.addNotes("重点 1：5 关不是 5 张换色图，而是三条线一起走。主题线：草地、雪地、沙漠、洞穴、工厂；机制线：每关一个地形主题，第 2 关盾兵、第 3 关飞行兵；难度线：敌人 20 到 35、射速 2.6 到 2.1 秒、射程 10 到 12。所有关卡由同一套 LevelSpec 生成，改参数就能重生成。");
}

// =====================================================================
// 05 — Boss & new enemies (key point 1)
// =====================================================================
{
  const s = page(5, "02 / 关卡设计 · 重点 1", "关卡的高潮：Boss 与两种新兵种",
    "机制来源：Boss.cs / Enemy.cs / FlyingEnemy.cs。");

  text(s, "Boss 与特殊兵种不是『数值怪』：它们各自改变玩家的站位、射击角度和优先级。",
    0.6, 1.4, 12.1, 0.3, { fontSize: 11, color: C.muted });

  const cards = [
    { x: 0.6, tint: "EEF5EE", tag: "STAGE 01 · BOSS", name: "丛林重炮" },
    { x: 4.72, tint: "EEF3F8", tag: "STAGE 02 · 新兵种", name: "盾牌兵" },
    { x: 8.84, tint: "F8F2EA", tag: "STAGE 03 · 新兵种", name: "飞行兵" },
  ];
  cards.forEach(c => { card(s, c.x, 1.88, 3.9, 4.42, c.tint, "2C3A4C", 0.09); });

  // boss
  s.addText(cards[0].tag, {
    x: 0.82, y: 2.02, w: 3.4, h: 0.22, margin: 0,
    fontFace: F.en, fontSize: 8, bold: true, color: C.gold, charSpacing: 0.8,
  });
  s.addImage({ path: A + "boss.png", x: 1.45, y: 2.38, w: 2.2, h: 1.55 });
  s.addText(cards[0].name, {
    x: 0.82, y: 4.1, w: 3.4, h: 0.38, margin: 0,
    fontFace: F.cn, fontSize: 17, bold: true, color: C.text,
  });
  const bossLines = [
    "进入 x≈166 封锁竞技场，Boss 血条登场",
    "瞄准三连 + 5/7 发扇形弹幕",
    "半血进入二阶段；击败后开门放行",
  ];
  bossLines.forEach((t, i) => bullet(s, "•", C.gold, t, 0.82, 4.58 + i * 0.48, 3.45, 8.8, 0.46));

  // shield
  s.addText(cards[1].tag, {
    x: 4.94, y: 2.02, w: 3.4, h: 0.22, margin: 0,
    fontFace: F.en, fontSize: 8, bold: true, color: C.gold, charSpacing: 0.8,
  });
  s.addImage({ path: A + "enemy_shield.png", x: 5.95, y: 2.3, w: 0.88, h: 1.26 });
  s.addImage({ path: A + "shield.png", x: 6.55, y: 2.38, w: 0.53, h: 0.95 });
  s.addText(cards[1].name, {
    x: 4.94, y: 4.1, w: 3.4, h: 0.38, margin: 0,
    fontFace: F.cn, fontSize: 17, bold: true, color: C.text,
  });
  const shieldLines = [
    "正面、近水平的射击被盾吸收",
    "跳射 / 背后射击才造成伤害",
    "强迫玩家改变站位与出枪时机",
  ];
  shieldLines.forEach((t, i) => bullet(s, "•", C.blue, t, 4.94, 4.58 + i * 0.48, 3.45, 8.8, 0.46));

  // flyer
  s.addText(cards[2].tag, {
    x: 9.06, y: 2.02, w: 3.4, h: 0.22, margin: 0,
    fontFace: F.en, fontSize: 8, bold: true, color: C.gold, charSpacing: 0.8,
  });
  s.addImage({ path: A + "flyer.png", x: 9.82, y: 2.25, w: 1.36, h: 1.6 });
  s.addText(cards[2].name, {
    x: 9.06, y: 4.1, w: 3.4, h: 0.38, margin: 0,
    fontFace: F.cn, fontSize: 17, bold: true, color: C.text,
  });
  const flyerLines = [
    "正弦悬浮 + 向玩家缓慢漂移",
    "瞄准射击、无视地形，只躲子弹",
    "3 HP，需要优先处理",
  ];
  flyerLines.forEach((t, i) => bullet(s, "•", C.orange, t, 9.06, 4.58 + i * 0.48, 3.45, 8.8, 0.46));

  s.addText("设计意图：新兵种 = 新动词；Boss = 把前面学到的走位与输出节奏集中考核。", {
    x: 0.6, y: 6.5, w: 12.1, h: 0.3, margin: 0,
    fontFace: F.cn, fontSize: 10.5, bold: true, color: C.gold,
  });
  s.addNotes("Boss 与兵种是关卡的高潮与变化点。Boss 用竞技场封锁、两种弹幕和半血二阶段做集中考核；盾兵要求绕后或跳射，飞行兵要求对空与走位。三者都在改变玩家『怎么打』，而不是只加血量。");
}

// =====================================================================
// 06 — Art / emotion
// =====================================================================
{
  const s = page(6, "03 / 美术 · 情感", "美术传达：街机厅里的热血与探索",
    "美术：PixelArt.cs 程序化像素 + Pillow 生成的金属宝石 UI。");

  card(s, 0.6, 1.42, 6.02, 2.9, C.card, C.line, 0.1);
  s.addImage({ path: A + "shot_stage1_fight.png", x: 0.72, y: 1.54, w: 5.78, h: 2.6 });
  s.addText("明亮草地 + 高饱和像素：先让玩家想跑起来", {
    x: 0.72, y: 4.16, w: 5.78, h: 0.2, margin: 0,
    fontFace: F.cn, fontSize: 8, color: C.muted,
  });

  // UI kit strip
  s.addText("UI 材质", {
    x: 0.6, y: 4.58, w: 1.0, h: 0.22, margin: 0,
    fontFace: F.cn, fontSize: 8.5, bold: true, color: C.gold,
  });
  s.addImage({ path: A + "menu_button_green.png", x: 0.6, y: 4.86, w: 1.9, h: 0.475 });
  s.addImage({ path: A + "button_fire_round.png", x: 2.64, y: 4.82, w: 0.62, h: 0.62 });
  s.addImage({ path: A + "button_jump_round.png", x: 3.36, y: 4.82, w: 0.62, h: 0.62 });
  s.addImage({ path: A + "menu_button_pause_square.png", x: 4.08, y: 4.82, w: 0.62, h: 0.62 });
  s.addImage({ path: A + "joystick_base.png", x: 4.84, y: 4.68, w: 1.0, h: 1.0 });
  s.addImage({ path: A + "joystick_knob.png", x: 5.13, y: 4.97, w: 0.42, h: 0.42 });
  s.addText("金属描边 + 宝石高光 + 铆钉：菜单、摇杆、按键共用一套语言", {
    x: 0.6, y: 5.78, w: 5.9, h: 0.22, margin: 0,
    fontFace: F.cn, fontSize: 8, color: C.muted,
  });

  // theme emotions
  s.addText("五套主题，一套视觉语法", {
    x: 6.95, y: 1.42, w: 5.7, h: 0.3, margin: 0,
    fontFace: F.cn, fontSize: 12.5, bold: true, color: C.text,
  });
  const themes = [
    ["草地", "明亮 / 冒险 / 生长", ["1E5B2A", "4C9C45", "7FD0FF"]],
    ["雪地", "清冷 / 紧张 / 孤绝", ["2A4A6B", "9FD8F2", "E8F4FA"]],
    ["沙漠", "荒芜 / 焦躁 / 热浪", ["8A5A2B", "D9A85C", "F2D38A"]],
    ["洞穴", "神秘 / 压迫 / 微光", ["1B2340", "3C5A78", "62C6C9"]],
    ["工厂", "冷硬 / 危险 / 机械", ["2B3138", "6B7683", "F2A33C"]],
  ];
  themes.forEach(([name, emotion, colors], i) => {
    const y = 1.95 + i * 0.86;
    colors.forEach((col, j) => {
      s.addShape(pres.ShapeType.roundRect, {
        x: 6.95 + j * 0.34, y: y + 0.06, w: 0.28, h: 0.28,
        fill: { color: col }, line: { color: "C8D2DE", width: 0.5 }, rectRadius: 0.04,
      });
    });
    s.addText(name, {
      x: 8.1, y: y, w: 1.0, h: 0.28, margin: 0,
      fontFace: F.cn, fontSize: 12, bold: true, color: C.text, valign: "middle",
    });
    s.addText(emotion, {
      x: 9.12, y: y, w: 3.6, h: 0.28, margin: 0,
      fontFace: F.cn, fontSize: 9.5, color: C.body, valign: "middle",
    });
    s.addText("0" + (i + 1), {
      x: 12.35, y: y, w: 0.35, h: 0.28, margin: 0,
      fontFace: F.en, fontSize: 8, color: "8793A5", align: "right", valign: "middle",
    });
  });

  // bottom statement
  card(s, 6.95, 6.12, 5.75, 0.62, "F0F3F8", "D8DFE8", 0.07);
  s.addText("情绪目标：第一眼想跑，第一枪想连发。", {
    x: 7.15, y: 6.24, w: 5.4, h: 0.38, margin: 0,
    fontFace: F.cn, fontSize: 10.5, bold: true, color: C.gold, valign: "middle",
  });
  s.addNotes("美术情感：街机厅的热血与探索。五个主题各有情绪关键词，但共用一套视觉语法：16 PPU 像素、金属宝石 UI、枪口火光/受击闪红/碎片/震屏等反馈。目标是第一眼想跑，第一枪想连发。");
}

// =====================================================================
// 07 — UX telemetry
// =====================================================================
{
  const s = page(7, "04 / 用户体验 · 重点 2", "埋点：先定义问题，再决定记什么",
    "埋点为设计方案；当前版本尚未接入上报，先以本地 JSONL 跑通。");

  const rows = [
    [
      { text: "事件", options: { bold: true, color: C.gold, fill: { color: "E7ECF3" }, fontSize: 8.5 } },
      { text: "关键参数", options: { bold: true, color: C.gold, fill: { color: "E7ECF3" }, fontSize: 8.5 } },
      { text: "要回答的问题", options: { bold: true, color: C.gold, fill: { color: "E7ECF3" }, fontSize: 8.5 } },
    ],
  ];
  const events = [
    ["session_start", "device, version", "谁在玩、机型与版本分布"],
    ["level_start", "level_id, hp, weapon", "从哪关开始、初始状态"],
    ["player_death", "level_id, x, y, cause", "死在哪、被什么杀死"],
    ["level_clear", "level_id, time, hp, shots, hits", "多快通关、命中率多少"],
    ["boss_fight", "attempts, time, hp_left", "Boss 是否过难或过易"],
    ["ui_click", "button, level_id", "菜单与选关是否好用"],
    ["fps_sample", "level_id, avg, min", "性能瓶颈在哪一关"],
  ];
  events.forEach(([ev, params, question], i) => {
    const fill = i % 2 === 0 ? C.card : "F7F9FC";
    rows.push([
      { text: ev, options: { fontFace: F.mono, fontSize: 8, color: C.blue, fill: { color: fill } } },
      { text: params, options: { fontFace: F.mono, fontSize: 7.8, color: C.body, fill: { color: fill } } },
      { text: question, options: { fontFace: F.cn, fontSize: 8.2, color: C.body, fill: { color: fill } } },
    ]);
  });
  s.addTable(rows, {
    x: 0.6, y: 1.48, w: 7.15, colW: [1.55, 2.7, 2.9],
    rowH: 0.52, border: { type: "solid", pt: 0.5, color: "D9E0E8" },
    margin: 0.06, valign: "middle", autoPage: false,
  });

  card(s, 0.6, 5.9, 7.15, 0.72, "F0F3F8", "D8DFE8", 0.07);
  s.addText("第一版只埋 7 个事件：先回答『卡在哪、为什么死、Boss 难不难』。", {
    x: 0.82, y: 6.03, w: 6.75, h: 0.46, margin: 0,
    fontFace: F.cn, fontSize: 10, bold: true, color: C.gold, valign: "middle",
  });

  // right principles
  s.addText("三条原则", {
    x: 8.05, y: 1.48, w: 2.0, h: 0.24, margin: 0,
    fontFace: F.cn, fontSize: 9, bold: true, color: C.gold,
  });
  const principles = ["事件少而稳", "参数可归因", "本地先跑通"];
  principles.forEach((p, i) => {
    const x = 8.05 + i * 1.55;
    pill(s, p, x, 1.8, 1.45, "E7ECF3", C.text, 8);
  });

  // funnel
  s.addText("一条最小漏斗", {
    x: 8.05, y: 2.28, w: 2.6, h: 0.26, margin: 0,
    fontFace: F.cn, fontSize: 9, bold: true, color: C.gold,
  });
  const funnel = [
    ["打开游戏", 4.45],
    ["进入关卡", 4.05],
    ["首次死亡", 3.65],
    ["通关", 3.25],
    ["进入下一关", 2.85],
  ];
  funnel.forEach(([label, w], i) => {
    const x = 8.05 + (4.45 - w) / 2;
    const y = 2.62 + i * 0.55;
    card(s, x, y, w, 0.4, i === 4 ? "E7ECF3" : C.card2, "D4DBE5", 0.06);
    s.addText(label, {
      x, y, w, h: 0.4, margin: 0,
      fontFace: F.cn, fontSize: 9, color: i === 4 ? C.gold : C.body,
      align: "center", valign: "middle",
    });
    if (i < 4) {
      s.addText("▼", {
        x: 10.17, y: y + 0.4, w: 0.2, h: 0.15, margin: 0,
        fontFace: F.en, fontSize: 6, color: "8793A5", align: "center",
      });
    }
  });

  card(s, 8.05, 5.5, 4.7, 1.25, "F0F3F8", "D8DFE8", 0.07);
  s.addText("数据流", {
    x: 8.25, y: 5.62, w: 2.0, h: 0.22, margin: 0,
    fontFace: F.cn, fontSize: 9, bold: true, color: C.gold,
  });
  s.addText("客户端 → 本地 JSONL → 分析表 / 看板", {
    x: 8.25, y: 5.9, w: 4.3, h: 0.24, margin: 0,
    fontFace: F.cn, fontSize: 10, color: C.text,
  });
  s.addText("先定事件模型，再接 Firebase / GA4。", {
    x: 8.25, y: 6.2, w: 4.3, h: 0.22, margin: 0,
    fontFace: F.cn, fontSize: 8.5, color: C.muted,
  });
  s.addNotes("重点 2 的埋点：不是把所有点击都记下来，而是先定义要回答的问题。七个事件覆盖会话、关卡、死亡、通关、Boss、UI 和性能。最小漏斗是打开游戏、进关、首次死亡、通关、下一关。当前还没接后端，建议先本地 JSONL。");
}

// =====================================================================
// 08 — UX metrics & juice
// =====================================================================
{
  const s = page(8, "04 / 用户体验 · 重点 2", "指标 × 爽点：把『好玩』拆成可验证的信号",
    "目标值为设计目标，非实测数据；接入埋点后回填真实值。");

  const metrics = [
    ["关卡完成率", "≥ 70%", "通关人数 / 开始人数"],
    ["平均通关时长", "60–90s", "level_start → clear"],
    ["死亡原因分布", "坑 / 子弹 / Boss", "player_death.cause"],
    ["命中率", "≥ 35%", "hits / shots"],
    ["Boss 尝试次数", "≤ 3 次", "boss_fight.attempts"],
    ["帧率", "≥ 60 FPS", "fps_sample.avg（中端机）"],
  ];
  metrics.forEach(([name, target, def], i) => {
    const col = i % 2;
    const row = Math.floor(i / 2);
    const x = 0.6 + col * 2.92;
    const y = 1.48 + row * 1.68;
    card(s, x, y, 2.77, 1.55);
    s.addText(name, {
      x: x + 0.16, y: y + 0.14, w: 2.0, h: 0.24, margin: 0,
      fontFace: F.cn, fontSize: 10, bold: true, color: C.text,
    });
    pill(s, "目标", x + 2.14, y + 0.13, 0.48, "F8EFD8", C.gold, 6.5);
    s.addText(target, {
      x: x + 0.16, y: y + 0.45, w: 2.45, h: 0.42, margin: 0,
      fontFace: F.en, fontSize: 20, bold: true, color: C.gold, valign: "middle",
    });
    s.addText(def, {
      x: x + 0.16, y: y + 1.02, w: 2.46, h: 0.4, margin: 0,
      fontFace: F.cn, fontSize: 7.8, color: C.muted, lineSpacing: 10,
    });
  });

  s.addText("爽点 → 可观测信号", {
    x: 6.7, y: 1.48, w: 4.5, h: 0.3, margin: 0,
    fontFace: F.cn, fontSize: 13, bold: true, color: C.gold,
  });
  const juice = [
    ["连发压枪", "射击次数 / 命中率 / 击杀数"],
    ["枪口火光 + 受击闪红 + 碎片", "击杀反馈时长、死亡分布"],
    ["镜头震动 + 击退", "受击可感知度（主观 + 死亡回放）"],
    ["Boss 血条 + 击败开门", "Boss 尝试次数 / 通关率"],
    ["FIRE / AUTO 切换", "新手 30 秒内首次击杀率"],
  ];
  juice.forEach(([head, body], i) => {
    const y = 1.92 + i * 0.74;
    s.addShape(pres.ShapeType.ellipse, {
      x: 6.72, y: y + 0.06, w: 0.12, h: 0.12,
      fill: { color: C.gold }, line: { color: C.gold, width: 0 },
    });
    s.addText(head, {
      x: 6.98, y, w: 2.55, h: 0.3, margin: 0,
      fontFace: F.cn, fontSize: 10.5, bold: true, color: C.text,
    });
    s.addText("→  " + body, {
      x: 9.55, y, w: 3.2, h: 0.3, margin: 0,
      fontFace: F.cn, fontSize: 8.8, color: C.body,
    });
    s.addText("0" + (i + 1), {
      x: 12.4, y, w: 0.3, h: 0.3, margin: 0,
      fontFace: F.en, fontSize: 7.5, color: "8793A5", align: "right",
    });
  });

  card(s, 6.7, 5.92, 6.0, 0.8, "F0F3F8", "D8DFE8", 0.07);
  s.addText("指标不是 KPI 堆砌：每个爽点至少对应一个能证伪它的信号。", {
    x: 6.9, y: 6.06, w: 5.6, h: 0.52, margin: 0,
    fontFace: F.cn, fontSize: 10.5, bold: true, color: C.gold, valign: "middle",
  });
  s.addNotes("指标与爽点：完成率、时长、死亡分布、命中率、Boss 尝试、帧率，这六个指标能覆盖『难不难、爽不爽、卡在哪』。每个爽点都要有对应信号：连发看命中率，反馈看死亡分布，Boss 看尝试次数。目标值先写在这里，接入埋点后回填。");
}

// =====================================================================
// 09 — AI & token cost
// =====================================================================
{
  const s = page(9, "05 / 成本 · AI", "AI 协作账本：2.56M 输出 token，约 ¥154",
    "数据来源：本项目 Claude Code 会话 JSONL；费用按公开单价估算，实际以平台账单为准。");

  const stats = [
    ["2.56M", "输出 token", "1,532 轮助手回复"],
    ["713M", "输入 token", "99.7% 命中缓存"],
    ["¥154", "估算总成本", "代码 + 调试 + 文档"],
    ["¥0", "美术 API 成本", "Pillow 程序化生成"],
  ];
  stats.forEach(([num, label, sub], i) => {
    const col = i % 2;
    const row = Math.floor(i / 2);
    const x = 0.6 + col * 3.12;
    const y = 1.46 + row * 1.72;
    card(s, x, y, 2.96, 1.58);
    s.addText(num, {
      x: x + 0.18, y: y + 0.16, w: 2.6, h: 0.48, margin: 0,
      fontFace: F.en, fontSize: 25, bold: true, color: i === 2 ? C.gold : C.text, valign: "middle",
    });
    s.addText(label, {
      x: x + 0.18, y: y + 0.67, w: 2.5, h: 0.22, margin: 0,
      fontFace: F.cn, fontSize: 9.5, bold: true, color: C.body,
    });
    s.addText(sub, {
      x: x + 0.18, y: y + 0.95, w: 2.55, h: 0.38, margin: 0,
      fontFace: F.cn, fontSize: 7.8, color: C.muted, lineSpacing: 10,
    });
  });

  // terminal mock
  s.addShape(pres.ShapeType.roundRect, {
    x: 0.6, y: 5.02, w: 5.95, h: 1.62,
    fill: { color: C.dark }, line: { color: "D9E0E8", width: 0.75 }, rectRadius: 0.07,
  });
  ["E5483C", "E8B33F", "57B65A"].forEach((col, i) => {
    s.addShape(pres.ShapeType.ellipse, {
      x: 0.78 + i * 0.18, y: 5.14, w: 0.09, h: 0.09,
      fill: { color: col }, line: { color: col, width: 0 },
    });
  });
  s.addText("claude code · batch build", {
    x: 1.4, y: 5.08, w: 3.0, h: 0.2, margin: 0,
    fontFace: F.mono, fontSize: 7, color: "9AA8BB",
  });
  s.addText([
    { text: "> PrototypeBuilder.SetupBatch", options: { color: "5FB8EA", breakLine: true } },
    { text: "[OK] 5 scenes rebuilt · art regenerated", options: { color: "6FD07A", breakLine: true } },
    { text: "> PrototypeBuilder.BuildReleaseApkBatch", options: { color: "5FB8EA", breakLine: true } },
    { text: "[OK] Prototype-release.apk · 37.6 MB", options: { color: "6FD07A" } },
  ], {
    x: 0.8, y: 5.34, w: 5.6, h: 1.15, margin: 0,
    fontFace: F.mono, fontSize: 7.8, color: "C9D4E1", lineSpacing: 13,
  });
  s.addText("5 scenes · 1 APK · 0 missing scripts", {
    x: 0.8, y: 6.4, w: 5.5, h: 0.18, margin: 0,
    fontFace: F.mono, fontSize: 6.8, color: "8793A5",
  });

  // right: who + cost
  card(s, 6.9, 1.46, 5.83, 1.72);
  s.addText("谁在干活", {
    x: 7.1, y: 1.58, w: 2.0, h: 0.24, margin: 0,
    fontFace: F.cn, fontSize: 9, bold: true, color: C.gold,
  });
  s.addText("Claude Code（Agent 工具链）", {
    x: 7.1, y: 1.86, w: 5.4, h: 0.28, margin: 0,
    fontFace: F.cn, fontSize: 11.5, bold: true, color: C.text,
  });
  s.addText("deepseek-v4-flash ≈1,500 轮  ·  v4-pro 36 轮", {
    x: 7.1, y: 2.16, w: 5.4, h: 0.22, margin: 0,
    fontFace: F.cn, fontSize: 8.5, color: C.body,
  });
  s.addText("代码生成 / 重构 / 批处理构建 / 真机排障 / 文档", {
    x: 7.1, y: 2.46, w: 5.4, h: 0.22, margin: 0,
    fontFace: F.cn, fontSize: 8.5, color: C.muted,
  });
  s.addText("玩法取舍、关卡节奏与验收由作者完成", {
    x: 7.1, y: 2.74, w: 5.4, h: 0.22, margin: 0,
    fontFace: F.cn, fontSize: 8.5, color: C.gold,
  });

  const costRows = [
    [
      { text: "项目", options: { bold: true, color: C.gold, fill: { color: "E7ECF3" }, fontSize: 8 } },
      { text: "用量", options: { bold: true, color: C.gold, fill: { color: "E7ECF3" }, fontSize: 8 } },
      { text: "估算", options: { bold: true, color: C.gold, fill: { color: "E7ECF3" }, fontSize: 8 } },
    ],
    ["输入（非缓存）", "1.95M", "¥4"],
    ["缓存读取", "711M", "¥142"],
    ["输出", "2.56M", "¥8"],
    ["美术生成", "—", "¥0"],
    ["合计", "—", "≈ ¥154"],
  ].map((row, i) => row.map(cell => {
    if (typeof cell !== "string") return cell;
    return {
      text: cell,
      options: {
        fontFace: F.cn, fontSize: 8.5,
        color: i === 5 ? C.gold : C.body,
        bold: i === 5,
        fill: { color: i % 2 === 0 ? C.card : "F7F9FC" },
      },
    };
  }));
  s.addTable(costRows, {
    x: 6.9, y: 3.4, w: 5.83, colW: [2.3, 1.55, 1.98],
    rowH: 0.38, border: { type: "solid", pt: 0.5, color: "D9E0E8" },
    margin: 0.05, valign: "middle", autoPage: false,
  });
  s.addText("单价假设：输入 ¥2 / 缓存 ¥0.2 / 输出 ¥3（每百万 token）。", {
    x: 6.9, y: 5.78, w: 5.7, h: 0.2, margin: 0,
    fontFace: F.cn, fontSize: 7.5, color: C.muted,
  });
  s.addText("美术 ¥0：无付费图像模型；UI/像素/预览均由本地 Python + Pillow 生成。", {
    x: 6.9, y: 6.02, w: 5.7, h: 0.34, margin: 0,
    fontFace: F.cn, fontSize: 7.5, color: C.muted, lineSpacing: 10,
  });
  s.addNotes("成本：两个会话合计 1,532 轮、2.56M 输出 token、713M 输入 token，其中 99.7% 是缓存读取。按输入 2 元、缓存 0.2 元、输出 3 元每百万 token 估算，约 154 元。美术没有调用付费图像 API，全部是本地 Pillow 程序化生成，所以美术 API 成本是 0。");
}

// =====================================================================
// 10 — Version management
// =====================================================================
{
  const s = page(10, "06 / 版本管理", "版本管理：main 可玩，branch1 迭代，PR 合并",
    "数据来源：git log；仓库 github.com/horizon338/unity_game。");

  // branch pill
  pill(s, "branch1 → PR #1/#2 → main", 1.98, 1.86, 2.95, "F8EFD8", C.gold, 8);
  s.addShape(pres.ShapeType.rect, {
    x: 3.445, y: 2.12, w: 0.02, h: 0.54,
    fill: { color: "D9C48C" }, line: { color: "D9C48C", width: 0 },
  });

  // timeline
  s.addShape(pres.ShapeType.rect, {
    x: 0.9, y: 3.42, w: 6.35, h: 0.02,
    fill: { color: "D4DBE5" }, line: { color: "D4DBE5", width: 0 },
  });
  const nodes = [
    ["第一次提交", "基础框架", 1.0],
    ["内容扩展", "雪地 / 沙漠 / 洞穴", 2.23],
    ["branch1", "射击 + 子弹", 3.46],
    ["UI 迭代", "主页 / 暂停 / 按钮", 4.69],
    ["Boss / 兵种", "盾兵 + 飞行兵", 5.92],
    ["README", "文档收尾", 7.15],
  ];
  nodes.forEach(([head, sub, x], i) => {
    s.addShape(pres.ShapeType.ellipse, {
      x: x - 0.09, y: 3.34, w: 0.18, h: 0.18,
      fill: { color: i === 2 ? C.gold : C.bg }, line: { color: C.gold, width: 1.2 },
    });
    s.addText(head, {
      x: x - 0.62, y: 2.72, w: 1.24, h: 0.28, margin: 0,
      fontFace: F.cn, fontSize: 9.5, bold: true, color: i === 2 ? C.gold : C.text,
      align: "center",
    });
    s.addText(sub, {
      x: x - 0.62, y: 3.72, w: 1.24, h: 0.44, margin: 0,
      fontFace: F.cn, fontSize: 7.5, color: C.muted, align: "center", lineSpacing: 9,
    });
  });

  s.addText("版本节奏", {
    x: 0.6, y: 4.34, w: 2.2, h: 0.28, margin: 0,
    fontFace: F.cn, fontSize: 12.5, bold: true, color: C.gold,
  });
  const practices = [
    "main 保持可玩；功能在 branch1 开发，PR 审核后合并（#1 射击、#2 子弹）。",
    "每次可玩版本提交一次，中文 commit 说明改动；关键节点打 tag『版本』。",
    "生成式资产可重建；打包走 ASCII 镜像，APK 回到 Builds/android。",
  ];
  practices.forEach((t, i) => bullet(s, "•", C.gold, t, 0.6, 4.72 + i * 0.62, 7.35, 9.5, 0.58));

  // repo card
  card(s, 8.45, 1.46, 4.28, 1.98, "ECF1F7", "D4DBE5", 0.08);
  s.addText("GITHUB", {
    x: 8.65, y: 1.58, w: 2.0, h: 0.22, margin: 0,
    fontFace: F.en, fontSize: 8, bold: true, color: C.gold, charSpacing: 1.2,
  });
  s.addText("horizon338 / unity_game", {
    x: 8.65, y: 1.84, w: 3.9, h: 0.28, margin: 0,
    fontFace: F.en, fontSize: 11.5, bold: true, color: C.text,
  });
  s.addText("github.com/horizon338/unity_game", {
    x: 8.65, y: 2.14, w: 3.9, h: 0.22, margin: 0,
    fontFace: F.en, fontSize: 7.5, color: C.muted,
  });
  pill(s, "main", 8.65, 2.5, 0.62, "E7ECF3", C.text, 7.5);
  pill(s, "branch1", 9.34, 2.5, 0.85, "E7ECF3", C.gold, 7.5);
  s.addText("24 commits  ·  2 PR  ·  1 tag", {
    x: 10.3, y: 2.5, w: 2.2, h: 0.26, margin: 0,
    fontFace: F.cn, fontSize: 7.8, color: C.muted,
  });
  s.addText("远程：origin → GitHub", {
    x: 8.65, y: 2.92, w: 3.8, h: 0.22, margin: 0,
    fontFace: F.cn, fontSize: 8, color: C.body,
  });

  // PR card
  card(s, 8.45, 3.62, 4.28, 1.72, C.card, C.line, 0.08);
  s.addText("拉取请求", {
    x: 8.65, y: 3.74, w: 2.0, h: 0.24, margin: 0,
    fontFace: F.cn, fontSize: 9, bold: true, color: C.gold,
  });
  const prs = [
    ["#1", "射击逻辑", "优化射击原理"],
    ["#2", "子弹效果", "优化子弹效果"],
  ];
  prs.forEach(([num, label, commit], i) => {
    const y = 4.06 + i * 0.56;
    s.addText(num, {
      x: 8.65, y, w: 0.4, h: 0.24, margin: 0,
      fontFace: F.en, fontSize: 9, bold: true, color: C.blue,
    });
    s.addText(label + " · " + commit, {
      x: 9.05, y, w: 2.55, h: 0.24, margin: 0,
      fontFace: F.cn, fontSize: 8.5, color: C.body,
    });
    pill(s, "MERGED", 11.68, y - 0.01, 0.82, "E3F2E5", C.green, 6.5);
  });

  card(s, 8.45, 5.5, 4.28, 1.2, "F0F3F8", "D8DFE8", 0.07);
  s.addText("托管选择", {
    x: 8.65, y: 5.62, w: 2.0, h: 0.22, margin: 0,
    fontFace: F.cn, fontSize: 9, bold: true, color: C.gold,
  });
  s.addText("当前托管在 GitHub；如需国内访问，可增加 Gitee 镜像（未启用）。", {
    x: 8.65, y: 5.9, w: 3.88, h: 0.6, margin: 0,
    fontFace: F.cn, fontSize: 8.2, color: C.body, lineSpacing: 11,
  });
  s.addNotes("版本管理：main 始终保持可玩，功能在 branch1 开发，两次 PR 合并（#1 射击、#2 子弹），关键节点打 tag。24 次提交、2 个 PR。生成式资产可以通过生成器重建，打包走 ASCII 镜像。当前托管在 GitHub，Gitee 镜像未启用。");
}

// =====================================================================
// 11 — Summary
// =====================================================================
{
  const s = page(11, "07 / 总结", "现在做到哪，下一步做什么",
    "仓库：github.com/horizon338/unity_game  ·  APK：Builds/android/Prototype.apk");

  s.addText("已交付", {
    x: 0.6, y: 1.55, w: 2.5, h: 0.3, margin: 0,
    fontFace: F.cn, fontSize: 13, bold: true, color: C.gold,
  });
  const delivered = [
    ["5", "主题关卡"],
    ["1", "Boss + 10 特殊敌人"],
    ["1", "完整菜单 / 选关 / 暂停"],
    ["37.6 MB", "release APK"],
  ];
  delivered.forEach(([num, label], i) => {
    const y = 1.98 + i * 0.82;
    s.addText(num, {
      x: 0.6, y, w: 3.6, h: 0.36, margin: 0,
      fontFace: F.en, fontSize: 18, bold: true, color: C.text, valign: "middle",
    });
    s.addText(label, {
      x: 0.6, y: y + 0.31, w: 3.6, h: 0.26, margin: 0,
      fontFace: F.cn, fontSize: 9, color: C.muted, valign: "middle",
    });
  });

  s.addText("三条结论", {
    x: 4.9, y: 1.55, w: 2.5, h: 0.3, margin: 0,
    fontFace: F.cn, fontSize: 13, bold: true, color: C.gold,
  });
  const conclusions = [
    ["关卡设计", "数据化管线 + 三轴加压，比手工摆 5 关更稳。"],
    ["爽点", "来自反馈密度：火光、闪红、碎片、震屏。"],
    ["成本", "缓存命中 + 程序化美术，把总成本压到约 ¥154。"],
  ];
  conclusions.forEach(([head, body], i) => {
    const y = 2.0 + i * 0.95;
    s.addText(head, {
      x: 4.9, y, w: 3.5, h: 0.26, margin: 0,
      fontFace: F.cn, fontSize: 10.5, bold: true, color: C.text,
    });
    s.addText(body, {
      x: 4.9, y: y + 0.28, w: 3.55, h: 0.46, margin: 0,
      fontFace: F.cn, fontSize: 8.5, color: C.body, lineSpacing: 11,
    });
  });

  s.addText("下一步", {
    x: 9.05, y: 1.55, w: 2.5, h: 0.3, margin: 0,
    fontFace: F.cn, fontSize: 13, bold: true, color: C.gold,
  });
  const next = [
    ["P0", "音效与受击反馈"],
    ["P0", "结算 + 埋点上报"],
    ["P1", "武器与掉落"],
    ["P1", "其余 4 关 Boss"],
    ["P2", "性能与 CI"],
  ];
  next.forEach(([p, label], i) => {
    const y = 1.98 + i * 0.6;
    pill(s, p, 9.05, y, 0.42, p === "P0" ? "F9E5E4" : p === "P1" ? "F8EFD8" : "E7ECF3",
      p === "P0" ? "C93A2E" : p === "P1" ? C.gold : C.muted, 6.5);
    s.addText(label, {
      x: 9.58, y, w: 3.1, h: 0.26, margin: 0,
      fontFace: F.cn, fontSize: 9, color: C.body, valign: "middle",
    });
  });

  // bottom strip
  const stripY = 5.55;
  for (let i = 0; i < 5; i++) {
    s.addImage({ path: A + `preview${i + 1}.png`, x: 0.6 + i * 1.18, y: stripY, w: 1.08, h: 0.607 });
  }
  s.addText("谢谢，欢迎试玩", {
    x: 7.05, y: 5.55, w: 3.6, h: 0.5, margin: 0,
    fontFace: F.cn, fontSize: 20, bold: true, color: C.gold, valign: "middle",
  });
  s.addText("CONTRA PROTOTYPE  ·  2026.12", {
    x: 7.05, y: 6.1, w: 3.8, h: 0.24, margin: 0,
    fontFace: F.en, fontSize: 8, color: C.muted,
  });
  s.addText("github.com/horizon338/unity_game", {
    x: 10.55, y: 5.68, w: 2.2, h: 0.24, margin: 0,
    fontFace: F.en, fontSize: 7.5, color: C.muted, align: "right",
  });
  s.addNotes("收尾：已经交付 5 关、Boss、10 个特殊敌人、完整 UI 流程和真机 APK。三条结论：关卡设计要靠数据化管线；爽点来自反馈密度；成本靠缓存和程序化美术。下一步优先做音效、结算与埋点，然后是武器和更多 Boss。");
}

// ---------- write ----------
pres.writeFile({ fileName: "D:/1/项目/unity_game/Docs/Contra_Prototype_期末汇报.pptx" })
  .then(f => console.log("WROTE", f))
  .catch(e => { console.error(e); process.exit(1); });
