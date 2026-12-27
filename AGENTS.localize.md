# AGENTS.localize.md

本次任务为本地化任务。

规范：

1. 远端操作让人类用户进行，你没有 SSH 密钥。
2. 你可以从 http://localhost:9931 的 llama-server 调用本地模型，翻译推荐 Index-Translate-2B.Q4_K_M 或 Index-Nailong-9B.Q4_K_M。
3. 保持对原版的兼容性。
4. 用户可能想要把本地化成果作为 PR 推给上游，请平衡修改量。

## 结构

### 1. 任务目标

将 `Jsplice/yoga-panel`（C# / .NET Framework 4.8，WinForms + CLI）从德语本地化为：

- **英语**：中性资源（Neutral Resource），所有缺失翻译的回退目标。
- **简体中文**：`zh-Hans`。
- **德语**：保留为可选界面语言（`de`）与 CLI 命令别名；不要求翻译新增内容。

界面与 CLI 输出均本地化；CLI 命令名英文化，德语命令通过 alias 保持兼容。

### 2. 工作区与分支

- 仓库根：`./yoga-panel/`
- 新建分支：`localize/en-zh`
- 翻译草稿与缓存：`./.localize/`（不提交）
- 每次改动后运行 `build.cmd` 验证编译通过。

### 3. 语言判定规则

优先级：`YOGA_LANG` 环境变量 > 系统 UI 语言 > 英语。

- 支持值：`en`、`zh-Hans`、`de`
- 其他值一律回退 `en`。
- **界面**跟随判定结果；**CLI 默认始终输出英语**（避免脚本解析不稳定），仅当 `YOGA_LANG` 显式设置时跟随。
- 实现：在 `Main()` 与 `MainForm` 启动时设置 `Thread.CurrentThread.CurrentUICulture` 与 `CurrentCulture`；CLI 路径在 `Run()` 前显式 `if (env 未设置) ci = en`。

### 3.1 文档语言规则

- README 与 gh-page 均以**英语为根/默认**，与代码资源一致。
- 中文与德语版本以文件名后缀或语言子目录存放，不覆盖英语原文。
- **图片除外**：图片不翻译、不复制到语言子目录、不改引用路径；图片内的文字本次不处理。

### 4. 资源文件结构

```
src/
  Resources/
    Strings.resx           ← 中性资源 = 英语（fallback）
    Strings.zh-Hans.resx   ← 简体中文
    Strings.de.resx        ← 德语原文（可选保留，便于 `YOGA_LANG=de` 回退到原版）
```

键命名：`Area_Key`，`Area` 取 `CLI`、`UI`、`Tray`、`Dialog`、`Error`。

- 所有键必须在中性 `Strings.resx` 中存在，且值为英语。
- `zh-Hans` 缺失的键由 .NET `ResourceManager` 自动回退到中性资源（英语），无需额外代码。
- 代码中统一通过 `L.Get("Key")` 读取（封装 `Strings.ResourceManager.GetString`）。
- `build.cmd` 需确认 `/resource:` 参数包含 `.resx`，并为 `zh-Hans` 生成卫星程序集。

### 5. CLI 命令映射

英语为规范命令名；德语保留为 `case` 别名，行为与原版一致。

| 英语规范命令                    | 德语别名（保留）     | 功能             |
| ------------------------------- | -------------------- | ---------------- |
| `status` / `s`                  | —                    | 总览             |
| `live` / `watch` / `w`          | —                    | 实时监控         |
| `top`                           | —                    | 进程排行         |
| `apps`/`energy`                 | `energie`            | 应用能耗         |
| `battery` / `bat`               | `akku`               | 电池信息         |
| `mode` / `m`                    | `modus`              | 性能模式         |
| `winmode`                       | `winmodus`           | Windows 电源模式 |
| `charge` / `c`                  | `laden`              | 充电模式         |
| `boost`                         | —                    | CPU 加速         |
| `cpumax`                        | —                    | CPU 最大百分比   |
| `plan`                          | —                    | 电源计划         |
| `touch`                         | —                    | 触摸屏           |
| `pen`                           | `stift`              | 触控笔           |
| `touchpad` / `tp`               | —                    | 触控板           |
| `fnlock` / `fn`                 | —                    | Fn 锁定          |
| `usb`                           | —                    | USB 充电         |
| `keyboard` / `kbd` / `light`    | `tastatur` / `licht` | 键盘背光         |
| `hz`                            | —                    | 刷新率           |
| `brightness`                    | `hell`               | 亮度             |
| `help` / `-h` / `--help` / `/?` | `hilfe`              | 帮助             |

