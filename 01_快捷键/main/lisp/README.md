# main/lisp 目录说明

## 1. 目录用途
本目录用于存放 AutoCAD 的 AutoLISP 扩展脚本，服务于单手快捷键方案中的自定义命令。

当前文件：
- custom_cmd.lsp：定义 50 个快捷键入口命令（保留 KH、KV、XL 兼容命令）。

## 2. 文件说明

### 2.1 custom_cmd.lsp 是什么
custom_cmd.lsp 是一个快捷入口封装脚本。它将常用 CAD 操作封装为 50 个入口命令，覆盖构造线、开关、视图、图层、文字标注、清理修复和隔离显示等场景。

兼容命令保留：
- KH：水平构造线
- KV：竖直构造线
- XL：原始构造线

扩展命令新增：
- KAO、KBO、KRO、TOO、TPO、TSO、TDO、TGO、TNO
- ZEA、ZPR、ZWD、ZOB、ZSC
- LAY0、LDEF、LISO、LUNI、LOFF、LON、LFRZ、LTHW、LLOC、LULK
- BRS、WBK、ETR、EOV、TXT1、TXT2、TSTY、DSTY、DUPD、DREA、MPR、QCH、OCL
- PGG、ADT、RCV、RSF、RGA、ISD、UIS、HID、UHD、SELP

## 3. 文件内容解读

custom_cmd.lsp 由三部分组成：

1. 兼容命令层
- KH / KV / XL

2. 工具函数层
- sh:toggle01：通用 0/1 系统变量开关
- sh:toggle-osmode：对象捕捉开关（0 与 175）

3. 入口命令层（50项）
- 采用语义化命令名（如 KAO、TOO、LAY0、PGG、ISD 等）
- 通过左右模板中的 Q01~Q50 / P01~P50 别名映射调用

## 4. 如何使用

### 4.1 手动加载（临时）
1. 打开 AutoCAD。
2. 执行 APPLOAD。
3. 选择本目录下的 custom_cmd.lsp。
4. 加载成功后，在命令行输入 KH、KV、XL、TOO、ZEA、LISO 等命令测试。

### 4.2 启动自动加载（推荐）
可在 AutoCAD 支持目录中的 acaddoc.lsp 增加以下语句：

```lisp
(if (not c:KH) (load "custom_cmd.lsp"))
```

说明：
- 此写法可避免重复加载导致的无意义覆盖。
- 需要保证 custom_cmd.lsp 位于 AutoCAD 的 Support 搜索路径中，或在 load 中填写绝对路径。

### 4.3 与快捷键方案联动
本方案已在模板文件中补充左右手两套 50 项映射：

- 左手模板：main/templates/acad_left.pgp
	- 增量别名：Q01 ~ Q50
- 右手模板：main/templates/acad_right.pgp
	- 增量别名：P01 ~ P50

这两套别名分别映射到同一组 LISP 命令入口，确保左右模式切换时命令语义不变，仅别名变更。

示例：
- Q01 / P01 -> KH
- Q12 / P12 -> TNO
- Q35 / P35 -> DSTY
- Q50 / P50 -> SELP

## 5. 快捷键入口清单（50）

