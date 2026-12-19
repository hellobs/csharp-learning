# csharp-learning

C# 课程的学习练习，从控制台基础语法到面向对象，再到 WinForm 桌面程序，按课堂进度拆成 `demo0` ～ `demo17` 一个个小工程。同一个 demo 里保留着当次课的多个练习，部分代码用注释留作对照。

## 目录结构

```
.
├── CSharpLearning.sln              # 主解决方案（demo1 ～ demo17；demo0 为早期单文件，未纳入）
├── .editorconfig                   # 关闭命名空间与文件夹一致的强制检查
├── .vscode/
│   └── tasks.json                  # VS Code 任务：编译整个解决方案 / 清理 / 运行指定 demo
├── demo0/                          # 第一个程序（独立文件，不参与解决方案编译）
│   └── demo1.cs                    # Hello World + Console.ReadKey
├── demo1/                          # 基础语法与类型转换
│   └── Program.cs                  # 隐式类型转换 int → double；注释中有输入与格式化输出
├── demo2/                          # 分支、函数与冒泡排序
│   └── Program.cs                  # 注释中保留 max 函数、Math.Max、逻辑判断、冒泡排序；当前运行 if / else if 链
├── demo3/                          # 循环练习
│   └── Program.cs                  # 当前运行折纸厚度翻倍超过珠峰的次数；注释中有 switch、等差数列求和、复利、棋盘倍增、九九乘法表
├── demo4/                          # 字符串处理
│   └── Program.cs                  # 手机号合法性校验（11 位、全数字、不以 0 开头）；按逗号拆分去掉括号的数列
├── demo5/                          # 一维数组
│   └── Program.cs                  # Array.Sort / Array.Reverse 与遍历；字符串数组作业未完成
├── demo6/                          # 结构体与二维数组
│   └── Program.cs                  # student_info 结构体，读入 3 名学生信息并求平均分；注释中有二维数组、交错数组
├── demo7/                          # 结构体排序与文件读写
│   ├── Program.cs                  # 读学生名单 → 冒泡排序 → 控制台输出平均分和排名 → 写回排序后的名单
│   ├── 学生名单.txt                # 输入：每行“姓名,成绩”
│   └── 排序后的名单.txt            # 程序输出：平均分与按成绩降序、同分按 id 升序的名单
├── demo8/                          # 文件读写练习
│   ├── Program.cs                  # StreamReader / StreamWriter 草稿
│   └── 1.txt                       # 测试用文本
├── demo9/                          # 常用类库
│   └── Program.cs                  # DateTime / TimeSpan 计算天数、Thread.Sleep 逐字输出、Random 生成随机数与小数
├── demo10/                         # 面向对象：类、属性、构造函数
│   ├── Program.cs                  # class cls25：从文件读学生、打印名单、求平均分、冒泡排序取第 rk 名
│   └── 1.txt                       # 学生数据：姓名,年龄,成绩
├── demo11/                         # 类与数组综合：学生管理
│   └── demo11/
│       ├── Program.cs              # class School：读文件、按成绩排序、增加单个/多个学生、按姓名删除
│       └── 1.txt                   # 学生数据：姓名,性别,年龄,爱好,成绩（含重名 A）
├── demo12/                         # 继承、多态与静态类
│   └── demo12/
│       └── Program.cs              # Animal / Dog / Cat 重写 Sound；静态类 Mymath 及 Max 重载
├── demo13/                         # WinForm-1：按钮与事件
│   └── demo13/                     # .NET Framework 4.7.2 WinForm 工程
│       ├── Form1.cs                # 登录校验、退出、数字按键限制、“点不着的按钮”随鼠标随机躲开
│       ├── Form1.Designer.cs       # 界面控件布局
│       ├── Program.cs              # 程序入口
│       └── Properties/             # AssemblyInfo、Settings、Resources
├── demo14/                         # WinForm-2：看图器
│   ├── Form1.cs                    # 打开图片、拖动图片、滚轮/按钮缩放（以中心为基准）
│   ├── Form1.Designer.cs           # 界面与事件绑定
│   ├── Properties/
│   │   └── WDSC_Illustration_834x834.png  # 示例图片资源
│   └── demo14.sln                  # 单工程解决方案
├── demo15/                         # WinForm-3：计时器
│   ├── Form1.cs                    # 事件处理函数（尚未填入逻辑）
│   ├── Form1.Designer.cs           # 免责声明界面：只读多行文本框、倒计时标签、退出/同意按钮、timer1
│   ├── Program.cs                  # 程序入口
│   ├── demo15.sln                  # 单工程解决方案
│   └── Properties/                 # AssemblyInfo、Settings、Resources
├── demo16/                         # WinForm-3：GIF 播放器
│   ├── Form1.cs                    # 启动时加载 17 帧图片，Timer 循环切换，播放/暂停与选择文件夹
│   ├── Form1.Designer.cs           # PictureBox、Timer、播放按钮、路径框等
│   ├── Program.cs                  # 程序入口
│   ├── gifs/                       # 帧素材 0.gif ～ 16.gif
│   └── Properties/                 # AssemblyInfo、Settings、Resources
└── demo17/                         # WinForm-4：学生信息管理系统
    └── demo17/
        ├── Form1.cs                # 主窗体：导入、新增、删除、编辑、清除、覆盖保存
        ├── Form2.cs                # 新增/编辑对话框 frmAdd：字段校验并回传结果
        ├── Form1.Designer.cs       # 主窗体布局：DataGridView 与六个功能按钮
        ├── Form2.Designer.cs       # 对话框布局：姓名、性别、年龄、爱好、成绩输入控件
        ├── Program.cs              # 程序入口
        ├── properties/1.txt        # 示例数据：姓名,性别,年龄,爱好,成绩
        └── demo17.csproj           # 单工程（net8.0-windows）
```

