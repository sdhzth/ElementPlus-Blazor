# P1 Token Demo

> **历史文档（2026-12-20 标注）**：下列 `demo/Theme/DesignTokens.razor`、`/theme` 路由和
> `demo/demos.json` 均已不在仓库中（文件从未入库或已移除）。当前演示站里可查看主题 / 语言相关
> 效果的是 `demo/Element.Blazor.Demo/Pages/ConfigProviderDemo.razor`（`/config-provider`）、
> `I18nDemo.razor`（`/i18n`）和 `LightDemo.razor`（`/light`）。保留本文仅供追溯当初的 P1 规划。

The token demo was planned as a real Razor demo:

- `demo/Theme/DesignTokens.razor`（已不存在）
- route: `/theme` in the sample hosts（已不存在）
- data entry: `theme` in `demo/demos.json`（已不存在）

It shows these token groups:

- Colors: primary, success, warning, danger, info.
- Typography: base, medium, large and extra-large sizes.
- Border radius, border color and shadow samples.
- Component size tokens and live Button/Input/Table examples.

The Basic category also exposes token-only Element Plus entries directly:

- `/border` shows `--el-border`, radius and shadow usage.
- `/color` shows status color palettes.
- `/typography` shows font family, size, line-height and text color tokens.

The demo intentionally uses CSS variables directly through `var(--el-*)`, plus existing `El*` components, so it verifies both the design-token layer and the public component naming rule.