规则：

- `Run()` 中每个命令的 `case` 同时匹配英语与德语别名，逻辑不变。
- 未知命令提示与 `Help()` 内容以英语呈现，末尾附注"德语别名仍可用"。
- 不删除任何原有德语 `case`，不改变退出码。


### 6. 文档本地化

#### 6.1 README.md

文件布局：

```
README.md             ← 英语（主，GitHub 默认渲染）
README.zh-Hans.md     ← 简体中文
README.de.md          ← 德语原文（可选保留，便于对照）
```

规则：

- 每个文件顶部第一行放语言切换器：`[English](README.md) | [简体中文](README.zh-Hans.md) | [Deutsch](README.de.md)`。
- 原德语内容迁入 `README.de.md`；`README.md` 为英语重写（非逐词机翻，术语与代码资源一致）。
- `README.zh-Hans.md` 用本地模型翻译，术语表与第 6 节（代码字符串）共享同一份术语映射。
- **图片**：所有 `![...](assets/...)` 引用保持原路径不变，不复制图片到语言版本；若原 README 用相对路径引用图片，语言文件与 `README.md` 同目录，路径天然有效。
- **CLI 命令表**：英语 README 以英语命令为主 + Alias 列；中文 README 同结构但表头与说明为中英对照（命令名保持英语，不翻译命令）。
- **链接**：指向仓库内其他文档的链接，按语言版本指向对应文件；指向外部资源的链接不变。

#### 6.2 docs/（gh-page）

先探测技术栈，再选方案。探测步骤：

```bash
ls docs/
# 有 _config.yml            → Jekyll（情况 A）
# 有 package.json 且含 vite/docusaurus/vitepress → 框架自带 i18n（情况 B）
# 只有 *.md / *.html / assets → 纯静态（情况 C）
```

**情况 A：Jekyll**

- 引入 `jekyll-polyglot`（或等价多语言插件），`_config.yml` 配置 `languages: [en, zh-Hans, de]`、`default_lang: en`。
- 页面用 `{% t key %}` 或 `page.lang` 区分；英语为默认语言，根路径 `/` 渲染英语，`/zh-Hans/` 渲染中文。
- 若引入插件风险高（需改 Gemfile、CI），退化为情况 C 的子目录方案。

**情况 B：框架自带 i18n（VitePress / Docusaurus 等）**

- 按框架约定建 `zh-Hans/`、`de/` 语言目录，配置 `locales`。
- 不改框架版本与构建配置，只加语言条目。

**情况 C：纯静态（最常见）**

目录布局：

```
docs/
  index.md / *.html      ← 英语（根，默认）
  zh-Hans/               ← 简体中文，镜像英语目录结构
  de/                    ← 德语原文（可选，镜像结构）
  assets/                ← 图片与静态资源（不复制、不翻译）
```

规则：

- 语言子目录内的文件与英语目录**一一对应**（同名、同相对结构）。
- 每页顶部放语言切换器，链接到同一页面的其他语言版本（如 `../zh-Hans/foo.html`）。
- **图片引用**：统一改为相对仓库根的绝对路径 `/assets/...`（gh-page baseurl 下为 `/yoga-panel/assets/...`），避免语言子目录下 `../assets/` 相对路径错位。若原 docs 已用 `/assets/` 绝对路径则不动。
- **内部链接**：语言版本内的站内链接指向同语言版本；跨语言链接走切换器。
- 图片本身不复制进 `zh-Hans/` 或 `de/`。

#### 6.3 通用禁止

- 不翻译：图片、图片内文字、代码块、命令名、文件名、URL、许可证原文。
- 不改变文档的锚点（heading id）以外结构；若翻译 heading 导致锚点变化，需同步更新站内引用，或在 front-matter 显式指定 `id`/`slug`。
- 不删 `README.de.md` 与 `docs/de/`（若创建），它们是兼容性的一部分。

