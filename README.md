# Satisfier（繁中服移植版）

自動完成老主顧交易（Satisfy）：購買素材、製作或採集，再帶你去交貨。

這是 [awgil/ffxiv_satisfy](https://github.com/awgil/ffxiv_satisfy) 的非官方移植版，供繁體中文版 FFXIV 使用。所有插件的安裝方式和說明請看[插件總覽](https://github.com/lilasrepo/DalamudPlugins#readme)。

## 功能

- 列出每位老主顧的剩餘次數與獎勵
- 製作類：自動買素材、製作並交貨
- 採集類：自動採集並交貨
- 釣魚類：帶你到釣場，釣好後自動交貨
- 顯示相關成就的進度

## 搭配的插件

| 插件 | 用途 | 必要 |
|---|---|---|
| [vnavmesh](https://github.com/lilasrepo/ffxiv_navmesh) | 自動移動 | 是 |
| [Artisan](https://github.com/lilasrepo/Artisan) | 製作類交貨時需要 | 否 |
| [Gather & Chill](https://github.com/lilasrepo/Gather-Chill) | 採集類交貨時需要 | 否 |

## 安裝

1. 在遊戲內輸入 `/xlsettings`，切到「實驗性功能」分頁。
2. 在「自訂插件存放庫」貼上下面的網址，按 **+**，再儲存。

   ```
   https://raw.githubusercontent.com/lilasrepo/DalamudPlugins/main/pluginmaster.json
   ```

3. 輸入 `/xlplugins`，搜尋 **Satisfier** 並安裝。

## 使用方式

輸入 `/vsatisfy` 開啟視窗，選擇要交易的老主顧與方式。

| 指令 | 說明 |
|---|---|
| `/vsatisfy` | 開關主視窗 |

**注意**：釣魚要自己來，可以搭配 AutoHook。這個插件在安裝器中原本顯示為 vsatisfy，指令沒有改變。

## 問題回報

請到 [DalamudPlugins 的 Issues](https://github.com/lilasrepo/DalamudPlugins/issues) 回報，**不要回報給原作者**。

## 原作者與授權

- 原作者：veyn
- 原始 repo：[awgil/ffxiv_satisfy](https://github.com/awgil/ffxiv_satisfy)
- 授權依原始 repo 為準，著作權屬於原作者。
- 使用第三方插件可能違反遊戲規範，請自行評估並承擔風險。

---

**English**: Unofficial port of [awgil/ffxiv_satisfy](https://github.com/awgil/ffxiv_satisfy) for the Traditional Chinese FFXIV client. All original work belongs to its authors. Please report problems with this port [here](https://github.com/lilasrepo/DalamudPlugins/issues), not to the original authors.