| 序号 | 命令入口 | 功能说明 | 左手别名 | 右手别名 |
|------|----------|----------|----------|----------|
| 01 | KH | 水平构造线 | Q01 | P01 |
| 02 | KV | 竖直构造线 | Q02 | P02 |
| 03 | XL | 原始构造线 | Q03 | P03 |
| 04 | KAO | 角度构造线 | Q04 | P04 |
| 05 | KBO | 二等分构造线 | Q05 | P05 |
| 06 | KRO | 射线 | Q06 | P06 |
| 07 | TOO | 正交开关 | Q07 | P07 |
| 08 | TPO | 极轴开关 | Q08 | P08 |
| 09 | TSO | 对象捕捉开关 | Q09 | P09 |
| 10 | TDO | 动态输入开关 | Q10 | P10 |
| 11 | TGO | 栅格开关 | Q11 | P11 |
| 12 | TNO | 捕捉开关 | Q12 | P12 |
| 13 | ZEA | 缩放全图 | Q13 | P13 |
| 14 | ZPR | 前一视图 | Q14 | P14 |
| 15 | ZWD | 窗口缩放 | Q15 | P15 |
| 16 | ZOB | 对象缩放 | Q16 | P16 |
| 17 | ZSC | 比例缩放 | Q17 | P17 |
| 18 | LAY0 | 当前层切0层 | Q18 | P18 |
| 19 | LDEF | 当前层切Defpoints | Q19 | P19 |
| 20 | LISO | 图层隔离 | Q20 | P20 |
| 21 | LUNI | 图层反隔离 | Q21 | P21 |
| 22 | LOFF | 关层 | Q22 | P22 |
| 23 | LON | 开层 | Q23 | P23 |
| 24 | LFRZ | 冻层 | Q24 | P24 |
| 25 | LTHW | 解冻层 | Q25 | P25 |
| 26 | LLOC | 锁层 | Q26 | P26 |
| 27 | LULK | 解锁层 | Q27 | P27 |
| 28 | BRS | 插入块 | Q28 | P28 |
| 29 | WBK | 写块 | Q29 | P29 |
| 30 | ETR | 附着外参 | Q30 | P30 |
| 31 | EOV | 外参重载 | Q31 | P31 |
| 32 | TXT1 | 单行文字 | Q32 | P32 |
| 33 | TXT2 | 多行文字 | Q33 | P33 |
| 34 | TSTY | 文字样式 | Q34 | P34 |
| 35 | DSTY | 标注样式 | Q35 | P35 |
| 36 | DUPD | 标注更新 | Q36 | P36 |
| 37 | DREA | 重关联标注 | Q37 | P37 |
| 38 | MPR | 特性匹配 | Q38 | P38 |
| 39 | QCH | 快速选择 | Q39 | P39 |
| 40 | OCL | 重线清理 | Q40 | P40 |
| 41 | PGG | 清理无用对象 | Q41 | P41 |
| 42 | ADT | 图纸审计 | Q42 | P42 |
| 43 | RCV | 图纸恢复 | Q43 | P43 |
| 44 | RSF | 重生成 | Q44 | P44 |
| 45 | RGA | 全局重生成 | Q45 | P45 |
| 46 | ISD | 隔离对象 | Q46 | P46 |
| 47 | UIS | 取消隔离 | Q47 | P47 |
| 48 | HID | 隐藏对象 | Q48 | P48 |
| 49 | UHD | 取消隐藏 | Q49 | P49 |
| 50 | SELP | 选择上一组 | Q50 | P50 |

## 6. 验证步骤

1. 在 AutoCAD 命令行执行 REINIT 并勾选 PGP File（若你刚改过 acad.pgp）。
2. 输入 KH：应立即进入水平构造线。
3. 输入 TOO：应切换正交模式并回显变量值。
4. 输入 Q13（左手）或 P13（右手）：应执行缩放全图。
5. 输入 Q20 或 P20：应进入图层隔离命令。
6. 输入 Q41 或 P41：应执行清理无用对象流程。

## 7. 常见问题

1. 提示 Unknown command "KH"
- 原因：LISP 未加载或加载路径不正确。
- 处理：先 APPLOAD 手动加载；再检查 acaddoc.lsp 与 Support 路径。

2. Qxx/Pxx 无效但命令名有效
- 原因：acad.pgp 没有加载最新模板或未 REINIT。
- 处理：检查模板块中 Q01~Q50 / P01~P50，执行 REINIT 并勾选 PGP File。

3. AutoCAD LT 无法使用
- 原因：AutoCAD LT 一般不支持 AutoLISP。
- 处理：仅保留 acad.pgp 可用部分，LISP 命令不适用。

## 8. 维护建议

1. 若后续新增命令，建议保持 c:命令名 与 acad.pgp 映射一致。
2. 新增命令优先使用无副作用封装，便于排错。
3. 每次调整后至少回归测试：Q01/Q20/Q41/Q50 与 P01/P20/P41/P50。