## 学习内容

### 基础语法（demo0 ～ demo5）

- `demo0/demo1.cs`：最早的 `Hello World`，`Console.WriteLine` 输出后 `Console.ReadKey()` 等待按键，旁边带自己的 `.vscode` 启动配置。
- `demo1/Program.cs`：把 `int` 赋给 `double` 观察隐式转换结果；注释里保留了输入姓名、占位符对齐输出 `{0,8}` 的写法。
- `demo2/Program.cs`：定义 `max` 函数并用 `Math.Max` 比较浮点数，注释中还有判断正数、三数取最大、冒泡排序的草稿；当前执行的是带常量条件的 `if / else if / else` 分支示例。
- `demo3/Program.cs`：循环综合练习，当前求厚度 0.0002 不断翻倍超过 8844.43（珠峰高度）所需次数；注释中包括按月份输出季节的 `switch`、1～9997 每隔 3 项求和、每年存 365 元按 10% 复利 30 年、棋盘每格翻倍 30 天、九九乘法表。
- `demo4/Program.cs`：字符串成员 `Length`、`Contains`、`IndexOf`、`Substring` 的用法；手机号校验分三项条件（长度 11、每位是数字、首位不为 0）并分别报告无效原因；另一个练习输入形如 `(1,2,3)` 的字符串，去掉括号后逐个输出数字。注释中还有用循环和递归统计子串 `"12"` 出现次数的函数、从身份证号截取生日的写法。
- `demo5/Program.cs`：对 `int[]` 依次输出、`Array.Sort` 升序、`Array.Reverse` 反转后再输出；下方开始写字符串数组与位置读取，尚未完成。

### 结构体、数组与文件（demo6 ～ demo9）

