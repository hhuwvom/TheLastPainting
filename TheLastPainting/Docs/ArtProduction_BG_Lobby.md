# BG_Lobby 製作紀錄

版本註記：1.1｜更新日期：2026-11-30。以下保留原製作日期的歷史尺寸、提示詞、來源與待驗證狀態，不代表目前成品仍未完成。現行名稱為《最後的畫作》，Unity 根目錄為 `TheLastPainting/`；大廳 Scene 為 Lobby。舊 Hall、舊素材命名及原始生成提示詞只作歷史溯源，不作後續製作指令。現行美術依 [05_ArtDirection.md](05_ArtDirection.md)，完整流程已由使用者回報測試完成，本次未重測。歷史本機暫存路徑僅為來源紀錄，非可攜依賴。

日期：2026-11-13。狀態：單張背景試稿完成，等待使用者確認畫風；不代表其他美術或遊戲實作獲准。

## 交付

| 欄位 | 內容 |
|---|---|
| 素材 | `Assets/Art/Backgrounds/BG_Lobby.png` |
| 用途 | Hall 美術館大廳環境底圖；Lobby 為美術檔名 |
| 格式 | 真正 PNG，1920×1080，16:9，RGB，不透明，嵌入 sRGB profile |
| Alpha／狀態組 | 不需要 Alpha；單張環境底圖，無狀態組 |
| 來源 | OpenAI 內建 ImageGen；本次文字生成，未使用外部參考素材 |
| 原始圖 | `C:\Users\User\.codex\generated_images\01a1d440-5a4f-7c21-b344-f89b561ce0a9\exec-854e551e-212a-4f48-9971-12f522dbd4a6.png` |
| 原始尺寸 | 1672×941，RGB PNG |
| 後製 | 使用者已授權無變形尺寸調整；Pillow Lanczos 等比例縮放並置中微裁切至 1920×1080，約裁去原圖總高 0.5 px；未新增或重畫內容 |
| Unity 建議 | 後續由程式 Codex 設為 Sprite (2D and UI)、Single、sRGB；Pivot 建議中心 (0.5, 0.5)，實際 PPU 與場景顯示尺寸由整合方設定 |

## 本次核准的試稿配置

使用者在本次聊天同意先製作一張試稿：暖米白、赭棕、暗木與霧金，接近正面的一點透視、左上主光。左右牆面留獨立門 Sprite 安裝區、中段偏左保留公告欄位置、中段偏右為接待桌。底部 300 px（y=780～1079，圖片左上為原點）作為卡牌欄／對話框遮擋預留區。

這是本次試稿配置，不將三場景或所有 UI 的待確認事項視為定稿。接待桌為不互動環境家具；桌面不含鑰匙。背景牆面有建築線板，非獨立空畫框或謎題物件。

## 檢查

- 已以 Pillow 重新開啟並驗證 PNG、實際尺寸、RGB 與 sRGB profile。
- 已目視檢查：精緻暖色手繪背景、近正面透視、左上柔光、無人物、可讀文字、浮水印或恐怖元素。
- 未見鑰匙、公告欄、互動門、火柴盒、蠟燭、水杯、筆記或解謎畫作；桌面保持留白。
- 底部 300 px 為地板；必要互動物件尚未製作，未做實際合成。
- 左右牆面保留安裝空間。門 Sprite 需包含完整門框與門洞，覆蓋背景護牆板及踢腳線，避免門內殘留牆面。
- 待驗證：使用者畫風確認、獨立 Sprite 合成比例、Unity 匯入與實機 UI 遮擋。未宣稱 Unity 驗收通過。
- 無 C#、Scene、Prefab、ScriptableObject、套件或專案設定變更；不建立或手動改寫 Unity `.meta`。

## 下一步（未執行）

畫風確認後，建議先做 `OBJ_Door_Closed.png`／`OBJ_Door_Open.png` 同畫布狀態組，接著 `OBJ_MainEntrance_Closed.png`、`OBJ_NoticeBoard.png` 與 `OBJ_Key.png`。物件寬高與放置座標須依本背景試排再確認；全部為獨立透明 PNG，不烘焙進背景。

## 實際生成提示詞

```text
Use case: stylized-concept. Create ONE polished 2D hand-painted illustrated game background for The Last Exhibition, a fixed-view point-and-click mystery game. Asset BG_Lobby.png. Output landscape 16:9, ideally exactly 1920x1080. Classical private art museum lobby, quiet, mysterious and slightly suspenseful, welcoming warm vintage palette of warm ivory, ochre brown, dark wood and muted antique gold. Refined visible painterly brushwork, cohesive illustrated materials, not a photo, not a photoreal 3D render, not pixel art. Near-frontal one-point perspective with slight downward view; soft main illumination from upper left to lower right. Elegant wall moldings and wooden floor, softly lit classical architecture. Composition MUST support separately overlaid interactive sprites: reserve TWO clean uninterrupted wall installation zones, one toward left and one toward right, large enough for later door-and-frame sprites, but draw NO doors, NO doorframes, NO door openings or arches in those zones. Leave a clean middle-left wall section for a separately added noticeboard; do NOT draw the noticeboard or papers. Place a modest dark wooden reception desk toward middle-right, away from the right reserved door zone, with its empty tabletop fully visible above the bottom UI zone, NO objects on the tabletop. The bottom 300 pixels (bottom 28 percent) must be only simple unobstructed floor, low detail, intended to be covered by card tray/dialogue UI; no essential content there. Environmental decoration restrained, readable silhouettes, ample open space, clear midtones for interactive sprites to stand out. No people, figures, portraits, ghosts, blood or horror. No keys, noticeboards, candles, cups, matchboxes, notes, puzzle paintings, empty picture frames, card devices, interactive props, signage, letters, numbers, readable text, logos, watermarks or UI. Paint the complete background only; do NOT paint the UI reserved area as an overlay or colored mask. No decorative border around image.
```