### 7. 翻译流水线

1. **提取**：扫描 `src/**/*.cs` 中用户可见双引号字符串，生成 `.localize/keys.json`（`{ "Key": "德语原文", "Area": "...", "File": "...", "Line": ... }`）。动态拼接文本需拆为多个键。
2. **翻译**：批量调用本地模型。示例：

```bash
curl -s http://localhost:9931/v1/chat/completions \
  -H "Content-Type: application/json" \
  -d '{
    "model": "Index-Translate-2B.Q4_K_M",
    "messages": [
      {"role": "system", "content": "Translate German UI/CLI strings to Simplified Chinese. Output only the translation, no quotes, no explanation."},
      {"role": "user", "content": "Akku sparen"}
    ],
    "temperature": 0.2
  }'
```

- 英语值由 agent 自行改写（不是机器翻译），保持与德语原文语义一致、术语统一（如 `Akku` → `Battery`、`Modus` → `Mode`、`Laden` → `Charge`、`Stift` → `Pen`、`Tastatur` → `Keyboard`、`Helligkeit` → `Brightness`）。
- 中文优先用 `Index-Translate-2B.Q4_K_M`；批量大或质量不稳时切 `Index-Nailong-9B.Q4_K_M`。
- 结果写入 `Strings.resx`（英语）与 `Strings.zh-Hans.resx`（中文），键顺序一致，便于 diff。

### 8. 实施顺序

1. 建资源基础设施（`Resources/`、`L.Get`、`build.cmd` 调整、语言判定逻辑）。
2. 界面字符串迁移：`MainForm.cs`、`Ui.cs`、托盘菜单、对话框。
3. CLI 命令英文化 + 德语别名（`Program.cs` `Run()` 的 `switch`）。
4. CLI 输出字符串迁移（`Help()`、`Status()`、`Apps()` 等 `Console.WriteLine`）。
5. README 本地化：`README.md`（英语）→ `README.zh-Hans.md` → `README.de.md`，含语言切换器。
6. docs/ 探测技术栈 → 按情况 A/B/C 落地语言版本，图片路径统一为 `/assets/` 绝对路径。
7. 全量验证。

每步独立可编译、可提交；文档步骤不依赖代码编译，可在代码步骤后并行推进。

### 9. 验证清单

- [ ] `build.cmd` 编译通过，无新增警告。
- [ ] `yoga.exe status`、`battery`、`mode`、`charge`、`keyboard`、`help` 在默认（英语）下输出正常。
- [ ] 所有德语别名（`akku`、`modus`、`laden`、`stift`、`tastatur`、`hell`、`hilfe`、`energie`、`winmodus`、`licht`）行为与原版一致。
- [ ] `YOGA_LANG=zh-Hans` 时界面与 CLI 输出中文；缺失键回退英语。
- [ ] `YOGA_LANG=de` 时界面回退德语原文；CLI 输出德语。
- [ ] 未知 `YOGA_LANG` 值回退英语。
- [ ] 数字格式跟随 `CurrentCulture`（不再硬编码 `de-DE`）。
- [ ] 退出码与原版一致。
- [ ] 无任何未本地化的用户可见德语字符串残留（`grep` 扫描 `src/**/*.cs` 确认）。

### 10. 提交与交付

- 提交分阶段：`feat(l10n): resource infra` → `feat(l10n): localize UI` → `feat(l10n): English CLI with German aliases` → `docs(l10n): update README`。
- 不执行 `git push`；交付时在本地分支 `localize/en-zh` 上，由人类推送并开 PR。
- PR 描述列出：支持语言、`YOGA_LANG` 用法、CLI 命令映射表、验证清单勾选结果。

### 11. 禁止事项

- 不改业务逻辑、电源计划/充电模式等实际行为。
- 不删除任何德语 CLI 别名与 `Strings.de.resx`（若创建）。
- 不改变配置文件格式、注册表键、退出码。
- 不在 CLI 输出中引入非英语默认值（默认英语是硬约束）。
- 不提交 `.localize/` 与任何翻译草稿。
- 不直接 `git push` 或创建远端 PR（规范 1）。