- `demo6/Program.cs`：定义 `student_info` 结构体（姓名、学号、年龄、分数），输入 3 条以逗号分隔的记录，用 `foreach` 累加分数求平均；注释中有按分隔符解析姓名/性别/年龄/爱好、二维数组 `GetLength` 与 `Length`、交错数组的遍历。
- `demo7/Program.cs`：从 `学生名单.txt` 读入学生（`id, 姓名, 成绩`），`swap(ref student, ref student)` 交换结构体，`cmp` 规定“成绩降序、同分 id 升序”，冒泡排序后输出到控制台，并用 `StreamWriter` 写入 `排序后的名单.txt`（第一行为平均分）。
- `demo8/Program.cs`：文件读写草稿，尝试用 `StreamReader` 读 `1.txt` 并逐行打印后关闭，再用 `StreamWriter` 写入；目前仍有两处未改完的问题——循环里误用 `Console.ReadLine()` 而非 `sr.ReadLine()`，且 `StreamWriter` 的路径为空字符串，运行前需自行修正。
- `demo9/Program.cs`：`DateTime` 与 `TimeSpan` 计算 `2006-12-09` 加 100 年后距今天数；用 `Thread.Sleep(500)` 让“床前明月光”逐字出现；`Random.Next` 生成 95～100 的随机整数，以及 10 个整数部分 1～9、小数部分两位的随机数。

### 面向对象与类（demo10 ～ demo12）

- `demo10/Program.cs`：
  - `student_info` 结构体带构造函数（分数默认 0）；
  - `cls25` 类包含私有字段 `ncount` 与只读校验属性 `length`（赋值负数时归零）、“班级名 / 年级”字段；
  - 构造函数从文件读取学生，`Print()` 打印名单，`avgscore()` 求平均分，`Getrank(rk)` 冒泡降序后输出第 `rk` 名，`Getinfo()` 输出班级概况；
  - `Main` 以 `1.txt`、「25工业设计实验班」「85」构造实例并依次演示。
- `demo11/demo11/Program.cs`：
  - `student_info` 结构体含姓名、性别、年龄、爱好、成绩，提供全参构造函数和从逗号字符串解析的构造函数；
  - `School` 类从 `1.txt` 读取学生，`getlength()` 返回人数，两个重载的 `addstudent` 分别追加单个学生（逗号字符串）和一组学生（`Array.Copy` 尾插）；
  - `sort()` 按成绩降序冒泡排序，`deletebyname(name)` 删除所有同名学生；
  - `Main` 依次演示初始名单、排序、增加 1 人、增加 2 人、删除不存在的 Z、删除重复的 A、删除唯一的 B。
- `demo12/demo12/Program.cs`：
  - 基类 `Animal` 的 `Sound()` 为 `virtual`，`Dog`、`Cat` 用 `override` 分别输出“旺旺”“喵喵喵”，各自另有 `hunt()`、`idle()` 与 `base(...)` 构造；
  - 静态类 `Mymath` 提供常量 `pi` 与 `Max(int, int)`、`Max(double, double)` 重载，`Main` 中对比基类与派生类调用，并验证 `ToString()` 输出。

### WinForm 桌面程序（demo13 ～ demo17）

- `demo13/demo13/Form1.cs`（.NET Framework 4.7.2）：
  - 登录窗体「程序一」：用户名输入框在 `KeyPress` 中只放行数字和退格，其余弹出“非法键入”并拦截；
  - 「确认」依次校验手机号是否 11 位、是否等于 `12345678901`、密码是否等于 `123456`，通过后提示登录成功；
  - 「退出」弹窗后 `Application.Exit()`；
  - 「点不着的按钮」在 `MouseEnter` 时用 `Random` 在窗体范围内随机换位置，并把焦点移给退出按钮。
- `demo14/Form1.cs`（.NET 9 WinForm，`EnableWindowsTargeting` 可在 macOS 交叉编译）：
  - 点击按钮用 `OpenFileDialog` 选图并 `PictureBox.Load` 显示；
  - 图片上按下鼠标开始拖动，移动时更新 `Left / Top`，松开结束（注：`MouseMove` 中计算横向位移时误用了 `oldY` 且未更新坐标，拖动方向会偏，属于待改的 bug）；
  - 鼠标滚轮及「放大 / 缩小」按钮以 1.2 / 0.8 倍率围绕图片中心缩放，最小限制为 10 像素。
