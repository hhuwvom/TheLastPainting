# 製作進度

## 2026-11-14：測試輸出限 Editor

- 依使用者指示，在 `Assets/Scripts/Interaction/ClickEventProbe.cs` 的兩處測試輸出加入 `#if UNITY_EDITOR`。
- 保留類別、介面與公開方法，避免建置後場景腳本或 UnityEvent 方法參照遺失；Player 中方法不輸出訊息。
- 已檢查兩處輸出皆受條件編譯保護；未執行 Unity Editor 或獨立建置驗證。

## 2026-11-14：修正程式資料夾層級

- 依使用者指示，將 `Assets/TheLastExhibition/Scripts/` 搬至 `Assets/Scripts/`；四個點擊腳本現位於 `Assets/Scripts/Interaction/`。
- 連同 Scripts、Interaction 與腳本的既有 `.meta` 一起搬移，保留 GUID；只移除已空的 `Assets/TheLastExhibition/` 與該空目錄的 `.meta`。
- 通過：搬移前後比對所有搬移檔案及 Scripts.meta 的 SHA256，內容一致；確認舊目錄已移除。沒有變更程式邏輯、Scene、Prefab 或專案設定。
- 未測：Unity Editor 重新匯入後的掛載與操作；本次未啟動 Unity。
- 先前紀錄的舊路徑保留作歷史紀錄；其他規格文件的目錄建議待另行授權更新。

## 2026-11-14：場景物件點擊系統（程式）

- 授權範圍：使用者確認舊 Input Manager 後明確授權實作本次點擊系統；不延伸至卡牌、對話、場景切換或其他階段。
- 版本：Unity 2022.3.17f1；沿用 activeInputHandler = 0，不修改套件與專案設定。建置平台尚未確認。
- 新增腳本：`Assets/TheLastExhibition/Scripts/Interaction/` 下的 `PointerInputController.cs`、`ClickableObject.cs`、`IClickableEventHandler.cs`、`ClickEventProbe.cs`（接線測試用）。
- 輸入：滑鼠左鍵按下／單指 TouchPhase.Began；有任何觸控時不處理滑鼠，避免觸控模擬滑鼠造成重複。多指不派發。
- 命中：指定攝影機與 LayerMask；以當次座標執行 UI Raycast，命中 GraphicRaycaster 的 UI 就停止世界點擊；否則使用 Physics2D.OverlapPoint，Z 最小的 Collider2D 優先。不依 Sprite Sorting Order 排序。
- 派發：ClickableObject.Awake 只快取同 GameObject 上實作介面的 MonoBehaviour；Click 先檢查元件是否仍存在及 isActiveAndEnabled，呼叫所有有效 Handler 後執行 UnityEvent。停用 ClickableObject 不接受點擊。不支援執行期新增 Handler 或父子搜尋。
- 未修改 Scene、Prefab、美術、既有規格或套件；未啟動 Unity、未執行 Git 操作；由 Unity 後續匯入時產生新腳本與目錄的 .meta。

### Inspector 接線與操作

1. 場景放一個 PointerInputController，將 Scene Camera 指向面向 XY 平面的正交攝影機。現有 SampleScene 的透視攝影機須在測試時手動改為 Orthographic；本次未修改。
2. Clickable Layers 勾選公告欄所屬 Layer；預設 Nothing，未指定不會命中。可使用 Default 測試，並確保該 Layer 沒有無關 Collider2D 遮擋。
3. 公告欄同一 GameObject 掛 SpriteRenderer、BoxCollider2D、ClickableObject、ClickEventProbe；調整碰撞範圍，不需要 Rigidbody2D。
4. ClickableObject 的 On Click 加入該公告欄上的 ClickEventProbe.LogUnityEvent。點擊時 Console 應先出現 Interface 訊息，再出現 UnityEvent 訊息，各一次；這只是測試，不是正式公告欄對話。
5. UI 測試需唯一 EventSystem 搭配 StandaloneInputModule，Canvas 加 GraphicRaycaster；阻擋用 Graphic 開啟 Raycast Target，裝飾圖關閉。缺少 EventSystem 或 GraphicRaycaster 時，UI 無法阻擋本系統。
6. 重疊目標以不同 Z 排前後，例如攝影機 Z=-10 朝 +Z 看，目標 Z=-1 優先於 Z=0；保持 Sprite 排序與視覺一致，並位於攝影機裁切範圍內。

### 檢查與待驗證

- 通過：使用 Roslyn 對 Unity 2022.3.17f1 的實際 UnityEngine、專案 UnityEngine.UI 與 .NET Standard 2.1 參考組件獨立編譯四個腳本。忽略 Inspector 指派欄位的 CS0649，其餘警告視為錯誤。輸出僅置於系統暫存目錄，未放入 Assets；此結果不代表 Unity Editor 匯入或互動通過。
- 未測（Editor）：單擊／長按、空白點擊、停用 ClickableObject、停用或銷毀 Handler、Handler 先於 UnityEvent、子物件 Handler 不執行、重疊 Z 命中、UI 阻擋、視窗縮放與範圍外輸入。
- 未測（實機）：手機單指只派發一次、多指不派發、觸控 UI 阻擋；尚未建置。
- 驗收對應：A02 尚未完成（未實作正式 DialogueUI）；A16／A17 僅涉及點擊部分，整體仍未測，拖曳留待後續。
- 限制：目前按下即點擊，不判定放開後的手勢；尚未整合對話／切換／結局輸入鎖與拖曳阻擋。多個 Handler 不提供自訂排序；UnityEvent 接收方法不套用 Interface Handler 的停用檢查。
- 下一步前提：完成上述 Editor／實機接線驗證，再由使用者決定下一項任務；不自動進入後續階段。`03_TechnicalDesign.md` 的舊 Interactable 描述待另行授權更新。

## 2026-11-14：美術任務 02 公告欄

- 已完成 `Assets/Art/Objects/OBJ_NoticeBoard.png`：1024×1536 RGBA PNG，為建議畫布的兩倍解析度、相同 2:3 比例；等待使用者確認。
- 內建 ImageGen 依大廳背景生成並編修；具真實 Alpha，完全透明像素 40.24%。深淺底色及大廳離線合成目視檢查完成，木框與紙張完整，無可讀文字。
- 製作提示詞、來源、Alpha 數據及放置參考見 [公告欄製作紀錄](ArtProduction_OBJ_NoticeBoard.md)。Unity 匯入與實際互動待整合方驗證。
- 未修改 Scene、Prefab、C# 或核心資料；只製作公告欄，等待確認後才接受下一項美術任務。

## 2026-11-13：美術館大廳單張試稿

- 授權範圍：使用者確認構圖提案後，僅製作一張 `BG_Lobby.png`；等待畫風確認再進行其他美術。
- 已交付：`Assets/Art/Backgrounds/BG_Lobby.png`，1920×1080 RGB PNG，sRGB。
- 來源與完整生成提示詞、後製、狀態及待驗證事項見 [大廳美術製作紀錄](ArtProduction_BG_Lobby.md)。
- 檢查完成：PNG 檔案有效、像素尺寸、色彩 profile、背景內容目視檢查；底部 300 px 預留 UI 區域。
- 待確認：使用者畫風審閱。Unity 匯入、實際遮擋及物件合成尚未驗證。
- 操作與接線：本次無遊戲操作變更或 Inspector 接線；交由程式 Codex 在後續獲准整合時匯入。
- 未修改遊戲程式、場景、Prefab、ScriptableObject 或專案設定；未生成其他美術素材。
