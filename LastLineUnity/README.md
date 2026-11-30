# 最后防线 — Unity 主菜单原型

本目录是可由 Unity Hub 打开的 Unity 工程。网页界面已重建为原生 uGUI Canvas，不依赖浏览器或 WebView。

## 生成场景

1. 在 Unity Hub 中选择 **Add / 添加**，打开本 `LastLineUnity` 文件夹。
2. 用 Unity **2022.3 LTS** 或更新版本打开工程，等待首次导入完成。
3. 在 Unity 菜单栏选择 **最后防线 → 生成并打开主菜单场景**。
4. 按下 Play 预览；生成的场景位于 `Assets/Scenes/LastLineMenu.unity`，并已加入 Build Settings。

生成菜单可再次运行，以重新生成主菜单场景。

## 界面和交互

- 香港中环坐标、末日城市天际线、血月与任务简报。
- 开始生存、幸存者档案、设置、制作人员和音效状态按钮。
- `Enter` 打开生存简报，`Esc` 关闭弹窗。
- Canvas 使用 1600 × 900 参考分辨率和 Scale With Screen Size，适配不同窗口大小。

中文文字使用系统动态字体。若目标设备没有中文字体，请在 `LastLineMenu.CreateFont()` 中指定并随项目提供已授权的中文字体。