- `demo15/Form1.cs`（.NET Framework 4.8）：
  - 设计器已搭好“免责声明”窗口：只读多行文本框内嵌微软隐私声明文本、标签“还需阅读 10 秒”、“退出”和“我已知悉并同意”按钮以及 `timer1`；
  - 当前代码中只有空的 `Load` / 点击事件处理函数，倒计时结束后再启用同意按钮的逻辑还未实现。
- `demo16/Form1.cs`（.NET Framework 4.8）：
  - 窗体是 GIF 播放器：构造时把 `gifs/0.gif` ～ `gifs/16.gif` 读到 `Image[17]`，`PictureBox` 先显示第 0 帧并启动 `Timer`；
  - `timer1_Tick` 每次把下标加一并取模，循环替换 `PictureBox.Image`；
  - 播放/暂停按钮切换 `timer1.Enabled`，按钮文字在 `||` 与 `▶` 之间变化；
  - 「选择地址」用 `FolderBrowserDialog` 选文件夹，把路径显示到文本框并启动播放（注：帧在启动时已固定从程序目录 `gifs` 加载，所选文件夹实际未参与读取）。
- `demo17/demo17/Form1.cs`、`Form2.cs`（`net8.0-windows`）：
  - 主窗体「学生信息管理系统」以 `DataGridView` 显示姓名、性别（下拉列：男/女）、年龄、兴趣爱好、成绩，下方六个按钮：导入、新增、删除、修改、清除、覆盖保存；
  - 导入：`OpenFileDialog` 选择 txt，按行读入并按逗号拆成五列填入表格（`properties/1.txt` 为示例数据）；
  - 新增：打开 `frmAdd` 模态对话框（无参构造），点击确认且各字段非空时回传 `DialogResult.OK`，主窗体把结果追加为一行并写回文件；
  - 修改：用当前选中行的五个值构造 `frmAdd` 预填内容，确认后更新该行并写回文件；
  - 删除：确认后移除当前行并写回；清除：只清空表格不写文件；覆盖保存：直接把表格当前内容写回文件；
  - `dgv2txt()` 把每行前五个单元格用逗号拼接后 `StreamWriter` 覆盖写入 `strPath`（用于记录导入时的文件路径），新增/修改/删除后都会自动调用；
  - `frmAdd`：五个输入框（性别用 `ComboBox`），确认时逐个检查非空并解析年龄、成绩，取消返回 `DialogResult.No`。注意年龄为空时的提示文字沿用了“请输入学生姓名”，且未先导入就保存时 `strPath` 为空。

## 运行

- 控制台 demo（demo1 ～ demo12）需要对应版本的 .NET SDK（大部分为 `net11.0`，`demo6` 为 `net10.0`）：

  ```bash
  dotnet run --project demo1/demo1.csproj
  ```

  或者用 VS Code 的“运行 demo”任务选择要运行的工程。`demo7`、`demo8`、`demo10`、`demo11` 依赖同目录下的 txt 数据文件，请在对应工程目录内运行，例如：

  ```bash
  cd demo7 && dotnet run
  ```

- WinForm demo 需要 Windows 桌面环境运行：`demo13`（.NET Framework 4.7.2）、`demo15`、`demo16`（.NET Framework 4.8）需在 Windows 上用 Visual Studio 打开各自目录或经 `CSharpLearning.sln` 构建；`demo14`（`net9.0-windows`）与 `demo17`（`net8.0-windows`）同样只能在 Windows 上运行，macOS 上仅可编译检查。
- 仓库根目录可整体编译非 WinForm 工程：

  ```bash
  dotnet build CSharpLearning.sln
  ```
