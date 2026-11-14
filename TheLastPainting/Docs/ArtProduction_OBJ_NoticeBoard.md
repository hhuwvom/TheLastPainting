# OBJ_NoticeBoard 製作紀錄

版本註記：1.1｜更新日期：2026-11-30。以下保留原製作日期的歷史尺寸、提示詞、來源與待驗證狀態，不代表目前成品仍未完成。現行名稱為《最後的畫作》，Unity 根目錄為 `TheLastPainting/`；大廳 Scene 為 Lobby。舊 Hall、舊素材命名及原始生成提示詞只作歷史溯源，不作後續製作指令。現行美術依 [05_ArtDirection.md](05_ArtDirection.md)，完整流程已由使用者回報測試完成，本次未重測。歷史本機暫存路徑僅為來源紀錄，非可攜依賴。

日期：2026-11-14。任務 02：單張公告欄 Sprite，等待使用者確認。

| 項目 | 結果 |
|---|---|
| 路徑 | `Assets/Art/Objects/OBJ_NoticeBoard.png` |
| 用途 | Hall 大廳可調查公告欄；資訊由 Unity 對話顯示 |
| 格式／尺寸 | PNG、RGBA、1024×1536；原生輸出為建議 512×768 的兩倍，同為 2:3，未拉伸或裁切 |
| 來源 | OpenAI 內建 ImageGen，使用 BG_Lobby.png 作風格、色調、透視及光向參考；一次生成加一次透明邊緣編修 |
| 原始選用圖 | `C:\Users\User\.codex\generated_images\01a1d440-5a4f-7c21-b344-f89b561ce0a9\exec-0ffd2d25-a573-4c7a-999f-dae9f9f0b85f.png` |
| 後製 | 原檔複製至交付路徑，未以程式改畫或修改 Alpha |
| Alpha | 實際範圍 0～254；632,976 像素完全透明（40.24%），物件內部接近不透明，非棋盤格假透明 |
| 主體邊界 | Alpha≥128 的範圍為 (79,152)～(945,1367)，右下座標不含；完整木框及舊紙未裁切 |
| 狀態組 | 單張，不需要其他狀態 |
| Pivot 建議 | 中心 (0.5,0.5)，由整合方依顯示尺寸設定 PPU |
| 完成狀態 | 檔案與離線合成檢查完成；視覺確認及 Unity 實際匯入待驗證 |

已檢查復古木框、四張無字舊紙、左上暖光、正面透視；無牆面、地板、可讀文字或其他道具。深淺底色預覽未見明顯色塊、白黑邊或假棋盤格。工具展示的 RGB 暈影在 Alpha 合成後不顯示；極低 Alpha 零星像素仍可能存在於外側，未手動閾值裁切。

離線合成檢查：將完整畫布縮為 220×330，左上置於大廳參考像素 (660,210)，確認色調、透視、輪廓與光向相容，位於 y=780 以下 UI 遮擋區之外；這只是美術試排，不是 Unity 場景座標定稿。

檢查圖（不屬於遊戲素材、不修改原背景）：
- `C:\Users\User\.codex\visualizations\2026\11\13\01a1d440-5a4f-7c21-b344-f89b561ce0a9\notice_alpha_qa.png`
- `C:\Users\User\.codex\visualizations\2026\11\13\01a1d440-5a4f-7c21-b344-f89b561ce0a9\notice_lobby_qa.png`

本次未修改 Scene、Prefab、C#、ScriptableObject 或 Unity 設定，未製作其他物件。下一步為使用者確認公告欄；不自動啟動下一美術任務。

## 生成提示詞

```text
Use case: stylized-concept. Asset: ONE standalone Unity 2D sprite OBJ_NoticeBoard.png. The supplied lobby image is a STYLE, COLOR, LIGHTING AND CAMERA REFERENCE ONLY. Do not reproduce the room. Create a complete upright rectangular vintage wooden noticeboard for this classical private art museum. Target canvas exactly 512x768 pixels, portrait 2:3. Genuine transparent RGBA background, not a painted checkerboard. Center the whole board with generous transparent margins on every side, no cropped frame or paper. Near frontal view, parallel verticals, only very subtle visible right/bottom frame thickness, consistent with the reference's near-frontal back wall. Rich dark walnut/ochre wood frame with modest classical beveled molding, understated antique brass pins, muted warm brown fabric or cork inset. Three or four aged ivory paper sheets pinned neatly, slightly overlapping, blank except natural paper grain, faint stains and folds. Absolutely NO handwriting, pseudo-text, printed marks, numbers, symbols, illustrations, notices, logos or title plaque. Refined 2D hand-painted brushwork exactly matching the lobby reference, soft warm light from upper left, restrained lower-right shading, clear readable silhouette, quiet mysterious atmosphere without horror. Only the noticeboard and its attached papers/pins; no stand, furniture, keys, wall, wall fragment, floor, room, large drop shadow or backdrop. Any contact shadow must be extremely local, soft and translucent. Output one game-ready cutout, with real zero-alpha pixels around it. Do not modify the reference background.
```

## 編修提示詞

```text
Edit the provided noticeboard cutout ONLY. Preserve the exact wooden frame design, four blank aged ivory papers, pins, hand-painted warm vintage style, frontal perspective and upper-left light. Remove ALL surrounding brown/orange haze, glow, vignette, backdrop, wall, floor and cast shadow. Every pixel outside the board silhouette must have alpha=0, including all margins and corners. The solid frame, backing and papers must be opaque alpha=255 with only a thin antialiasing edge; no holes or transparency inside the board. Genuine clean transparent PNG, no checkerboard painted into image. Keep the COMPLETE board including crest and bottom molding, no clipping. Center on a portrait 2:3 canvas with transparent margins at least 24px each side at target 512x768. Deliver exactly 512x768 if supported. Do not add text, marks or other objects. Do not redesign the board. This is a game sprite cutout, not a product shot.
```

