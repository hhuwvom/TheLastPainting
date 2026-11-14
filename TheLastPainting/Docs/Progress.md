# 製作進度

## 2026-11-30：正式改名與教學整理文件同步（文件版本 1.0）

- 正式名稱：最後的畫作（The Last Painting），Unity 根目錄 `TheLastPainting/`，版本 2022.3.17f1；上層工作目錄不變。
- 使用者確認開發、文字檢查與完整遊戲流程測試完成，現進入教學整理。以下較早「待測」與舊名稱保留為當時記錄，不代表目前整體仍在初期開發。
- 已同步 README、AGENTS、Docs/01～06（含兩份 05）、美術歷史紀錄註記及上層專案盤點文件。正式技術以 Script、Scene、Prefab、CardData 及 Project Settings 為據，取代早期 GameManager、四卡、去重及舊謎題。
- 課程確認六週×兩小時，學生程度、必寫 Script、教師框架與詳細週進度待確認；音樂／音效不納入，Menu 僅剩餘時間另議。未建立學生版本。
- 待確認：正式 Product Name 要求 `The Last Painting`，目前檔案儲存 `TheLastPainting`；CardData.cs CreateAssetMenu 仍有舊英文名稱，均未修改。
- 本次僅文件靜態核對，未操作 Unity Editor、重新編譯、重跑流程或測試建置。歷史執行紀錄與本次證據分開記錄；未改資源或執行 Commit。

## 2026-11-30：清除 FinalPainting 遺留完成點擊提示

- 依使用者確認，移除 FinalPainting.completedMessage 及 Completed 點擊顯示分支；Completed 時 OnClick 直接返回。保留 completedPaintingMessage、completionDelay（預設4秒）、Coroutine 與 OnCompleted 原流程，不新增第二段提示或額外等待。
- 同步移除 Atelier.unity 中 FinalPainting 對應的舊序列化 completedMessage 一行，AlchemyDevice 仍使用的同名欄位保留；不修改其他場景設定或文案。
- 全部遊戲端腳本以 Unity 2022.3.17f1 實際參考組件獨立編譯通過，忽略 Inspector CS0649，其餘警告視為錯誤，輸出僅置系統暫存目錄；確認 FinalPainting 已無 completedMessage。未執行 Unity，完成提示與原延遲轉場待 Play Mode 回歸驗證。

## 2026-11-30：Atelier 煉金研究筆記本素材

- 新增 Assets/Art/Objects/OBJ_ResearchNotebook.png，實際 96×48 RGBA，配套 .meta 為 Sprite Single、PPU=100、Pivot=(0.5,0.5)、無 Mipmap、Bilinear、無壓縮。不修改 Atelier Scene、Prefab、C# 或互動設定。
- 參考現有 BG_Atelier 與 OBJ_AlchemyDevice_Empty，以內建 OpenAI ImageGen 製作深棕書皮、泛黃雙頁的攤開研究筆記本，採桌面略俯視；內頁為裝置及瓶子草圖、不可辨識筆跡，無可閱讀文字。原始生成圖 1881×836，去除多餘透明邊界、等比例 LANCZOS 縮為 92×37 的內容，置於 96×48 透明畫布，保留原 Alpha。
- 場景依據：BG_Atelier=1920×1080、PPU=100，Camera=(0,1,-10)、Orthographic Size=5.4、16:9；現有道具 Scale 均為 1。筆記本世界尺寸為 0.96×0.48，建議世界位置 (-5.38,1.31,0)，放在左桌主反應瓶與收集支架之間、玻璃導管下方的桌面前緣。
- 若放在現有 SceneObjects（世界 Y=1.19）下，Local Position=(-5.38,0.12,0)、Local Scale=(1,1,1)。未實際建立 GameObject 或設定 Collider。
- 檢查：輸出 PNG 為真正 Alpha 透明，Alpha 範圍 0～255；原尺寸及放大圖目視確認書皮、書脊、雙頁輪廓可辨。離線合成以 Completed 裝置及記憶顏料同時顯示，確認桌面承托及預留收集空間；另比對 Empty／Loaded／Completed 裝置、酒精燈、原始顏料與記憶顏料的可見像素（Alpha>8），與筆記本均無重疊。
- 原 Atelier Scene、背景及所有既有物件 PNG 雜湊均未變。生成提示詞、原始圖、像素／Alpha 報告及桌面合成預覽保存在專案外 atelier_research_notebook 資料夾；未使用 Git。
- 待驗證：由使用者自行放入 Unity，確認 SpriteRenderer 圖層、實際顯示與點擊範圍；本次為場景數值計算與離線合成，不宣稱已在 Unity 實際驗證。

## 2026-11-29：Gallery 展覽介紹牌與畫家手記素材

- 本次只製作 Assets/Art/Objects/OBJ_ExhibitionPlaque.png（192×64 RGBA）及 OBJ_PainterNotes.png（128×112 RGBA），附新素材專屬 .meta：Sprite Single、PPU=100、Pivot=(0.5,0.5)、Bilinear、無 Mipmap、無壓縮。不修改 Scene、Prefab、C#、互動事件或 DialoguePanel 文字。
- 製作依據：BG_Gallery 實際 1920×1080、PPU=100、世界位置 (0,0.98,0)；Camera=(0,1,-10)、Orthographic Size=5.4，16:9 可視範圍 19.2×10.8。現有 MysteryPainting、PortalPainting、Fireplace、DisplayCabinet 有效 Scale 均為 1；依剩餘牆面反推新素材尺寸。
- 介紹牌建議世界位置 (5.52,4.10,0)，位於展示櫃上方；世界尺寸 1.92×0.64。手記建議世界位置 (0.07,0.01,0)，由黃銅夾掛在中央畫作下方木飾板；世界尺寸 1.28×1.12。
- 若放在現有 SceneObjects（世界 Y=1.19、Scale=1）之下，Local Position 分別為 (5.52,2.91,0)、(0.07,-1.18,0)；兩者 Local Scale=(1,1,1)。僅為配置建議，尚未建立場景物件。
- 內建 OpenAI ImageGen 分別以 Gallery 背景及 Lobby 公告欄作風格參考生成；裁去多餘透明邊界，保留比例以 LANCZOS 縮至正式尺寸，保留真實 Alpha。無可閱讀文字；手記僅有抽象筆跡及小型瓶子草圖。原尺寸及深／淺底預覽目視檢查完成，Alpha 範圍均為 0～255。
- 依現有 Collider2D 世界 AABB 檢查，新素材完整矩形均無重疊。以底部 320 px 卡牌 UI 預留區計算，手記下緣距 UI 上緣 65 px，介紹牌為 498 px。現有解謎物件美術及主要輪廓未受遮擋。
- Gallery 合成預覽、Alpha 檢查圖、完整生圖提示詞與 production_report.json 保存於專案外 gallery_story_props 資料夾。原場景、背景、共用 GameUI 與既有物件 PNG 以雜湊確認未變。
- 驗證範圍：依場景檔實測數值進行離線合成、像素／Alpha／碰撞範圍計算；尚未在 Unity 建立物件、匯入後目視檢查或測試互動。等待使用者確認美術後交由後續整合。

## 2026-11-29：Lobby 公告欄正式文字與 Rich Text 排版

- 依使用者授權，只修改 Assets/Scenes/Lobby.unity 的 SceneObjects / NoticeBoard 上 DialogueTextTrigger 元件 Title、Content 欄位。完整保留使用者提供的故事與操作指南文字，未刪減、改寫或將文字轉成圖片。
- 沿用現有 1920×1080 Canvas Scaler、1440×800 DialoguePanel、1140×430 ContentText 區域與既有留白；不修改共用 GameUI.prefab、RectTransform、C#、原始美術或字型資產。
- Title 使用既有 NotoSansTC-Bold SDF，Rich Text size=40、color=#4B311F、cspace=4。Content 使用既有 NotoSansTC-Regular SDF，size=28、color=#3F3024、cspace=0；歡迎語與探索指南使用 size=32、b、color=#704923；末句 size=26、color=#77614B。皆保留既有對齊方式（標題置中、內文靠左置頂）。
- 公告專屬 line-height=30，段落標題 line-height=34，探索指南及末句前以 line-height=4 的空行區隔；既有 TMP Line Spacing=10 與其餘共用設定維持不變。
- 已在 Unity 2022.3.17f1 Play Mode 的 16:9 Game View 實際點擊公告欄、檢查全文顯示、點擊 X 關閉，再次點擊重新開啟；全文可見，未見裁切、缺字或與標題框／關閉按鈕重疊。來源字型 cmap 驗證全部 141 種所需字元皆受支援。
- 實際 Game View 截圖與可編輯 Rich Text 副本保存在專案外 lobby_notice_layout 資料夾；非重新繪製的合成預覽。檔案比對確認 Scene 除 Title／Content 外完全相同，共用 GameUI Prefab、相關 C# 與兩份原 SDF 字型資產雜湊未變。已退出 Play Mode；獨立建置及其他比例未測。

## 2026-11-29：轉場入口改為僅使用既有實例

- 依使用者修正，SceneTransitionTrigger 移除 Transition Prefab 欄位與 Instantiate，僅透過 SceneTransitionController.Instance 取得場景中的獨立實例。找不到或元件停用時使用 Debug.LogError 並返回，不自動建立任何轉場物件。保留 Scene Name、End Current Game 與兩種載入方式。
- 此規則取代前一筆「缺實例時由入口建立 Prefab」的配置方式。需要直接 Play／轉場測試的 Scene（包含 Ending）請自行放置獨立 SceneTransition Prefab；正常流程已有實例時，場景新副本由重複保護移除。Ending 仍可在無共用物件時獨立播放演出，但重新開始需要事先放好轉場物件，缺少時只顯示 Error。
- 未修改 Scene、Prefab 或其他 C#。全部遊戲端腳本以 Unity 2022.3.17f1 實際參考組件獨立編譯通過，忽略 Inspector CS0649，其餘警告視為錯誤，輸出僅置系統暫存目錄；未執行 Unity，缺元件 Error 與正常轉場待驗證。

## 2026-11-29：獨立轉場生命週期與重新開始（程式）

- 依使用者授權只修改程式；Scene、Prefab 與按鈕接線由使用者處理。修改七個既有腳本：SceneTransitionController、SceneTransitionTrigger、GameUI、Ending、PointerInputController、CardView、CardDragController。未修改 GameData、CardInventory、各房謎題、資產、美術或 Build Settings。
- SceneTransitionController 改為獨立根物件唯一實例，DefaultExecutionOrder(-1100)、DontDestroyOnLoad、SubsystemRegistration 重設 static、重複根停用再銷毀、OnDestroy 只清除自身 Instance。Instance 僅被動搜尋；舊 GameUI 子階層配置會警告並停用控制元件，不能再沿用。
- 保留 LoadScene(string) 作一般轉場，新增 LoadSceneAndEndGame(string)。目標與 UI 驗證成功後立即鎖定並淡出；結束本輪的分支在全黑時保存舊 GameUI／GameData、先停用 UI 讓收尾與事件解除執行、停用資料並 Destroy 兩個根，跨幀等待舊參照均不存在後才載入新場景，避免 Lobby Awake 誤判舊 Instance。獨立轉場與黑幕繼續保留，載入後淡入並還原輸入／導航。
- 轉場取消拖曳／捲動時只操作存在的 GameUI，不保存必要 owner。沒有遊戲資料時也可載入，支援未來 Menu。目標無效時尚未清資料；若已清除資料後載入無法啟動，會記錄錯誤、淡回原場景與解除鎖定，資料不復原，可由 Ending 按鈕重試。未新增 Callback、第二套轉場或 Session 管理器。
- SceneTransitionTrigger 保留 Scene Name／Load()，新增 End Current Game（預設 false）、Transition Prefab。需要時先取得獨立 Instance，缺實例才建立 Inspector 指定的 Prefab；缺 Prefab 或元件不可用則警告返回，不提前建立 GameData／GameUI。
- GameUI 移除轉場屬性與快取，HideGameplayUI 清理互動後停用全部直屬遊戲 UI；Ending 改取得獨立 SceneTransitionController.Instance，保留 UI 隱藏、轉場等待與演出。三個輸入／拖曳腳本統一讀獨立 IsTransitioning，GameUI 被銷毀期間仍維持鎖定。

### Unity 待修改（由使用者操作）

1. 建立獨立根 Canvas Prefab（建議 Assets/Prefabs/Core/SceneTransition.prefab），根掛 SceneTransitionController，Tag=Untagged、保持啟用，不在 GameUI 或 GameData 下。使用 Screen Space - Overlay、Sorting Order 高於全部 UI（例如100）、GraphicRaycaster，補上原先從 GameUI 繼承的 Canvas Scaler（可沿用1920×1080、Scale With Screen Size）。Prefab 不包含 EventSystem。
2. 將原全螢幕黑幕配置複製至此根下，Image 黑色且自身 Alpha=1、Raycast Target=true，CanvasGroup 初始 Alpha=0／BlocksRaycasts=false，物件保持啟用；重新指定 Fade Overlay，不能引用舊 GameUI 的黑幕。淡出／淡入仍預設各0.5秒。
3. 在 GameUI Prefab 移除舊 Canvas = Transition 整個分支，確認 Lobby、Gallery、Atelier 的實例／EditorOnly 副本都沒有殘留舊轉場。Lobby 可放一份獨立轉場 Prefab；若已有跨場景實例，新副本由重複防護移除。
4. 所有 SceneTransitionTrigger 的 Transition Prefab 指定 Project 視窗的新 Prefab 資產，以支援各 Scene 直接 Play。原房間 Scene Name 與 Load() 事件接線保留，End Current Game=false，包含 Atelier→Ending。
5. Ending 空物件新增 SceneTransitionTrigger：Scene Name=Lobby、End Current Game=true、Transition Prefab=新資產。RestartButton.OnClick 接此 Trigger.Load()，不額外接 Destroy／HideGameplayUI／其他載入。直接 Play Ending 無 GameData、GameUI 或轉場時，按鈕會建立缺少的轉場後載入 Lobby。
6. 每個 Scene 保留自身唯一 EventSystem；Lobby 正式 GameData／GameUI 保持 Untagged，Gallery／Atelier 保留原 EditorOnly 測試配置。未來 Ending→Menu 勾選 End Current Game，Menu→Lobby 不勾選；Menu 不放 GameData／GameUI。

### 檢查與待驗證

- 通過：全部遊戲端與現有 Editor 腳本分別以 Unity 2022.3.17f1 實際 UnityEngine、UnityEditor、uGUI、TMP、.NET Standard 2.1 參考組件獨立編譯，遊戲端忽略 Inspector CS0649，其餘警告視為錯誤，Editor 所有警告視為錯誤；輸出僅置系統暫存目錄。搜尋確認無舊 GameUI.SceneTransitionController／GetData 快取或必要 owner 依賴。
- 未啟動 Unity／未建置；須先完成上述配置再測試。重點：正常房間與 Ending 轉場；Restart 連點僅一次、黑幕不中斷；舊根消失後才建立 Lobby 新根，背包 Count=0、UI 收合、場景道具與門初始；直接 Play Ending 無共用物件仍可重啟；多輪無資料／事件殘留，每次只一個轉場、一組 GameData／GameUI、一個 EventSystem；錯場景不銷毀資料、缺 Prefab 不例外、timeScale=0、淡化時間0、不同解析度與 Domain Reload 關閉測試。

## 2026-11-29：Ending Scene UI 視覺排版（1920×1080）

- 使用者授權直接調整 Ending Scene；沿用 Scale With Screen Size、Reference Resolution 1920×1080、Match Height=1。修正 EndingText、EndingPanel、中英文標題及 RestartButton 的 Anchor、Pivot、位置、尺寸與字級，套用已確認的右下排版。
- 字體沿用 NotoSansTC Regular／Bold SDF，設定中文標題「最後的畫作」、英文標題「The Last Painting」與按鈕「重新開始」。新增專用 NotoSansTC_Ending_SoftOutline.mat，未修改原共用字型材質或字型資產。
- 新增 UI_EndingShade.png：256×144 RGBA 局部右下漸層，保留女孩及晨光；DarkOverlay 目標 Alpha=0.62。停用 EndingPanel 原白色 Image 底，加入原生 Image 裝飾細線，設定按鈕 Normal／Highlighted／Pressed 色彩。
- Ending 元件 Inspector：Painting Hold=5、Fade In=1.5、Text Hold=3.5、Fade Out=1；保留原兩段文字與元件引用。未修改 C#、Prefab、其他 Scene 或原始完整畫作；RestartButton OnClick 維持未綁定，重開流程交由程式工作另行處理。
- 編輯模式保存最終面板可見（EndingPanel Alpha=1、DarkOverlay Alpha=0.62、EndingText Alpha=0），方便直接預覽；進入 Play 後由既有 Ending.Awake 自動歸零，再開始演出。
- 已檢查：Unity 2022.3.17f1 成功匯入／載入場景；Play 中觀察到完整畫作開場、第一段劇情文字與最終標題／按鈕。Scene 本地參照與新增材質／Sprite 參照靜態檢查通過，原畫作、Ending.cs 與原字型資產雜湊未變。
- 待驗證：第二段長句的完整淡入／淡出逐段觀察、按鈕三態實際操作、其他畫面比例及獨立建置；未測試重新開始功能。未執行 Git 操作。

## 2026-11-29：Ending 正式結局文字與面板淡入

- 僅擴充 `Assets/Scripts/Core/Ending.cs`，保留 GameUI 隱藏、轉場元件取得、WaitUntil 等待 IsTransitioning=false 與無 GameUI 時的獨立執行。Awake 另外將 DarkOverlay、EndingText CanvasGroup、EndingPanel 歸零並關閉 Interactable／BlocksRaycasts，清空文字並關閉文字 Raycast Target。
- Inspector 新增 Dark Overlay（CanvasGroup）、Ending Text（TextMeshProUGUI）、Ending Text Canvas Group、Ending Panel（CanvasGroup）；Painting Hold Duration=3、Fade In Duration=1.5、Text Hold Duration=3、Fade Out Duration=1、Overlay Alpha=0.6（可調 0～1）。Ending Messages 為可編輯字串陣列，預設兩段使用者指定文字，不在播放邏輯中寫死劇情。
- PlayEnding 檢查必要參照並以 endingStarted 防止重複啟動，保留一次 Ending started. Log；PlaySequence 等待畫作欣賞時間→先淡入黑幕至 Overlay Alpha→逐段文字淡入、停留、淡出→清空文字→淡入 EndingPanel→精確 Alpha=1 後開放面板 Interactable／BlocksRaycasts。黑幕保留，Painting 全程不動；空白段落略過，空陣列直接進入面板。
- 淡化使用 CanvasGroup.alpha 與 Time.unscaledDeltaTime，等待使用 WaitForSecondsRealtime；淡化時間<=0 時直接設定目標 Alpha，正常完成也精確指定目標值。未新增 Animator、Tween、管理器、音效、重新開始功能或正式轉場。
- 未修改 GameUI、GameData、FinalPainting、SceneTransitionController、Scene、Prefab 或美術；僅本腳本與進度記錄變更。

### Editor UI 設定（由使用者操作）

1. 沿用現有 Canvas - Ending／Painting，依由下到上的 sibling 排序放 Painting、DarkOverlay、EndingText、EndingPanel；後三者互為兄弟，不把文字／面板放在黑幕 CanvasGroup 下，以免繼承黑幕透明度與不互動設定。
2. DarkOverlay：全螢幕 Stretch、四邊距離 0 的黑色 Image（圖片自身 Alpha=1、Raycast Target=false），加 CanvasGroup。EndingText：置中 TextMeshProUGUI 加獨立 CanvasGroup，字型需涵蓋繁體中文、文字自身 Alpha=1、Raycast Target=false；設定足夠寬高並確認換行。EndingPanel：加 CanvasGroup，包含 GameTitle「最後的畫作」、EnglishTitle「The Last Painting」、RestartButton「重新開始」，按鈕 On Click 本次留空。
3. Ending 元件保持放在獨立啟用物件，不掛在可隱藏面板內；四個參照分別指定正確元件。三組 UI GameObject、CanvasGroup 與文字元件保持啟用，以 Alpha 控制顯隱，不用 SetActive(false)。初始 Alpha／互動設定會在 Awake 覆蓋。
4. 時間可保留預設，Overlay Alpha 先用 0.6 再依畫面調整；Ending Messages 可增減段落。面板按鈕 Image 保留 Raycast Target、Canvas 保留 GraphicRaycaster 與場景唯一 EventSystem；演出完成前父層 CanvasGroup 不允許操作，完成後才開放。

### 檢查與待驗證

- 通過：全部遊戲端腳本以 Unity 2022.3.17f1 實際 UnityEngine、uGUI、TMP 與 .NET Standard 2.1 參考組件獨立編譯，忽略 Inspector 欄位 CS0649，其餘警告視為錯誤，輸出僅置系統暫存目錄。
- 未啟動 Unity／未建置。待驗證：正常轉場完成才開始欣賞計時、無 GameUI 直接 Play、完整畫作始終保留、黑幕與兩段文字順序／時長／中文顯示、面板完全顯示後才可操作、RestartButton 無事件、Duration=0、Time.timeScale=0、空字串／空陣列、安全缺參照提示，以及重複呼叫不啟動第二段演出。

## 2026-11-27：Ending 場景初始化與遊戲 UI 隱藏

- 修改 `Assets/Scripts/Core/GameUI.cs`，新增 HideGameplayUI()：先 CancelDrag、Hide DialoguePanel／HintMessage，再停用不含 SceneTransitionController 的直屬 UI 分支。依目前 Prefab 實際關閉 Canvas - Cards、DialoguePanelController、Canvas - Effects、Canvas - Card Discard、Canvas - Hint；保留 GameUI 根與 Canvas = Transition 整個分支，包含正在執行 Coroutine 的控制元件、GraphicRaycaster、FadeOverlay／CanvasGroup 及其父階層。依結構而非場景名稱判斷，不 Destroy。
- 遊戲 UI 分支停用後不再 Raycast 或 Update，CardInventoryPanel 解除背包通知、CardDragController／CardCollectionEffect 沿用自身 OnDisable 清理。保留根 Canvas 的必要元件與轉場分支，轉場結束後黑幕仍由既有 ResetTransition 關閉阻擋；GameData 與卡牌資料未變更。
- 新增 `Assets/Scripts/Core/Ending.cs`：Awake 只取得存在的 GameUI.Instance，保存轉場元件並呼叫 HideGameplayUI；Instance getter 只會搜尋、不建立物件，沒有 GameUI／GameData 也可直接測試。IEnumerator Start 於轉場仍進行時使用 WaitUntil 等到元件不存在或 IsTransitioning=false，之後呼叫私有 PlayEnding；以 endingStarted 防重複，暫時只 Debug.Log("Ending started.")。
- 已確認既有 SceneTransitionController.IsTransitioning：LoadScene 驗證成功後立即 true；淡出／載入／淡入期間維持 true；finally 的 ResetTransition 先還原 Alpha、BlocksRaycasts 與 EventSystem 導航，最後設 false。Coroutine 在 GameUI 下 Canvas = Transition 執行，不因 Ending 隱藏其他 UI 中斷。未修改轉場程式，不新增 Callback 或第二套轉場。
- EventSystem／輸入靜態檢查：Atelier、Ending 場景各一個 EventSystem，GameUI Prefab 無 EventSystem；Single 載入會卸載舊場景 EventSystem，Ending 現有 EventSystem 在 GameUI 外，不會被 HideGameplayUI 關閉。既有轉場會鎖新 EventSystem 的導航並在淡入結束還原。Ending 場景目前沒有 PointerInputController，舊場景輸入元件未設 DontDestroyOnLoad；卡牌控制元件隨遊戲 UI 分支停用。未發現已儲存配置中的持續性重複 EventSystem，但仍待 Play Mode 驗證。
- 僅新增 Ending.cs、修改 GameUI.cs 及更新進度；未修改 FinalPainting、GameData、場景／Prefab／Build Settings、美術或正式結局演出。Ending 已在目前 Scenes In Build 啟用，新腳本 .meta 留待 Unity 匯入產生。

### Editor 接線

1. Ending Scene 新增保持啟用的空物件（例如 Ending），掛 Ending.cs，不需 Inspector 參照；保留現有 Canvas - Ending／完整畫作、Main Camera、唯一 EventSystem。不需加入 GameUI 或 GameData 測試副本。
2. GameUI Prefab 的轉場控制器與 FadeOverlay 繼續放在獨立的 Canvas = Transition 分支，不把遊戲 UI 搬進該分支，不能停用 GameUI 根物件或轉場 Canvas。
3. Atelier 的 FinalPainting 物件加既有 SceneTransitionTrigger，Scene Name=Ending；FinalPainting.On Completed 接 SceneTransitionTrigger.Load()，仍由現有 completionDelay 結束後觸發一般轉場。不要另接 HideGameplayUI、Destroy GameUI 或第二個場景載入事件，隱藏由 Ending.Awake 負責。

### 檢查與待驗證

- 通過：全部遊戲端腳本以 Unity 2022.3.17f1 實際 UnityEngine、uGUI、TMP 與 .NET Standard 2.1 參考組件獨立編譯，忽略 Inspector 欄位 CS0649，其餘警告視為錯誤，輸出僅置系統暫存目錄；已唯讀檢查 Prefab 根與直屬分支、Coroutine 位置、IsTransitioning 還原順序、場景 EventSystem 與 Build Settings。
- 未啟動 Unity／未建置。待驗證：Atelier 完成畫作延遲後正常轉至 Ending、Ending.Awake 時遊戲 UI 隱藏但轉場繼續淡入、黑幕 Alpha／Raycast 最終清除、Ending started 僅淡入完成後輸出一次、GameUI／GameData 與背包仍保留、只剩一個正常 EventSystem；直接 Play Ending 無 GameUI／GameData 時也輸出一次且無空值錯誤；Time.timeScale=0 或調整淡入時間時仍依狀態等待，無固定秒數猜測。

## 2026-11-27：SelfPortrait 自畫像彩蛋

- 新增 `Assets/Scripts/Interaction/SelfPortrait.cs`，實作 IClickableEventHandler，以 PortraitState（Normal／Scared，預設 Normal）與單一 SpriteRenderer 切換外觀；Inspector 指定 Normal／Scared Sprite、CardDropTarget、三段使用者指定預設提示。Awake 依初始狀態刷新 Sprite 及投放啟用狀態，不顯示成功提示；未指定 CardDropTarget 時只找同物件。
- 公開 Scare() 由 CardDropTarget.On Success 呼叫；Normal→Scared 後立即換圖、停用投放元件並顯示成功提示，已 Scared 則直接返回。OnClick 只顯示目前狀態提示，不改狀態。保留 ClickableObject 與 Collider，不直接操作背包、不實作 ICardDropSuccessHandler，依本次需求沿用 UnityEvent。
- Editor 接線：自畫像保持啟用的根物件掛 SelfPortrait、ClickableObject、Collider2D、CardDropTarget，指定同物件或既有單一子物件的 SpriteRenderer、Normal／Scared 兩張圖與 CardDropTarget。CardDropTarget.Accepted Card=既有 Fire，Consume On Success=true，On Success 只接 SelfPortrait.Scare()。ClickableObject.On Click 不另綁，介面自動派發；Collider Layer 包含於 Clickable Layers 與 Drop Target Layers。
- 僅新增上述遊戲腳本及更新進度；未修改共用系統、主線、Scene、Prefab、卡牌或美術。Burned 圖片保留且不使用，未新增動畫、粒子、進度保存或結局條件；新腳本 .meta 留待 Unity 匯入產生。
- 通過：全部遊戲端腳本以 Unity 2022.3.17f1 實際 UnityEngine、uGUI、TMP 與 .NET Standard 2.1 參考組件獨立編譯，忽略 Inspector 欄位 CS0649，其餘警告視為錯誤，輸出僅置系統暫存目錄。
- 未啟動 Unity／未建置。待驗證：Normal 初始圖與點擊提示、Fire 成功只消耗一張並換圖及提示、錯卡不消耗、Scared 無法再投放但仍可點擊、重複 Scare 無額外效果、初始 Scared 停用投放且不顯示成功提示、三段 Inspector 文字，以及缺 Renderer／Sprite 安全略過。

## 2026-11-27：投放成功介面通知與兩個 Atelier 謎題整合

- 新增 `Assets/Scripts/Interaction/ICardDropSuccessHandler.cs`，提供 OnCardDropSuccess(CardData)。與既有 ICardDropHandler 的驗證／套用入口分離，只接收已成功套用的卡牌通知。
- 修改 CardDropTarget：Awake 比照 ClickableObject，只快取同 GameObject 上實作新介面的 MonoBehaviour，不搜尋父子。成功時先處理當次卡牌消耗／持有確認，再依序通知存在且 isActiveAndEnabled 的 Handler，接著呼叫原有 On Success UnityEvent，最後沿用 finally 的背包 UI 通知與 processing 解鎖。事件、Handler 陣列與消耗設定於回呼前保存，傳入本次 cardData，不因接受條件改變或目標停用而更改本次消耗／略過後續 UnityEvent。例外沿用原本派發方式，不新增隔離機制；消耗後即使回呼拋出例外，finally 仍通知背包。
- 修改 AlchemyDevice 與 FinalPainting：各自實作 ICardDropSuccessHandler，OnCardDropSuccess 轉呼叫原有 ApplyAcceptedCard，保留原狀態、提示、動態接受／消耗設定、MemoryPigment 產出與 FinalPainting 延遲 OnCompleted，不修改其他謎題。
- 已唯讀確認目前儲存的 Atelier 中，FinalPainting 與其 CardDropTarget 同在 GameObject 88246727，AlchemyDevice 與其 CardDropTarget 同在 GameObject 94845099，均符合新同物件快取規則，不需搬動元件。
- **Editor 接線必做，尚未修改 Scene：** Atelier 兩個物件的 CardDropTarget.On Success 目前都仍綁定 ApplyAcceptedCard。測試前由使用者刪除 FinalPainting.ApplyAcceptedCard() 與 AlchemyDevice.ApplyAcceptedCard() 這兩筆狀態推進接線，避免 Interface 後再被 UnityEvent 推進一次。保留其他效果事件；其他場景的謎題沒有實作新介面，既有 UnityEvent 繼續使用。
- 未修改 Scene、Prefab、資產、ClickableObject、拖曳或其他謎題；新介面 .meta 留待 Unity 匯入產生。僅上述四個 C# 與本進度紀錄變更。
- 通過：全部遊戲端腳本以 Unity 2022.3.17f1 實際 UnityEngine、uGUI、TMP 與 .NET Standard 2.1 參考組件獨立編譯，忽略 Inspector 欄位 CS0649，其餘警告視為錯誤，輸出僅置系統暫存目錄。
- 未啟動 Unity／未建置。移除重複接線後待驗證：成功 Handler 先於 UnityEvent、停用 Handler 不執行、每次投放僅前進一階、錯卡不通知、MemoryPigment 正確消耗且 ArtistBrush 保留、AlchemyDevice 完成停用投放後 UnityEvent 仍執行且產出只一次、FinalPainting 延遲事件仍只一次、Handler 改變接受設定不影響當次，以及原有其他場景 UnityEvent 互動回歸。

## 2026-11-27：FinalPainting 最終主線畫作

- 新增 `Assets/Scripts/Interaction/FinalPainting.cs`，實作 IClickableEventHandler，沿用 AlchemyDevice 的 enum／單一 SpriteRenderer／動態接受卡牌寫法；PaintingState 為 Unfinished／Prepared／Completed，預設 Unfinished。Inspector 指定 Canvas Sprite Renderer、三張 Sprite、Memory Pigment、Artist Brush、Card Drop Target、五段指定預設提示，以及 On Completed、Completion Delay（預設 4 秒，最小 0）。
- Awake 僅依初始狀態刷新外觀與投放設定；初始 Completed 不啟動 Coroutine 或事件。Unfinished 接受並消耗 MemoryPigment，Prepared 接受但不消耗 ArtistBrush，Completed 停用投放並保留點擊與 Collider。缺必要參照時警告並停用投放，FinalPainting 不操作 CardInventory。
- CardDropTarget 新增 SetConsumeOnSuccess(bool)，並在 TryApplyCard 成功驗證後保存本次 shouldConsume；之後事件改變接受卡牌或消耗設定，不影響當次已決定的消耗。原有消耗成功才派發事件、最後通知 UI／解除 processing 的順序不變，Hover 與實際 Drop 仍共用 CanAccept；未修改 AlchemyDevice 或前兩房間功能。
- CardDropTarget.On Success 只綁一次 FinalPainting.ApplyAcceptedCard()：Unfinished→Prepared 更新外觀、改接受 ArtistBrush 並設不消耗，顯示加入顏料提示；Prepared→Completed 先換完整畫作、停用投放、顯示完成提示，再使用 WaitForSecondsRealtime 延遲後執行 OnCompleted。Completed 再呼叫直接返回，Coroutine 執行前記錄 completionInvoked，事件後不再存取可能被銷毀的畫作。
- OnClick 僅顯示當前狀態提示，不推進狀態；等待完成事件期間直接返回，避免覆蓋完成畫作提示。OnDisable 取消尚未執行的完成事件並停用投放，OnEnable 僅恢復對應狀態的投放條件，不重啟完成事件；停用或離開場景後不自動補播結局。
- 未修改 Scene、Prefab、卡牌資產、背包、HintMessageController、拖曳、美術或結局演出；新腳本 .meta 留待 Unity 匯入產生。

### Hierarchy 與 Inspector 接線

1. 保留 FinalPainting／Easel／Canvas 階層，FinalPainting 父物件掛新腳本。ClickableObject 只派發同物件的介面 Handler，因此將原 Canvas 上的 ClickableObject 移到父物件，移除子物件上的副本；父層查詢會讓 Canvas Collider 命中父物件的 ClickableObject，不必修改點擊系統。
2. Canvas 子物件保留 SpriteRenderer、BoxCollider2D、CardDropTarget，指定 Renderer 至 Canvas Sprite Renderer、CardDropTarget 至父物件的新腳本。指定三張 Sprite、MemoryPigment 與 ArtistBrush，State 可設 Unfinished／Prepared／Completed 測試初始設定。Collider Layer 同時包含於 Clickable Layers 與 Drop Target Layers。
3. Canvas 的 CardDropTarget.On Success 接父物件 FinalPainting.ApplyAcceptedCard()，僅一筆，不另綁消耗或狀態推進事件。Accepted Card 與 Consume On Success 都由初始化及狀態變化設定，初始 Unfinished 為 MemoryPigment／true，Prepared 為 ArtistBrush／false。
4. ClickableObject.On Click 不另綁 OnClick，介面已會派發；五段提示可自行調整，Completion Delay 預設 4。On Completed 本次可留空，未來接結局演出；初始化 Completed 或一般點擊均不觸發，只有正常 Prepared→Completed 後延遲執行一次。

### 檢查與待驗證

- 通過：全部遊戲端腳本以 Unity 2022.3.17f1 實際 UnityEngine、uGUI、TMP 與 .NET Standard 2.1 參考組件獨立編譯，忽略 Inspector 欄位 CS0649，其餘警告視為錯誤，輸出僅置系統暫存目錄。靜態確認消耗設定在 UnityEvent 前保存、Completed 防重複、初始狀態不啟動事件及等待期間點擊早退。
- 未啟動 Unity／未建置。待驗證：錯卡／反序不消耗、MemoryPigment 正確消耗一張且即使事件改 false 仍已移除、ArtistBrush 保留、綠勾隨狀態切換、三種初始狀態與缺參照保護、Canvas 子物件點擊交父層、完成圖立即顯示、延遲前 OnCompleted 不執行、等待期間連點不覆蓋提示且不重啟、Time.timeScale=0 仍準時執行、初始 Completed 不派發、停用／切場景取消等待，以及舊 CardDropTarget 使用與 AlchemyDevice 回歸。

## 2026-11-27：AlchemyDevice 煉金裝置

- 新增 `Assets/Scripts/Interaction/AlchemyDevice.cs`，實作 IClickableEventHandler，以 AlchemyState（Empty／Loaded／Completed）管理狀態，預設 Empty。Inspector 指定單一 SpriteRenderer、三張 Sprite、Raw Pigment／Fire CardData、Card Drop Target、Memory Pigment，以及五段使用者指定預設提示。沿用 GameUI.Instance.HintMessageController，不直接操作背包。
- 新增 `CardDropTarget.SetAcceptedCard(CardData)`，只寫入既有 acceptedCard，沒有更動驗證、消耗或 UnityEvent／背包通知順序。Hover 與正式投放繼續共用 CanAccept，新設定立即生效；其他場景不呼叫新方法時行為不變。
- AlchemyDevice.Awake 設定外觀與接受條件，未指定 CardDropTarget 時只找同物件。Empty 接受 RawPigment、Loaded 接受 Fire、Completed 設接受卡牌為 null 並停用投放元件；缺必要外觀／卡牌／目標／產出物參照時警告並停用投放。
- CardDropTarget.On Success 呼叫一次 ApplyAcceptedCard：Empty→Loaded 更新外觀與下一張接受卡牌並提示；Loaded→Completed 更新外觀、停用投放、啟用 MemoryPigment 並提示；Completed 直接返回。使用互斥分支，每次只前進一階段。保留既有先成功移除當次卡牌、再執行事件、最後通知 UI 並解除 processing 的流程。
- RefreshVisual 只換 Sprite；RefreshDropTarget 只設定接受條件與啟用狀態；OnClick 只依狀態顯示提示。MemoryPigment 只在 Awake 根據初始 Completed 顯示或在首次 Loaded→Completed 啟用，之後不因重複成功事件、點擊、換圖或重新啟用裝置而再生。
- 未修改 Scene、Prefab、CardData 資產、拖曳、背包、CollectibleItem、收集動畫或其他謎題；未實作 FinalPainting 等後續功能。新腳本 .meta 留待 Unity 匯入產生。

### Inspector 接線與 Collider

1. AlchemyDevice 根物件保持啟用，掛 AlchemyDevice、ClickableObject、Collider2D、CardDropTarget；子物件 Visual 放單一 SpriteRenderer，MemoryPigment 為獨立子物件並初始停用。指定所有 Inspector 參照，State 預設 Empty。
2. CardDropTarget 勾選 Consume On Success，On Success 只綁一次 AlchemyDevice.ApplyAcceptedCard()；Accepted Card 會在初始化及狀態變化時由裝置更新，不額外接 RemoveCard 或第二個推進事件。ClickableObject 的 On Click 不另綁 OnClick，介面自動派發。完成後保留根 Collider 與 ClickableObject。
3. MemoryPigment 自身掛 Collider2D、ClickableObject、CollectibleItem，CardData=MemoryPigment、Hide After Collect=true；設 Collider 世界 Z 小於根物件，例如根 Z=0、顏料 Z=-0.1，Collider 範圍僅涵蓋顏料，讓既有 OverlapPoint 優先命中並由子物件收集。Sprite Sorting Order 不影響 Physics2D 的 Z 選取規則。
4. SpiritLamp 沿用 CollectibleItem：Fire、Hide After Collect=false；RawPigment 使用對應 CardData、Hide After Collect=true。RawPigment／MemoryPigment 的 Can Discard 保持 false。Clickable Layers 包含可收集物及裝置 Collider 所在 Layer，Drop Target Layers 包含裝置 Collider Layer；美術與上述場景接線由使用者處理。
5. MemoryPigment 滿載收集失敗沿用既有背包提示與物件保留；成功才隱藏並播放收集動畫，不需特殊收集腳本。

### 檢查與待驗證

- 通過：全部遊戲端腳本以 Unity 2022.3.17f1 實際 UnityEngine、uGUI、TMP 與 .NET Standard 2.1 參考組件獨立編譯，忽略 Inspector 欄位 CS0649，其餘警告視為錯誤，輸出僅置系統暫存目錄。已靜態檢查 SetAcceptedCard 只改接受欄位、先消耗後事件的既有順序不變，以及產出物啟用未放入外觀刷新／點擊流程。
- 未啟動 Unity／未建置。待驗證：三種初始狀態及 Sprite、RawPigment→Fire 各消耗一張、錯卡與反序不消耗、Loaded 後綠勾改為 Fire、完成後不再投放、五段提示、顏料滿載保留／成功收集動畫／收集後反覆點擊不再生、重疊 Collider 優先收集子物件、缺必要參照停用投放，以及既有門／畫作／展示櫃投放回歸。

## 2026-11-25：PortalPainting 改用單一 SpriteRenderer

- 依使用者確認，PortalPainting 移除三個外觀 GameObject 欄位，改為 Sprite Renderer、Unfinished Sprite、Completed Sprite、Opened Sprite；RefreshVisual 依狀態換圖，不再切換外觀物件 Active。未指定 Renderer 或對應 Sprite 時保留原圖。
- 原狀態、初始設定、提示、Complete、On Enter 與 CardDropTarget 啟用／停用邏輯不變；未修改其他 C#、Scene 或 Prefab。Inspector 需重新指定單一子物件的 SpriteRenderer 與三張圖片；保留該子物件啟用，根 Collider 的範圍由使用者確認適合三張圖片，舊外觀物件由使用者在 Editor 整理。
- 全部遊戲端腳本以 Unity 2022.3.17f1 實際參考組件獨立編譯通過（忽略 Inspector 欄位 CS0649，其餘警告視為錯誤，輸出僅置系統暫存目錄）；未啟動 Unity，三種初始狀態及 Complete→點擊開門換圖、缺圖保留原圖待驗證。

## 2026-11-25：PortalPainting 畫作入口

- 新增 `Assets/Scripts/Interaction/PortalPainting.cs`，沿用現有外觀物件與 enum 寫法，實作 IClickableEventHandler；PaintingState 包含 Unfinished／Completed／Opened，Inspector 預設 Unfinished，Awake 根據狀態啟用對應外觀並同步 CardDropTarget.enabled。
- Complete 僅在 Unfinished 時切為 Completed、刷新外觀並顯示完成上色提示，之後重複呼叫無效果；不驗證或消耗卡牌。Card Drop Target 可由 Inspector 指定，未指定時只找同物件；Completed／Opened 停用投放元件，保留 Collider 供點擊。
- OnClick：Unfinished 僅提示；Completed 切為 Opened、刷新與提示，本次不進入；Opened 觸發 On Enter 後立即返回，不再存取可能被事件銷毀的物件。三個提示欄位均為 Inspector TextArea，預設為使用者指定內容，沿用 GameUI.Instance.HintMessageController.Show。
- Hierarchy：保持啟用的 PortalPainting 根物件掛 PortalPainting、ClickableObject、Collider2D、CardDropTarget，三個互為兄弟的外觀子物件分別指定 Unfinished Object／Completed Object／Opened Object，不要指定根物件；Card Drop Target 欄位指定根上的接收元件。Collider 所在 Layer 同時包含於 Clickable Layers 與 Drop Target Layers；根物件與 Collider 不隨外觀隱藏，確保完成後仍能點擊。
- CardDropTarget 接 Accepted Card=ArtistBrush，Consume On Success=false，On Success→PortalPainting.Complete()；不得額外接 RemoveCard 等消耗事件。既有非消耗路徑只確認背包持有，畫筆保留供第三房間使用；ClickableObject 的 On Click 不另接 OnClick，避免介面與事件重複呼叫造成同次開門又進入。
- On Enter 本次保持空白。未來 Atelier 建立並加入 Build Settings 後，可在根物件加既有 SceneTransitionTrigger，Scene Name=Atelier，再將 On Enter 接 SceneTransitionTrigger.Load()；畫作腳本不寫死房間名稱。
- 未修改其他 C#、Scene、Prefab、CardData 資產、UI 或轉場系統，未實作第三房間解謎；僅新增此腳本與更新進度，新腳本 .meta 留待 Unity 匯入產生。
- 通過：全部遊戲端腳本以 Unity 2022.3.17f1 實際 UnityEngine、uGUI、TMP 與 .NET Standard 2.1 參考組件獨立編譯，忽略 Inspector 欄位 CS0649，其餘警告視為錯誤，輸出僅置系統暫存目錄。
- 未啟動 Unity／未建置。待驗證：三種初始狀態對應外觀及投放啟用狀態、ArtistBrush 投放後仍保留且只首次 Complete 提示、完成後無法再投放、Unfinished 點擊提示、Completed 點擊只開門、Opened 再點才觸發 On Enter、三段自訂提示、缺外觀參照安全略過、事件停用／銷毀物件不造成後續存取。

## 2026-11-25：CardInventory Inspector 開發測試工具

- 新增 `Assets/Editor/CardInventoryEditor.cs`，使用 CustomEditor(typeof(CardInventory)) 與 DrawDefaultInspector 保留 Script、Max Capacity、Inventory Full Message 及未來序列化欄位；下方新增 Debug Tools、Card Data ObjectField、Add Card。選擇卡牌只保存在 Editor 類別私有暫存欄位，不新增背包序列化資料，新增後也不清空選擇。
- Add Card 僅在 Application.IsPlaying(inventory.gameObject) 且已指定 CardData 時啟用，避免操作非 Play Mode 物件或 Project Prefab。每次呼叫現有 TryAddCard(cardData)，沿用容量限制與 Changed 更新 UI，不直接修改集合、不播放收集動畫；加入失敗時將背包共用 InventoryFullMessage 輸出為 Console Warning。
- Editor 資料夾確保工具不納入正式遊戲組件；未修改其他 C#、Scene、Prefab、CardData 資產或正式流程。新腳本及 Editor 資料夾的 .meta 留待 Unity 匯入產生。
- 使用：直接從 Atelier（或任一測試場景）進入 Play，選取保留下來的 GameData 子階層 CardInventory，Card Data 指定 ArtistBrush 資產，按 Add Card；背包展開時立即刷新，收合時下次展開顯示新卡。需要場景中已有可用的 GameData／GameUI 測試配置。
- 通過：遊戲端全部腳本與新 CustomEditor 分別編譯為獨立組件，使用 Unity 2022.3.17f1 實際 UnityEngine、UnityEditor、uGUI、TMP 與 .NET Standard 2.1 參考組件；遊戲端忽略 Inspector 欄位 CS0649，其餘警告視為錯誤，Editor 組件所有警告視為錯誤，輸出僅置系統暫存目錄。
- 未啟動 Unity／未建置。待驗證：原 Inspector 欄位保留、非 Play／Card Data=None 按鈕停用、Play 新增 ArtistBrush 正確更新卡牌欄、不播放動畫、連續新增重複卡保留選擇、滿載拒絕且張數不變、正式建置不含 Editor 工具。

## 2026-11-24：移除轉場元件的 Canvas 攝影機補綁

- 依使用者指示，從 SceneTransitionController 移除 RefreshCanvasCameras、全部三處呼叫及只負責該呼叫的 Start；轉場元件不再修改 Canvas.worldCamera。保留 sceneLoaded 訂閱與新場景 EventSystem 導航鎖定，其他淡化、載入及互動防護流程不變。
- 未修改 Scene、Prefab 或其他腳本。全部專案腳本以 Unity 2022.3.17f1 實際參考組件獨立編譯通過（忽略 Inspector 欄位 CS0649，其餘警告視為錯誤，輸出僅置系統暫存目錄），並確認轉場腳本已無攝影機補綁程式；未執行 Unity，實際轉場待 Play Mode 驗證。

## 2026-11-24：共用場景切換與黑幕轉場

- 新增 `Assets/Scripts/UI/SceneTransitionController.cs`：放在 GameUI 子階層，提供 LoadScene(string)、唯讀 IsTransitioning；不另建 Singleton。先驗證名稱、Application.CanStreamedLevelBeLoaded、保持啟用的 Overlay Canvas／Image／CanvasGroup 與 Raycast Target，無效時不上鎖、不進黑幕。
- 有效要求立即設定轉場狀態與 BlocksRaycasts，取消 GameUI 下的卡牌 Ghost、CardView 手勢與 ScrollRect 捲動，暫停 EventSystem 導航並清除選取；黑幕使用 unscaledDeltaTime 由 0 到 1，LoadSceneAsync(Single) 完成後由 1 到 0，預設各 0.5 秒、可設為 0。重複要求忽略；載入啟動拋例外或回傳 null 時淡回原場景，finally 清除 Alpha／阻擋／轉場狀態並還原仍存活 EventSystem 的導航設定。
- 新場景載入及直接進入 Play 時，為 GameUI 下非 Overlay 且缺少攝影機的 Canvas 指定 Camera.main，保留仍有效的自訂 Camera；轉場期間新建立的 EventSystem 也暫停導航。OnDisable 停止 Coroutine 並清理黑幕／鎖定；已啟動的非同步載入不能取消，轉場元件與 GameUI 必須保持啟用。
- 新增 `Assets/Scripts/Interaction/SceneTransitionTrigger.cs`：Inspector 保存 Scene Name，無參數 Load() 透過 GameUI.Instance.SceneTransitionController 呼叫，避免引用場景重複 UI 副本。
- 修改 GameUI，沿用 GetData<T>() 新增 SceneTransitionController 公開唯讀入口；修改 DoorController 新增 On Enter UnityEvent，只有 Opened 狀態再次點擊才觸發。原 On Opened、Unlock、Open 與 Sprite／提示順序不變。
- 修改 PointerInputController：轉場期間拒絕點擊、場景／UI 投放查詢與 Hover，自訂游標恢復預設；CardDragController 拒絕開始拖曳與投放查詢；CardView 拒絕新的捲動／拖曳，收到既有拖曳或放開事件時取消而不投放。未修改卡牌資料、持有清單或目標消耗規則。
- 未修改 Scene、Prefab、Build Settings、Gallery 解謎、美術、GameData 重複保護或背包。既有 CardCollectionEffect 沿用其場景切換清理；背包繼續由 DontDestroyOnLoad 的 GameData 保留。新腳本 .meta 留待 Unity 匯入產生。

### Editor 接線（由使用者操作）

1. 將 Canvas - Transition 放在 GameUI Prefab 子階層並掛 SceneTransitionController；Render Mode=Screen Space - Overlay，巢狀 Canvas 開啟 Override Sorting，Sorting Order 高於所有既有 Canvas（例如 100），保留 GraphicRaycaster。Canvas 與控制元件保持啟用。
2. 子物件 FadeOverlay：全畫面 Stretch、四邊距離 0、黑色 Image（圖片 Alpha=1、Raycast Target 開啟）與 CanvasGroup。CanvasGroup Alpha=0、Blocks Raycasts=false，指定給 Controller 的 Fade Overlay；Fade Out／Fade In Duration 預設各 0.5 秒。不應有父層 CanvasGroup 阻止黑幕 Raycast。
3. 門掛 SceneTransitionTrigger，Scene Name=Gallery；DoorController.On Enter 接同物件的 SceneTransitionTrigger.Load()。On Opened 不接場景切換，確保開門後再點一次才進房。
4. Build Settings 的 Scenes In Build 目前為空，加入並勾選 Lobby（0）與 Gallery（1）。GameUI.prefab 根目前為 EditorOnly，Lobby 的正式 GameUI 實例需覆寫為 Untagged，否則建置被剝除；Gallery 保留 EditorOnly 測試副本。GameData 同樣保持 Lobby 正式、後續場景測試副本的既有安排。
5. 保留每個房間的 MainCamera、PointerInputController 與 EventSystem；更新 GameUI Prefab 後確認 Gallery 測試副本也有轉場元件。不要關閉或另建第二個共用 GameUI／GameData。

### 檢查與待驗證

- 通過：全部最終專案腳本以 Unity 2022.3.17f1 實際 UnityEngine、uGUI、TMP 與 .NET Standard 2.1 參考組件獨立編譯，忽略 Inspector 欄位 CS0649，其餘警告視為錯誤；輸出僅置系統暫存目錄。靜態檢查場景驗證先於上鎖、重複觸發防護、輸入入口拒絕、Ghost 清理及 finally 還原。
- 未啟動 Unity／未建置，不宣稱轉場互動已通過。待驗證：Lobby 解鎖→開門不切場景→再次點擊淡出／載入 Gallery／淡入；黑幕全畫面與排序、淡出及淡入期間點擊／卡牌使用／UI／導航都不可操作；轉場前已有拖曳或捲動時清理；連點只切一次；錯誤名稱或未加入 Build Settings 時不黑屏；Time.timeScale=0、淡化時間 0；背包資料與容量跨場景保留；Gallery 直接 Play 可用、共用 Canvas Camera 正確、新場景 EventSystem 正常恢復、轉場後無黑幕或 Raycast 殘留。

## 2026-11-24：展示櫃狀態與顯示切換

- 新增 `Assets/Scripts/Interaction/DisplayCabinet.cs`，沿用目前 MysteryPainting 的架構：私有 CabinetState enum（Closed／Opened）、Inspector State 預設 Closed、Closed Object／Opened Object 外觀參照；Awake 呼叫 RefreshVisual，Open 僅首次切至 Opened 時更新顯示，未指定外觀安全略過。沒有 Editor 自動執行或修改場景的回呼。
- 開啟後防止重複投放的方式與 MysteryPainting 一致：接收 CardDropTarget 與 Collider2D 放在 Closed 外觀子階層，開啟停用 closedObject 時一併停用；初始 Opened 也不接受投放。根物件與 Opened 外觀不另掛接收 AncientEmblem 的元件。DisplayCabinet 不處理卡牌驗證或消耗。
- Inspector：保持啟用的展示櫃根物件掛 DisplayCabinet，兩個互為兄弟的外觀子物件分別指定 Closed Object、Opened Object，不要指定根物件自身；Closed 階層 CardDropTarget 的 Accepted Card 設 AncientEmblem、Consume On Success 開啟、On Success 接根物件的 DisplayCabinet.Open()。Collider 所在 Layer 須包含在既有 Drop Target Layers。
- 未修改 MysteryPainting、CardData、CardInventory、拖曳、丟棄、UI、Scene、Prefab 或美術；不建立櫃內道具或共用基底類別。新腳本 .meta 留待 Unity 匯入產生。
- 通過：全部專案腳本以 Unity 2022.3.17f1 實際 UnityEngine、uGUI、TMP 與 .NET Standard 2.1 參考組件獨立編譯，忽略 Inspector 欄位 CS0649，其餘警告視為錯誤；輸出僅置系統暫存目錄。
- 未執行 Unity／未建置。待驗證：初始 Closed／Opened 正確覆蓋 Hierarchy 原 Active 設定、AncientEmblem 成功投放消耗一張並開櫃、重複 Open 無額外效果、開啟後不再接受與消耗卡牌，以及未指定外觀不拋空值錯誤。

## 2026-11-22：背包滿載提示集中設定

- 將 Inventory Full Message 從 CollectibleItem 移至 CardInventory，預設仍為「背包已滿」，並提供唯讀 InventoryFullMessage。所有收集物改讀同一個背包訊息，再沿用原有 HintMessage 顯示流程；容量、加入結果、動畫與事件順序不變。
- Inspector 改在 GameData 子階層的 CardInventory 統一調整文字，不再逐一設定收集物；未修改 Scene 或 Prefab，原先收集物上的自訂訊息不再使用。
- 全部專案腳本以 Unity 2022.3.17f1 實際參考組件獨立編譯通過，忽略 Inspector 欄位 CS0649，其餘警告視為錯誤；輸出僅置系統暫存目錄。未執行 Unity，Inspector 欄位與滿載提示待 Play Mode 驗證。

## 2026-11-22：神祕畫作狀態與顯示切換

- 新增 `Assets/Scripts/Interaction/MysteryPainting.cs`：MonoBehaviour、PaintingState enum（Dark／Revealed），Inspector State 預設 Dark，指定 Dark Object 與 Revealed Object。Awake 依設定狀態呼叫 RefreshVisual，分別 SetActive 控制兩種外觀；Reveal 僅首次 Dark→Revealed 時更新，重複呼叫直接返回。外觀未指定時安全略過，沒有 Editor 自動執行或 OnValidate 場景修改。
- 已確認 CardDropTarget 成功事件是在移除卡牌成功之後呼叫，CanAccept 包含 isActiveAndEnabled；事件停用目標後仍可由 finally 正常通知背包。無需修改 CardDropTarget，也不在 MysteryPainting 加入卡牌判斷或消耗。
- 建議接線：保持啟用的 MysteryPainting 根物件掛新腳本，其下放互為兄弟的 Dark／Revealed 外觀物件，分別指定至兩欄，不要把根物件自身指定為外觀。Dark 子階層放 CardDropTarget 與其接收 Collider2D（可同物件或 Collider 在其子階層），Accepted Card 指定 Fire、Consume On Success 開啟，On Success 指定根物件 MysteryPainting.Reveal()。
- 揭露時 Dark Object 整組停用，連同接收元件與 Collider 停用，自然不再消耗 Fire；初始 State=Revealed 同樣成立。Revealed 外觀不要再掛接受 Fire 的 CardDropTarget。若接收元件保留在根物件，亦可在 On Success 另接 CardDropTarget.enabled=false，但初始 Revealed 仍需另外正確配置其停用狀態；優先採前述 Dark 子階層方式。
- 未修改 Gallery、Scene、Prefab、美術、CardData、背包、拖曳或 UI；未實作 AncientEmblem 收集。僅新增腳本與更新進度，新腳本 .meta 留待 Unity 匯入產生。
- 通過：全部專案腳本以 Unity 2022.3.17f1 實際 UnityEngine、uGUI、TMP 與 .NET Standard 2.1 參考組件獨立編譯，忽略 Inspector 欄位 CS0649，其餘警告視為錯誤；輸出僅置系統暫存目錄。
- 待驗證（未啟動 Unity／未建置）：初始 Dark／Revealed 覆蓋 Hierarchy 原 Active 設定、Fire 成功投放只消耗一張並換組顯示、重複 Reveal 無額外效果、揭露後無法再次命中消耗 Fire、初始 Revealed 不接受 Fire，以及缺少外觀參照不發生空值錯誤。

## 2026-11-21：垃圾桶 UI 改用共用拖曳實例

- 修改 `Assets/Scripts/UI/CardDiscardUIController.cs`：移除 Inspector Card Drag Controller 欄位，在 LateUpdate 從 GameUI.Instance.CardDragController 取得目前共用拖曳控制器；Inspector 只需指定 Discard UI。GameUI 或拖曳控制器不存在時隱藏垃圾桶，其他顯隱條件與更新順序保持原樣。
- 未修改 Scene、Prefab 或其他遊戲功能。全部專案腳本以 Unity 2022.3.17f1 實際參考組件獨立編譯通過（忽略 Inspector 欄位 CS0649，其餘警告視為錯誤，輸出僅置系統暫存目錄）。未啟動 Unity，拖曳顯隱與共用實例切換待 Play Mode 驗證。

## 2026-11-21：卡牌丟棄與垃圾桶 UI 接收

- 修改 `Assets/Scripts/Cards/CardData.cs`：新增 Inspector Can Discard，預設 false，提供唯讀 CanDiscard。與重複收集設定分離，不影響一般卡牌使用或消耗。未修改既有 CardData 資產，由使用者指定 Fire=true、OldKey／AncientEmblem=false。
- 新增 `Assets/Scripts/Interaction/CardDiscardTarget.cs`：沿用 ICardDropHandler；CanAccept 只判斷啟用、處理鎖、非空與背包持有，不檢查 CanDiscard。TryApplyCard 才檢查 CanDiscard；不可丟棄時透過既有 HintMessage 顯示可調整的 Cannot Discard Message（預設「此卡片無法丟棄」），不修改背包；可丟棄時用 TryRemoveCard 移除一筆並沿用 Changed 更新 UI。處理鎖避免通知期間回呼重入，不銷毀 CardData。
- 新增 `Assets/Scripts/UI/CardDiscardUIController.cs`：Inspector 指定 Card Drag Controller 與 Discard UI，讀取既有 IsDragging／DraggedCard.CanDiscard，僅拖曳可丟棄卡牌時顯示。Awake／OnDisable 隱藏；Controller 必須在垃圾桶階層之外保持啟用，程式檢查並拒絕將自身或祖先設為隱藏目標。
- 顯隱在 LateUpdate 進行，不訂閱或額外保存拖曳狀態；EndDrag 先清理 Ghost／狀態，再執行接收者，最後才更新垃圾桶顯隱。DefaultExecutionOrder(-100) 讓該元件的 LateUpdate 早於 PointerInputController 的游標更新，避免同幀游標與垃圾桶顯示落差。
- 修改 `PointerInputController`：公開 TryGetUIHit，共用原 EventSystem.RaycastAll 與 GraphicRaycaster 判斷，回傳最上層阻擋場景的 UI；原 IsOverUI 轉呼叫此方法。
- 修改 `CardDragController`：Hover／Drop 共用目標搜尋，先檢查最上層 UI 本身與父層的 ICardDropHandler；UI 無接收者時阻擋、不穿透。沒有 UI 才沿用既有 Physics2D、Drop Target Layers 與場景接收流程。沒有 IDropHandler 第二入口，不會重複丟棄。ICardDropHandler 僅更新註解以涵蓋 UI，方法簽章不變。
- 未修改 CardInventory、CardDropTarget、收集動畫、Gallery、游標素材、Scene 或 Prefab；新腳本 .meta 留待 Unity 匯入產生。

### Inspector 接線（由使用者操作）

1. 在既有 GameUI Canvas 中放一個垃圾桶 UI Image 作佔位，Raycast Target 開啟，掛 CardDiscardTarget，不需要 Collider2D 或 Button 事件；保留 Canvas GraphicRaycaster 及 EventSystem。不要讓透明全畫面 Image 遮住垃圾桶。
2. 在保持啟用的 Canvas 或獨立兄弟物件掛 CardDiscardUIController，指定共用 CardDragController 與垃圾桶 GameObject；垃圾桶不要放在收合時整組停用的 TrayBody 下，以免拖曳期間無法顯示。
3. Fire 的 CardData 勾選 Can Discard，OldKey 與 AncientEmblem 保持 false；這些資產本次未自動修改。Cannot Discard Message 可保留預設。
4. 指向有效垃圾桶沿用既有 CUR_CardUsable，不新增游標欄位；垃圾桶在可丟棄卡牌拖曳時顯示，在不可丟棄卡牌／結束／取消時隱藏。若其他配置讓不可丟棄卡牌命中啟用垃圾桶，Hover 仍顯示勾勾，實際放開顯示拒絕提示且不移除。

### 檢查與待驗證

- 通過：全部專案腳本以 Unity 2022.3.17f1 實際 UnityEngine、uGUI、TMP 與 .NET Standard 2.1 參考組件獨立編譯，忽略 Inspector 欄位 CS0649，其餘警告視為錯誤，輸出僅置系統暫存目錄。已靜態檢查 UI 優先與不穿透、Hover 不檢查 CanDiscard、實際 Drop 防護、只移除一筆，以及先清理 Ghost 再執行接收者的順序。
- 未執行 Unity 或建置。待驗證：Fire 拖曳顯示垃圾桶、Hover 勾勾、丟棄只少一張且容量釋出；OldKey／AncientEmblem 不顯示垃圾桶；手動讓垃圾桶可見時受保護卡牌投放拒絕與提示；一般 UI／對話遮擋不穿透、原場景投放正常；結束／取消／收合背包／失焦／切場景後無 Ghost 殘留且垃圾桶隱藏；手機拖放與 Canvas 縮放配置。

## 2026-11-21：卡牌背包容量限制

- 修改 `Assets/Scripts/Cards/CardInventory.cs`：新增 Inspector Max Capacity，預設 13、最小 1；公開唯讀 Count、MaxCapacity、IsFull。容量直接使用 cards.Count 計算，重複卡每張各占一格，不額外維護已使用容量。
- 新增 bool TryAddCard(CardData, bool notifyChanged = true)，null 或容量已滿時回傳 false，不修改背包也不派發 Changed；成功時依原 notifyChanged 參數決定通知。兩個原有 void AddCard 入口保留並轉呼叫 TryAddCard，Inspector 事件相容且不能繞過容量限制。移除與消耗方法保持原樣，移除後立即釋出容量；調低容量不刪除現有卡牌，只阻擋新增。
- 修改 `Assets/Scripts/Interaction/CollectibleItem.cs`：先呼叫 TryAddCard(cardData, false)，成功後才進入 collecting、啟動 CardCollectionEffect、依 HideAfterCollect 隱藏與派發 OnCollected；失敗時不鎖定、不啟動效果、不隱藏或派發收集事件。滿載提示使用既有 GameUI.Instance.HintMessageController.Show，Inspector 新增 Inventory Full Message，預設「背包已滿」。缺少 UI 不影響容量限制。
- 維持資料立即加入、動畫完成／取消後才通知 UI；效果不存在或無法啟動時，沿用立即通知與解除收集中狀態。Fire 等 HideAfterCollect=false 物品在有空位時仍可重複收集。
- 已確認目前腳本外部加入入口只有 CollectibleItem，cards.Add 仍集中於 TryAddCard。未修改 CardData、CardCollectionEffect、CardDropTarget、拖曳操作、卡牌 UI 排版、Gallery、Scene 或 Prefab；未實作丟棄。
- Inspector：由使用者在 GameData 子階層 CardInventory 設定 Max Capacity（預設 13），各 CollectibleItem 可設定 Inventory Full Message；不需新增提示 UI 或事件接線。
- 通過：所有專案腳本以 Unity 2022.3.17f1 實際 UnityEngine、uGUI、TMP 與 .NET Standard 2.1 參考組件獨立編譯，忽略 Inspector 欄位 CS0649，其餘警告視為錯誤；輸出僅置系統暫存目錄。已靜態檢查加入入口、失敗早退與原 UI 通知流程。
- 待驗證（未啟動 Unity／未建置）：重複 Fire 填至第 13 張、第 14 次顯示可調整的滿載提示且不播放動畫；一次性物品滿載時不隱藏；成功消耗一張後可重新收集；無動畫元件時立即顯示新卡；既有 AddCard 入口同樣受限、空資料不通知、調低容量保留現有卡牌、收集效果並行時總數不超限。

## 2026-11-20：卡牌有效投放游標

- 修改 `PointerInputController`：新增 Card Usable Cursor（Texture2D）、Card Usable Hotspot（Vector2），以 Default／Magnifier／CardUsable 三種狀態管理游標，只在狀態改變時呼叫 Cursor.SetCursor。拖曳期間只顯示有效投放游標或預設游標；結束／取消後於 LateUpdate 恢復一般 Hover。缺圖片回退預設，手機與觸控不執行 Hover。
- 修改 `ICardDropHandler` 與 `CardDropTarget`：新增無副作用的 CanAccept(CardData)，共用啟用狀態、processing 防重入、卡牌配對、背包存在及實際持有判斷；TryApplyCard 先檢查 CanAccept，仍保留正式移除結果檢查與原有成功事件、背包通知順序。Hover 不修改資料或派發事件。
- 修改 `CardDragController`：新增 CanDropAt 供游標查詢；Hover 與正式 Drop 共用 TryGetDropReceiver、Drop Target Layers、既有 TryGetSceneHit 的 UI／攝影機／世界座標與 Z 命中規則。從命中 Collider 本身向父層找第一個啟用的 ICardDropHandler，不搜尋其他子分支；同一目標拒絕卡牌時不另找其他接收者。
- Cursor.SetCursor 仍只由 PointerInputController 呼叫。未修改卡牌 Ghost、收集、消耗數量規則、成功事件、Gallery 流程、Scene、Prefab 或圖片匯入設定。
- Inspector：CUR_CardUsable 目前仍為 Sprite 匯入設定，由使用者改為 Texture Type = Cursor 後 Apply，再指定 PointerInputController.Card Usable Cursor 與圖片範圍內、從左上角起算的 Card Usable Hotspot；Drop Target Layers 應包含 Collider 所在物件的 Layer。保留原 Magnifier Cursor 與 Cursor Hotspot。
- 通過：全部專案腳本以 Unity 2022.3.17f1 實際 UnityEngine、uGUI、TMP 與 .NET Standard 2.1 參考組件獨立編譯；忽略 Inspector 欄位 CS0649，其餘警告視為錯誤，輸出僅置系統暫存目錄。
- 待驗證（未啟動 Unity／未建置）：OldKey 拖至接受目標時換圖、錯卡／空白／UI 遮擋／停用目標／背包已無卡時預設游標、Collider 子物件與父層目標、結束／取消後一般 Hover 恢復、缺游標圖回退、消耗一張及事件順序維持、場景切換／失焦清理、手機既有拖放互動。

## 2026-11-20：場景互動游標

- 修改 `Assets/Scripts/Interaction/PointerInputController.cs`，新增 Inspector 欄位 Magnifier Cursor（Texture2D）與 Cursor Hotspot（Vector2）。有效場景目標顯示放大鏡，移出、UI 遮擋、目標停用、拖曳卡牌或失焦時恢復預設；未指定圖片時維持預設。
- 在 LateUpdate 讀取既有 GameUI.Instance.CardDragController.IsDragging，卡牌拖曳優先於一般 Hover；手機平台、有觸控或無滑鼠時不做 Hover。每幀判斷目標，但只有狀態改變才呼叫 Cursor.SetCursor；停用控制器、失焦或暫停時解除自訂游標。
- 新增私有 TryGetClickable，點擊與 Hover 共用既有 TryGetSceneHit、UI 遮擋及 Z 最小命中規則，從命中 Collider 找自己或最近父層的 ClickableObject，再檢查 isActiveAndEnabled；停用目標不穿透。沒有修改 ClickableObject 的 Handler／UnityEvent 順序，也沒有修改卡牌投放規則。
- 未新增 Script、游標素材或管理系統；未修改 Scene／Prefab。未來卡牌互動游標可由目前的拖曳優先分支擴充，本次未實作 CardDropTarget Hover。
- Inspector：由使用者將放大鏡 Texture2D 的 Texture Type 設為 Cursor，綁定 Magnifier Cursor，設定圖片左上角起算且位於圖片範圍內的 Hotspot；Clickable Layers 必須包含 Collider 所在物件的 Layer。
- 通過：所有專案腳本以 Unity 2022.3.17f1 實際 UnityEngine、uGUI、TMP 與 .NET Standard 2.1 參考組件獨立編譯，忽略 Inspector 欄位 CS0649，其餘警告視為錯誤；輸出僅置系統暫存目錄。
- 待驗證（未啟動 Unity／未建置）：Inspector 綁定與實際圖片／Hotspot、父層 ClickableObject 的點擊與 Hover 一致、靜止滑鼠下停用元件或物件、UI 遮擋、重疊 Z、拖曳及結束後恢復、移出視窗／失焦／停用控制器／切場景後游標清理，以及手機原有觸控互動。

## 2026-11-19：門提示文字改由 Inspector 設定

- DoorController 新增序列化 TextArea 欄位 Locked Message、Unlocked Message、Opened Message，預設分別為「門鎖住了」「門解鎖了」「門打開了」。
- 原有三處提示改讀對應欄位；門狀態、重複呼叫保護、Sprite 與 OnOpened 順序不變。未修改 Scene 或 Prefab。
- 已靜態檢查三處欄位對應；Inspector 自訂文字與 Unity 顯示待驗證。

## 2026-11-19：共用 HintMessage 提示與門狀態訊息

- 新增 `Assets/Scripts/UI/HintMessageController.cs`：公開 Show(string message)、Hide()，TextMeshProUGUI 顯示短提示，預設淡入 0.2 秒／停留 2 秒／淡出 0.3 秒，可於 Inspector 調整；使用 Time.unscaledDeltaTime，時間為 0 時直接跳過對應段。
- 保留一個 Coroutine 參照，Show 先停止舊動畫並立即替換文字、從透明重新播放，不排佇列；Hide 停止動畫、清空文字並歸零 alpha。物件保持啟用，不用 SetActive 控制顯隱；空白訊息等同 Hide。
- 初始化及 Show 時關閉 Message Text.raycastTarget；OnDisable 隱藏並解除 activeSceneChanged 訂閱，作用中場景切換時 Hide，避免前場景提示殘留。
- 修改 GameUI：透過既有 GetData<HintMessageController>() 搜尋自身子階層，提供公開唯讀 HintMessageController 屬性，沿用 DontDestroyOnLoad 實例管理。
- 修改 DoorController：點鎖門顯示「門鎖住了」；首次 Unlock 換圖後顯示「門解鎖了」；首次 Open 設定狀態與換圖後顯示「門打開了」，最後才執行 OnOpened；Opened 點擊不顯示文字。重複 Unlock／Open 不重播提示。保留所有既有序列化欄位、Sprite 邏輯、Unlock／Open 介面與 OnOpened 參照。
- 門不再呼叫 DialoguePanelController；缺 HintMessage 或 Message Text 的顯示錯誤不阻止門狀態與 OnOpened。未修改 CardInventoryPanel、CardCollectionEffect、CardDragController 或 DialoguePanelController。

### Editor 接線與布局（由使用者操作）

1. 沿用既有 Canvas - Hint／HintMessage，不必新增 Canvas。HintMessage 上加 HintMessageController，Message Text 綁定同物件的 TextMeshProUGUI，三個時間可保留預設。
2. 保持 Controller 與文字物件啟用，程式會在 Awake 清空並隱藏；不要用停用整個物件作初始隱藏。文字 Raycast Target 在 Inspector 也建議關閉，不增加全畫面阻擋圖。
3. Canvas - Hint 保持 Screen Space Overlay，Canvas Scaler 建議 Scale With Screen Size、1920x1080；文字採底部水平 Stretch Anchor，試排到卡牌欄上方（例如底部往上約 380，實際依欄高／字級確認）。Canvas 排序高於卡牌欄，確認繁體中文字型及縮放後文字範圍。
4. 將現有場景新增的 Hint Canvas／Controller 整合進共用 GameUI Prefab，保留所有參照在 Prefab 內，讓其他場景直接測試也有提示。由使用者在 Editor 操作，本次未修改 Scene 或 Prefab。
5. DoorController 不需另綁 HintMessage，也不需在 UnityEvent 額外接提示；CardDropTarget 仍接 Unlock()。外部程式可透過 GameUI.Instance.HintMessageController.Show(message) 使用。

### 檢查與待驗證

- 通過：全部專案腳本一起以 Unity 2022.3.17f1 實際 UnityEngine、uGUI、TMP、SceneManagement 及 .NET Standard 2.1 參考組件獨立編譯；忽略 Inspector 欄位 CS0649，其餘警告視為錯誤，輸出僅置系統暫存目錄。
- 未測（Editor）：初始隱藏、淡入／停留／淡出時長、三段各設為 0、新訊息分別打斷淡入／停留／淡出時不被舊流程清掉、Show 空白及 Hide 立即清除、停用再啟用後可重播、Time.timeScale=0 正常播放、提示區不攔截點擊／拖曳。
- 未測（整合）：上鎖提示→鑰匙解鎖提示→點擊開門提示→Opened 點擊無新提示；Unlock／Open 重入不重播；OnOpened 停用／銷毀門仍安全；GameUI 跨場景保留、切場景清掉舊提示、由其他場景直接啟動仍取得正確 Controller。
- 未啟動 Unity、未建置；未新增 Canvas、修改 Scene／Prefab／套件。視覺位置、繁體字與實際時序需使用者接線後驗證。

## 2026-11-18：第 40 步「開門狀態與事件」

- 修改既有 DoorController，保留 spriteRenderer／lockedSprite／unlockedSprite、Unlock() 及 .meta；新增 openedSprite、onOpened（Inspector：Opened Sprite、On Opened）與公開唯讀 IsOpened，初始仍為上鎖。
- Open() 僅已解鎖且未開啟時有效，先設定 IsOpened=true、更新 Sprite，再呼叫 On Opened，事件之後不再存取門。重複 Open() 不重複事件，已開門時 Unlock() 不退回解鎖圖片。
- OnClick：Locked 顯示「門鎖住了」；Unlocked 直接呼叫 Open()，不依賴文字面板才能開門；Opened 顯示「門已經打開了」。使用既有 GameUI 與 ShowText API，不新增 UI。
- UpdateSprite 優先選開門圖；缺少對應 Sprite 或 Renderer 時保留原圖，不改變狀態判斷或造成空值存取。
- Inspector 操作：使用者將 OBJ_OpenedDoor 的 Sprite 指定至 Opened Sprite；CardDropTarget.On Success 仍只接原本 Unlock()，On Opened 可留空，本次不接場景切換。
- 通過：全部專案腳本一起以 Unity 2022.3.17f1 實際參考組件獨立編譯（忽略 Inspector 欄位 CS0649，其餘警告視為錯誤）。未修改 Scene、Prefab、CardDropTarget 或美術。
- 未測（Editor）：上鎖時 Open 無效、解鎖後點擊開門與換圖、再次點擊文字、重複 Open／Unlock 事件一次且不退回狀態、未指定開門圖、On Opened 重入／停用／銷毀物件。未啟動 Unity 或建置，不宣稱實機通過。

## 2026-11-18：文字面板標題區顯隱

- DialoguePanelController 新增可在 Inspector 指定的 Title Panel（GameObject）；ShowText 標題為 null、空字串或空白時，連同標題文字一起隱藏，有標題時恢復顯示。
- 未指定 Title Panel 時維持原本只切換標題文字的行為，不新增必填限制。Title Panel 應只包住標題區，不包含 ContentText 或 CloseButton。
- 未修改 Scene／Prefab，由使用者將標題區根物件拖入新欄位。Unity Editor 的空標題／有標題往返顯示仍待驗證。

## 2026-11-18：第 39 步「門的解鎖狀態、對話與 Sprite」

- 新增 `Assets/Scripts/Interaction/DoorController.cs`，實作 IClickableEventHandler.OnClick。私有 isUnlocked 預設 false；Awake 更新上鎖外觀，公開 Unlock() 設為解鎖並更新外觀，重複呼叫不重複執行其他效果。
- Inspector 提供 Sprite Renderer、Locked Sprite、Unlocked Sprite。Renderer 或對應 Sprite 未指定時保留原圖，不影響狀態。沒有自動搜尋 Renderer、動畫或切場景。
- OnClick 經 GameUI.Instance.DialoguePanelController 呼叫 ShowText(string.Empty, content)，上鎖顯示「門鎖住了」，解鎖顯示「門已經解鎖了」；面板不存在時提示錯誤並返回。
- 操作：由使用者在 LockedDoor 根物件加 DoorController、ClickableObject（若尚未加入），與 BoxCollider2D／CardDropTarget 同物件；Sprite Renderer 綁定門的子物件 SpriteRenderer，兩張圖指定對應 Sprite。ClickableObject 會於 Awake 自動快取 Handler，無須額外在 On Click 綁定 OnClick。
- CardDropTarget.On Success 拖入 LockedDoor，選 DoorController.Unlock()；不另外接換圖或移除卡牌事件。未修改 CardDropTarget、消耗規則、Scene 或 Prefab。
- 通過：全部專案腳本一起以 Unity 2022.3.17f1 實際參考組件獨立編譯，忽略 Inspector 欄位 CS0649，其餘警告視為錯誤。
- 未測（Editor）：初始上鎖圖、點門上鎖文字、OldKey 配對消耗後換解鎖圖、再次點門解鎖文字、重複 Unlock、缺 Renderer／任一 Sprite 時不出現空值錯誤。未啟動 Unity 或建置。
- 限制：Unlock 不顯示額外訊息、不切場景；重複呼叫安全不代表 CardDropTarget 阻止再次消耗鑰匙，本次不自動停用投放元件。

## 2026-11-18：Scene 視窗選取根物件

- 新增 `Assets/Scripts/Utilities/SelectionRoot.cs`，以 Unity SelectionBase 標記根物件，不增加執行期更新或遊戲互動邏輯。
- 使用者將元件掛在 LockedDoor 等需要整組操作的根物件；Scene 視窗點到子物件 Sprite 外觀時，優先選取該根物件。需要單獨編輯子物件時，仍可從 Hierarchy 選取。
- 未修改 Scene、Prefab 或遊戲點擊／卡牌邏輯；Scene 實際選取行為待使用者掛載後驗證。

## 2026-11-18：第 38 步「卡牌拖放至場景目標」

- 授權：使用者批准本次目標配對、單張消耗及成功事件實作；不修改 Scene、Prefab，不做成功／失敗特效，不改 ClickableObject 通用行為。
- 新增 `Assets/Scripts/Interaction/ICardDropHandler.cs`：bool TryApplyCard(CardData)，讓拖曳控制器不直接依賴具體目標類別。
- 新增 `Assets/Scripts/Interaction/CardDropTarget.cs`：Inspector 指定 Accepted Card、Consume On Success（預設 true）、On Success。依 CardData 資產參照配對；停用、卡牌不符、未持有或處理中皆拒絕。暫時 processing 鎖持續到事件與背包通知收尾，不新增永久一次性限制。
- 修改 CardInventory：新增 ContainsCard 與 TryRemoveCard(CardData, bool notifyChanged=true)，按資產參照只移除第一筆，實際未移除回傳 false。保留 void RemoveCard(CardData) 並委派 TryRemoveCard，既有 Inspector 接線不需改。
- 修改 PointerInputController：將原有 UI Raycast 遮擋、正交攝影機／pixelRect 檢查、ScreenToWorldPoint、Physics2D.OverlapPoint 抽為公開 TryGetSceneHit(screenPosition, pointerId, targetLayers, out hit)；既有點擊沿用該方法，仍只在 MouseButtonDown／TouchPhase.Began 呼叫 ClickableObject.Click。
- 修改 CardDragController：新增 Drop Target Layers。正常 EndDrag 確認指標及來源有效後，用螢幕放開位置呼叫目前場景 PointerInputController 的共用命中方法；只取命中 Collider 同物件上第一個啟用中的 MonoBehaviour／ICardDropHandler，不搜尋父子，也不穿透 Z 較前的無效物件。預期每個命中物件只配置一個接收 Handler。
- 放開時先保存 CardData／接收元件，清空拖曳與暫時卡面，再呼叫 TryApplyCard；成功事件可能更新 UI、停用或銷毀目標／切場景，控制器之後不再存取來源卡面或目標。失焦、切場景與 CancelDrag 只清理；Legacy 觸控 Canceled 的 EndDrag 也只清理，不嘗試使用卡牌。
- 目標成功順序：驗證配對及有效背包 → 鎖定本次處理 → 消耗時 TryRemoveCard(card, false) 確認成功（不消耗時仍 ContainsCard）→ On Success → finally 補 NotifyChanged → 目標仍存在時解除處理鎖。延後消耗通知避免成功事件前被同步 UI 通知改變場景；事件異常不回滾已消耗卡牌，仍嘗試同步 UI。
- 無目標、UI 上放開、螢幕外、錯卡、停用目標或未持有皆不觸發成功事件、不消耗；原本拖曳影像仍正常清除。多張同 CardData 只移除一張。

### Inspector 與操作（由使用者接線）

1. 每個遊戲場景保持一個啟用的 PointerInputController，指定正確的正交攝影機（未指定時沿用其 Awake 的 Camera.main）。GameData 子階層需有有效 CardInventory。
2. 在 GameUI 的 CardDragController 勾選 Drop Target Layers，包含目標物件所在 Layer；預設 Nothing，未設定不會命中。這個欄位與一般點擊的 Clickable Layers 分開設定。
3. 場景目標同一 GameObject 掛 Collider2D、CardDropTarget；若原本能點擊則保留 ClickableObject 與原有 Handler。Accepted Card 指定實際持有的同一 CardData 資產，不是同名的另一份資產。
4. On Success 可接 SpriteRenderer 換圖、DialogueTextTrigger.Show 或現有場景事件。是否消耗只由 Consume On Success 決定，不要再於 UnityEvent 裡呼叫 Inventory.RemoveCard，避免一次移除兩張。
5. 若成功後不應再接受卡牌，可在 On Success 停用 CardDropTarget 元件；不必停用 ClickableObject。未停用且仍持有符合卡牌時，本版允許再次成功使用。
6. 保留 UI GraphicRaycaster 與遮擋 Image，暫時拖曳卡面仍維持所有 Graphic.raycastTarget=false；放回背包、其他卡面或 Blocker 上不使用底下場景目標。重疊 Collider 延續 Z 最小者優先。

### 檢查與待驗證

- 通過：全部專案腳本一起以 Unity 2022.3.17f1 實際 UnityEngine、uGUI、TMP、SceneManagement 及 .NET Standard 2.1 參考組件獨立編譯；忽略 Inspector 欄位 CS0649，其餘警告視為錯誤，輸出僅置系統暫存目錄。
- 已靜態檢查：點擊／拖放共用命中邏輯、消耗成功才觸發事件、只移除第一筆、拖曳先清理、事件與 UI 通知的重入防護、保留既有 AddCard／RemoveCard 的單參數接線。
- 未測（Editor）：持有三張同卡，正確目標 Consume=true 後只剩兩張且事件一次；Consume=false 保持張數；錯卡／空白／UI／螢幕外／停用接收元件都不消耗；背包未持有時拒絕；重複快速拖放不因單次手勢重複派發。
- 未測（事件生命週期）：成功事件停用元件、隱藏物件、Destroy 目標、立即切換場景、開啟對話或新增獎勵；皆需確認無殘留拖曳與失效引用，消耗及 UI 一致。事件內刻意重入 TryApplyCard 時應拒絕。
- 未測（輸入／回歸）：放牌不附帶一般點擊；原場景點擊、卡牌水平捲動與垂直抓牌維持；滑鼠與觸控取消／放開，縮放後與切場景後命中，重疊 Z 順序皆需 Editor／實機驗證。
- 未啟動 Unity 或獨立建置，未修改 Scene／Prefab 或 Git。驗收 A05／A06／A11／A16／A17 等相關互動尚待接線後實測，不把獨立編譯視為遊戲驗收通過。

## 2026-11-17：第 37 步「卡牌拖曳」方向分流試作

- 授權：使用者確認先實作水平捲動／垂直抓牌供實測，不操作 Git、不修改 Scene 或 Prefab；只完成拖曳顯示，不做配對、使用或消耗。
- 新增 `Assets/Scripts/UI/CardDragController.cs`：一次只管理一張牌與一個 pointerId，提供 BeginDrag、MoveDrag、EndDrag、CancelDrag，公開 IsDragging／DraggedCard；從既有 CardView Prefab 建立獨立暫時卡面，所有 Graphic.raycastTarget 關閉，不搬動來源卡面、不操作 Inventory。
- 修改 CardView：實作 IInitializePotentialDragHandler／IBeginDragHandler／IDragHandler／IEndDragHandler。超過 EventSystem.pixelDragThreshold 後比較 position-pressPosition 的絕對位移，水平 >= 垂直時交給父 ScrollRect，否則交給 CardDragController；一旦選定，本次手勢不再切換。滑鼠只接受左鍵，觸控使用事件實際 pointerId。
- 水平分支明確轉送 ScrollRect 的初始化、開始、移動與結束事件，取消時停止慣性；正常放開保留原 ScrollRect 慣性。垂直開始時停止原有捲動慣性。ScrollView 空白區、Scrollbar、滑鼠滾輪仍使用原本事件路徑，未新增方向分流框架或長按判斷。
- CardView 停用、失焦、暫停、SetData 時清理自己手勢；CardInventoryPanel 收合、停用與 Refresh 改卡面前取消所有快取卡面的手勢，避免同一 UI 位置已被換成另一筆重複卡。Cancel 先清空狀態，避免暫時卡面停用造成遞迴。
- 修改 GameUI：以既有 GetData<T>() 快取 CardDragController，使用端透過 GameUI.Instance 取得，無須逐卡指定 Controller。
- 修改 CardCollectionEffect：新增唯讀 IsPlaying；收集動畫成功啟動前取消現有抓牌，彌補 Blocker 只能阻止新操作。CardView 開始手勢與 Controller 開始抓牌都拒絕動畫進行中的操作。既有資料通知、來源鎖與 Blocker 流程維持。
- Controller 每幀確認來源仍啟用、CardData 未更換、來源場景有效、DragRoot／暫時卡面有效；同時以最後螢幕座標重算 UI 位置，支援視窗縮放。Overlay 轉換攝影機用 null，Camera／World Space Canvas 使用 rootCanvas.worldCamera，缺必要設定則不開始或取消。
- 來源銷毀、失焦、App 暫停、Controller 停用、場景切換或來源場景卸載皆清除暫時卡面；放開只清理，不做場景命中或資料修改。

### Inspector 接線（由使用者操作）

1. GameUI 子階層建立獨立 CardDragCanvas，建議 Screen Space - Overlay；Canvas Scaler 與一般卡牌 Canvas 使用相同參考解析度／Match，Sorting Order 高於一般 UI。
2. 下放全畫面 Stretch 的空 RectTransform「DragRoot」，掛 CardDragController。指定 Card View Prefab（Project 共用 CardView Prefab）、Drag Root（本物件）。保持啟用，不能放在 TrayBody、ScrollView Content 或 Mask 下；不加 LayoutGroup、全畫面 Image 或 GraphicRaycaster。
3. 原 CardView 腳本已直接新增事件介面，Prefab 不需額外加拖曳元件或手動綁事件；保留原卡面 Image 的 Raycast Target。暫時卡面只有執行時實例被關閉 Raycast。
4. 維持唯一 EventSystem 與 StandaloneInputModule，ScrollRect 水平開、垂直關。EventSystem 的 Drag Threshold 決定開始判斷的門檻，可由使用者試調；本次未修改數值。
5. 目前暫時卡面的中心跟隨指標，使用 Prefab 原尺寸／縮放；未加入抓取偏移、放開回彈、配對或其他動畫。

### 檢查與實測清單

- 通過：全部專案腳本一起以 Unity 2022.3.17f1 實際 UnityEngine、uGUI、TMP、SceneManagement 及 .NET Standard 2.1 參考組件獨立編譯；忽略 Inspector 欄位 CS0649，其餘警告視為錯誤，輸出僅置系統暫存目錄。
- 已讀取本專案 uGUI PointerInputModule.ProcessDrag 原始碼，確認開始門檻由 EventSystem 管理，水平路徑需主動轉送父 ScrollRect；未修改套件。
- 未測（手感）：同一張卡水平滑動應捲動、垂直滑動應抓牌；45 度附近偏水平，開始後改變方向不改模式；短點與未達門檻不出現暫時卡面；原卡位置／Content 子物件數不因抓牌變更。
- 未測（輸入）：滑鼠與觸控開始／移動／放開、拖出原卡範圍後放開、不同 pointerId 不接管同一張牌、卡面以外仍可使用 Scrollbar／空白拖曳／滾輪。多指在不同卡面上的捲動與抓牌體驗需實機觀察，本版不做完整多指手勢仲裁。
- 未測（清理）：拖曳中收合、Refresh、來源停用／銷毀、失焦、暫停、切場景、移除拖曳圖層；再重新開始操作不得殘留卡面或卡住手勢。
- 未測（整合）：收集動畫先開始時不可抓牌；已抓牌後由其他途徑觸發收集效果會取消拖曳；UI 位置與 Canvas Scaler、Overlay／Camera／World Space 的座標正確；任何抓牌前後 Inventory 清單完全不變。
- 未啟動 Unity、未修改 Scene／Prefab，尚無操作手感或實機驗證證據。此版本供使用者配置後測試，方向分流是否合適由實測再決定，不視為已驗收完成。

## 2026-11-17：收集動畫期間啟用背包遮擋區

- CardCollectionEffect 新增 Inspector 的 Interaction Blocker（GameObject）；由使用者建立 UI 並綁定，程式不修改 Scene／Prefab。
- 初始化時關閉；成功登記動畫時依 playbacks.Count 開啟，最後一個動畫完成、取消或啟動失敗清理後關閉。效果元件停用時也確保關閉，並行動畫不會因其中一個結束而提早解除。
- 配置：背包 Canvas 內建立透明 Image（Alpha=0、Raycast Target=true），只覆蓋欲鎖定的背包區域，排列在卡面與 ScrollView 上方，保留 Canvas GraphicRaycaster；將該物件拖入 Interaction Blocker。不放在會收合的 TrayBody 內，以便一致管理，也不可用效果元件本身或其祖先作 Blocker，以免停用時關掉效果系統。
- 未指定 Blocker 時沿用原動畫行為；這項遮擋只攔截新開始的 UI 操作，不處理未來已開始的卡牌拖曳。
- 通過：全部專案腳本一起以 Unity 2022.3.17f1 實際參考組件獨立編譯，忽略 Inspector 欄位 CS0649，其餘警告視為錯誤。
- 待驗證：單動畫期間開關、兩個重疊動畫至最後一個才關閉、失敗／取消／切換場景／停用效果後無殘留遮擋、欄外場景仍可點擊。未執行 Unity Editor 操作。

## 2026-11-17：收集效果統一通知背包 UI

- 依使用者指示，CollectibleItem 改為 AddCard(cardData, false)，立即新增資料但點擊時不通知 UI；移除已不需手動配置的 Notify Changed 欄位。
- CardCollectionEffect 每次啟動時保存 GameData.Instance.CardInventory，正常完成或取消時在統一 Finish 中呼叫一次 NotifyChanged；不新增或移除任何卡牌。完成回呼只用於結束 CollectibleItem 的暫時收集狀態。
- 若沒有效果元件或 TryPlay 回傳 false，CollectibleItem 在本次資料加入後立即補發通知；效果啟動失敗的清理不另通知，避免重複或早於加入資料。完成通知異常不影響後續背包通知與其他動畫清理。
- 通過：全部專案腳本以 Unity 2022.3.17f1 實際參考組件獨立編譯（忽略 Inspector 欄位 CS0649，其餘警告視為錯誤）。未修改 Scene、Prefab 或背包 API。
- 未測（Editor）：展開背包收集時，數據立即增加、卡面等動畫完成才更新；效果缺失或配置錯誤時立即更新；動畫取消時資料仍顯示且不重複通知。沿用先前接受的其他通知／重新展開可能提前顯示資料的限制。
- 歷史紀錄中的 CollectibleItem.Notify Changed 操作說明由本節取代，不再需要取消勾選以啟用延後更新。

## 2026-11-17：第 36 步「卡牌收集動畫」與來源點擊鎖

- 授權：依使用者最後確認的分工，動畫、Coroutine、暫時卡面及 ClickableObject 鎖定／還原集中在 CardCollectionEffect；CollectibleItem 處理資料加入與隱藏。未修改 Scene、Prefab、美術、套件或共用實例架構。
- 新增 `Assets/Scripts/UI/CardCollectionEffect.cs`：Inspector 指定 CardView Prefab、EffectsRoot、CollectionDestination、可選 Scene Camera，以及 Duration（0.6 秒）、Start Scale（0.55）、End Scale（0.1）、Easing（預設 Ease Out）。使用未縮放時間，不依賴外部動畫套件。
- 修改 GameUI：沿用 GetData<T>() 快取自己子階層的 CardCollectionEffect，提供同名公開唯讀屬性。
- 修改 CollectibleItem：Awake 快取同物件 ClickableObject；每次收集先確認資料、保存世界座標與本次設定，呼叫 GameUI.Instance.CardCollectionEffect.TryPlay() 立即鎖住來源；同一次呼叫內立即 AddCard、依 HideAfterCollect 隱藏並維持既有 OnCollected 事件。collecting 僅作本次呼叫與動畫期間的重入保護，不是永久收集次數限制。
- TryPlay(source, cardData, worldPosition, hideAfterCollect, Action<bool>)：true 代表已啟動，之後完成／取消只回呼一次；false 代表未啟動，不回呼並還原已取得的鎖，由 CollectibleItem 走失敗收尾。Coroutine 至少下一幀才執行完成判斷，讓資料先加入。
- 暫時卡面使用既有 CardView Prefab 的新實例，SetData 後關閉所有子階層 Graphic.raycastTarget；每次各有卡面與 Coroutine，多來源可同時播放。只鎖來源 ClickableObject，不停用 PointerInputController、不改 ClickableObject 通用派發，也不移動背包中的卡面。
- 座標：世界起點經本次場景攝影機轉螢幕，再轉 EffectsRoot 局部座標；收納點中心也經其 Canvas 攝影機轉螢幕後轉同一局部座標。Overlay 使用 null UI 攝影機；Camera／World Space 使用各自根 Canvas.worldCamera。每幀重算終點以配合視窗縮放，從不呼叫卡牌欄 Toggle。
- 完成、取消、效果元件停用時會清掉暫時卡面並收尾；來源不存在、場景已卸載或已換場景時不恢復舊場景互動。場景切換取消所有效果；來源場景卸載取消其效果。HideAfterCollect=false 的來源被外部停用時取消，true 的預期隱藏不會誤取消。
- 還原僅恢復由效果暫時停用的 ClickableObject.enabled 原值，不會 SetActive(true) 來源 GameObject。因此隱藏物品仍隱藏；有效但暫時停用的來源也不會被重新顯示，之後由外部重新啟用物件仍可正常收集。過期 Playback 有 Finished 保護，不會由舊通知再次解鎖。
- Notify Changed=true 維持立即通知；false 時完成、取消或缺少／無法啟動效果都補發一次原 Inventory.NotifyChanged()。來源即使已卸載，資料通知仍可完成；效果本身不修改 Inventory 的卡牌。沿用先前已接受的「重新展開或其他通知可能提前顯示」限制。

### Inspector 配置（由使用者操作）

1. 在 GameUI 子階層建立保持啟用的 CollectionEffectsCanvas，建議 Screen Space - Overlay、Canvas Scaler 1920x1080，排序高於一般卡牌 Canvas；不加會擋全畫面的 Image，效果 Canvas 不需要 GraphicRaycaster。
2. Canvas 下建立全畫面 Stretch 的空 RectTransform「EffectsRoot」，掛 CardCollectionEffect，綁定 Effects Root 與 Project 的 CardView Prefab。EffectsRoot 不放 LayoutGroup、ContentSizeFitter 或裁切 Mask，不能放在會收合的 TrayBody 內。
3. 在卡牌 Canvas／ToggleButton 附近建立空 RectTransform「CollectionDestination」，置於預定收納位置；必須在 TrayBody 外，展開／收合都保持相同位置。綁定效果元件的 Collection Destination，可與效果位於不同 Canvas。
4. Scene Camera 未指定時，每次播放取得當前 Camera.main；若遊戲使用其他場景攝影機，需明確指定正確的攝影機。效果／收納點 Canvas 若用 Screen Space Camera 或 World Space，須正確綁定 Render Camera／Event Camera。多顯示器不列本次支援範圍。
5. CollectibleItem 仍需 CardData；同物件需 ClickableObject。Hide After Collect=false 可重複收集，但本次動畫期間不可再次點擊；結束後恢復。Notify Changed=false 可延後背包 UI 更新；不管哪個值，卡牌均立即進入資料清單。
6. 不必逐物品指定效果元件，改由 GameUI.Instance 取得。既有 On Collected 仍可接其他收集效果，但不要再把同一飛入動畫重複綁定。

### 檢查與待驗證

- 通過：全部專案腳本一起以 Unity 2022.3.17f1 實際 UnityEngine、uGUI、TMP、SceneManagement 及 .NET Standard 2.1 參考組件獨立編譯；忽略 Inspector 欄位 CS0649，其餘警告視為錯誤，輸出僅置系統暫存目錄。
- 已靜態檢查：一次性收尾旗標、失敗分支還原鎖、事件註冊與解除、多來源獨立狀態、隱藏前起點、延後通知補發及不改 TrayBody 展開狀態。
- 未測（Editor）：0.6 秒 Ease Out 移動縮小、單物品動畫期間鎖定與結束可再收、HideAfterCollect=true 不重新出現、兩個物品同時播放、暫時卡面不擋點擊、展開／收合中皆飛到固定點及不自動切換狀態。
- 未測（異常）：移除 GameUI 效果元件、缺 Prefab／Root／Destination／Camera、停用效果元件或 EffectsRoot、手動停用／銷毀來源、切換與卸載場景；均需確認沒有殘卡、資料回滾、重複通知或失效物件復活。
- 未測（座標與資料）：Overlay、Screen Space Camera、World Space 以及起終點跨 Canvas；不同解析度與動畫中縮放；Notify Changed=false 時先確認資料已加入、動畫結束後卡面更新；取消／無法啟動時亦需確認更新。
- 未啟動 Unity，尚無 Editor／實機／獨立建置測試證據，不宣稱動畫與場景整合驗收通過。下一步由使用者依上述配置建立 UI 並驗證，再決定後續工作。

## 2026-11-17：使用端改取 GameData／GameUI 實例

- 依使用者指示檢查現有腳本，調整三處共用 Controller 的 Inspector 參照；未修改 Scene、Prefab、素材、CardData 資產或其他腳本。
- DialogueTextTrigger：移除序列化 dialoguePanel，每次 Show 由 GameUI.Instance.DialoguePanelController 取得；缺根物件或面板則提示錯誤並返回。標題與內文仍在 Inspector 設定，原有 Show() 事件接線維持。
- CollectibleItem：移除序列化 inventory，每次 OnClick 由 GameData.Instance.CardInventory 取得；保留每物品的 CardData、Hide After Collect、Notify Changed 與 On Collected 行為。
- CardInventoryPanel：移除 Inventory 的 Inspector 欄位，OnEnable 由 GameData.Instance.CardInventory 取得並訂閱 Changed；私有快取保存實際訂閱對象，OnDisable 從同一對象解除後清空。Prefab、Content、TrayBody、ScrollRect、ToggleButton、按鈕圖片仍保留 Inspector 配置。
- 前提：GameData 根物件啟用，CardInventory 放其子階層；GameUI 根物件啟用，兩個 Panel Controller 放其子階層。沿用已設定的 GameData=-1000、GameUI=-900 初始化順序；使用端不另做全場景元件搜尋。Panel 控制元件應保持啟用，只收合 TrayBody。
- 通過：所有專案腳本一起以 Unity 2022.3.17f1 實際參考組件獨立編譯（忽略 Inspector 欄位 CS0649，其餘警告視為錯誤）；搜尋確認未再保留共用 Controller 的 SerializeField 參照。
- 未測（Editor）：不綁 Inventory／DialoguePanel 即可調查與收集、卡牌欄即時更新、Panel 反覆啟用停用不重複訂閱、切換場景有重複根物件時仍使用存活實例、缺少根物件或其子元件時提示錯誤且不隱藏收集物品。未啟動 Unity 或建置。
- 舊場景／Prefab 中已序列化但已移除的 Controller 欄位不再被程式讀取；本次不手動改寫其 YAML。歷史進度中的手動綁定說明以本節為準。

## 2026-11-17：子階層搜尋改為直接回傳

- 依使用者最新指示，GameData、GameUI 的 private TryGetData<T>(out T) 改為 private T GetData<T>() where T : Component，Awake 直接將結果指定給屬性。
- 找到即回傳元件，未找到保留警告並回傳 null；包含停用子物件、排除根物件本身的搜尋規則不變。
- 通過：所有專案腳本一起以 Unity 2022.3.17f1 實際參考組件獨立編譯（忽略 Inspector 欄位 CS0649，其餘警告視為錯誤）。未執行 Unity Editor 驗證；未修改 Scene、Prefab 或其他腳本。

## 2026-11-17：整理共用根物件的子階層搜尋

- 依使用者指定寫法，GameData、GameUI 各自新增 private bool TryGetData<T>(out T data) where T : Component，集中子階層搜尋與缺元件警告，Awake 改為呼叫此方法再指定屬性。
- 維持只搜尋自己的子階層、包含停用物件、排除根物件本身；成功回傳 true 與元件，失敗回傳 false 與 null。未新增基底類別或外部工具。
- 通過：全部專案腳本以 Unity 2022.3.17f1 實際參考組件獨立編譯（忽略 Inspector 欄位 CS0649，其餘警告視為錯誤）。Unity Editor 搜尋行為尚待驗證；未修改 Scene、Prefab 或其他腳本。

## 2026-11-17：共用根物件快取子階層元件

- 修改 GameData：有效實例 Awake 初始化時，只從自己的子階層快取 CardInventory，公開 public get／private set 屬性 CardInventory。
- 修改 GameUI：同樣只從自己的子階層快取 DialoguePanelController、CardInventoryPanel，公開同名唯讀屬性。
- 搜尋由直接子物件起逐一使用 GetComponentInChildren(true)，因此包含更深層及停用子物件，排除根物件本身，不搜尋其他場景物件。各類型只取第一個符合元件，請每個 Prefab 子階層只配置一份；未找到顯示警告，參照保持 null。
- 重複根物件在搜尋前就停用並安排銷毀，沿用既有 static 重設與唯一實例保護。子階層隨根物件一起保留或銷毀。
- 使用方式：GameData.Instance.CardInventory、GameUI.Instance.DialoguePanelController、GameUI.Instance.CardInventoryPanel。根物件必須先完成 Awake；本次未修改使用端的 Inspector 參照，也未自動把元件搬入 Prefab。
- 通過：所有專案腳本一起使用 Unity 2022.3.17f1 實際參考組件獨立編譯；忽略 Inspector 欄位 CS0649，其餘警告視為錯誤，輸出僅置系統暫存目錄。
- 未測（Editor）：有效根物件的屬性綁定、停用／深層子物件可找到、同根物件本身及其他根物件上的元件不被採用、缺元件警告、重複根物件連同子物件銷毀。未啟動 Unity，Scene、Prefab 與其他腳本未修改。

## 2026-11-17：GameData 與 GameUI 實例骨架

- 授權範圍：只建立實例管理架構，不納入目前 UI／Inventory，不修改既有使用端、Scene 或 Prefab。
- 新增 `Assets/Scripts/Core/GameData.cs`、`Assets/Scripts/Core/GameUI.cs`；各自公開唯讀 static Instance，快取為 null 才呼叫 FindAnyObjectByType 搜尋，找不到回傳 null，不自動建立物件。
- Awake：已有其他實例時先停用自己、Destroy 自己的 GameObject 並返回；快取尚未設定或已經是自己時，登記自己並 DontDestroyOnLoad。OnDestroy 僅清除屬於自己的快取。
- 各自以 RuntimeInitializeOnLoadMethod(SubsystemRegistration) 重設 static 快取。DefaultExecutionOrder 設 GameData=-1000、GameUI=-900，先於預設順序的元件初始化；尚未加入資料初始化或 UI 功能。
- Inspector 操作：由使用者建立兩個分開且啟用的場景根物件 GameData、GameUI，各掛對應腳本並製成 Prefab。不要把兩個腳本掛在同一個 GameObject，也不要放在其他物件底下。外部使用 GameData.Instance／GameUI.Instance，無須綁定欄位；目前沒有 Inventory 或面板屬性。
- 場景配置方案：場景 1 放正常實例；其他場景的兩個 Prefab 實例根物件標記 EditorOnly，只保留為該場景的覆寫，不 Apply 回共用 Prefab。正式建置從場景 1 啟動；本次未實際建立或修改這些物件。
- 通過：全部專案 C# 一起以 Unity 2022.3.17f1 實際參考組件獨立編譯，確認 FindAnyObjectByType 與 SubsystemRegistration 相容；忽略 Inspector 指派欄位 CS0649，其餘警告視為錯誤。組件僅輸出至系統暫存目錄。
- 未測（Editor）：分別從各場景啟動、切換後保持相同實例、同類重複根物件僅留一個、getter 先於 Awake 登記時保留自己、重複副本銷毀不清掉有效 Instance、有效實例銷毀後 getter 可重新尋找，以及開／關 Domain Reload 後連續兩次 Play Mode。
- 未測（建置）：EditorOnly 副本排除、場景 1 到後續場景仍保留正常根物件。未啟動 Unity、未建置；本次沒有接入現有背包與 UI，既有場景參照行為不變。
- 既有技術文件的單一 GameManager／僅 Hall 啟動描述待後續另行授權同步；本次只在進度記錄本階段的已核准方向。

## 2026-11-16：場景收集與可延後的背包通知

- 授權：使用者接受延後通知不隔離完整背包的限制，並授權本次收集功能與通知 API 實作。不做動畫、不修改 Scene 或 Prefab。
- 新增 `Assets/Scripts/Interaction/CollectibleItem.cs`：實作 IClickableEventHandler，Inspector 指定 Card Data、Inventory、Hide After Collect（預設 true）、Notify Changed（預設 true）及 On Collected。
- 收集：確認元件啟用及資料參照有效後，保存物品世界座標、立即 AddCard，再按 Hide After Collect 決定是否 SetActive(false)，最後觸發 On Collected(CardData, Vector3)。沒有已收集旗標、種類去重或次數上限；不隱藏時每次點擊都能收集，隱藏後重新啟用亦可再收集。缺參照時提示錯誤且不隱藏物品。
- 修改 `Assets/Scripts/Cards/CardInventory.cs`：保留 void AddCard(CardData) 並委派給 AddCard(CardData, true)；新增 void AddCard(CardData, bool notifyChanged)，false 時仍立即加入清單但不發 Changed。新增公開 NotifyChanged() 供外部效果完成後發通知，RemoveCard 仍在實際移除後立即通知。
- 不修改 CardData、CardView、CardInventoryPanel、ClickableObject、PointerInputController。沒有增加動畫／視覺效果元件或其他抽象層。

### Inspector 接線與未來效果

1. 物品同一 GameObject 掛 SpriteRenderer、Collider2D、ClickableObject、CollectibleItem；指定 Card Data 與場景 CardInventory。Layer 需包含於 PointerInputController 的 Clickable Layers。
2. ClickableObject 透過 Interface 自動派發，不要在它的 On Click 重複綁 CollectibleItem.OnClick 或 Inventory.AddCard，以免一次點擊加入兩張。
3. 一般拾取保留 Hide After Collect=true、Notify Changed=true；可重複收集的物品取消 Hide After Collect。背包允許同卡多張。
4. 本次沒有動畫，Notify Changed 保持 true 即會更新卡牌欄。未來有動畫時可取消 Notify Changed，將 On Collected 接到外部元件的對應動態方法，取得 CardData 與世界座標；效果結束呼叫同一 Inventory.NotifyChanged()。
5. 外部效果元件必須位於保持啟用的物件，不能依賴被收集物品上的 Coroutine。效果元件負責呈現，CollectibleItem 不直接存取 CardView 或 Panel。
6. 延後通知並非卡牌隔離：其他新增／移除通知或重新展開卡牌欄仍會讀取所有已加入資料，可能提前顯示；此限制已由使用者接受並以遊戲設計回避，本次不新增待顯示清單。

### 檢查與待驗證

- 通過：全部專案 C# 一起使用 Unity 2022.3.17f1 實際 UnityEngine、uGUI、TMP 及 .NET Standard 2.1 參考組件獨立編譯；忽略 Inspector 指派欄位 CS0649，其餘警告視為錯誤，組件只輸出至系統暫存目錄。
- 已靜態確認既有單參數 AddCard 保留、false 不阻擋資料加入、RemoveCard 通知行為維持，無需重接既有單參數 Inspector 事件。
- 未測（Editor）：Hide After Collect=true 時收集後物品停用且只加入一張；重新啟用可再收集；false 時連點可重複加入；缺 CardData／Inventory 時物品保持存在；不同物品可給同卡。
- 未測（通知）：Notify Changed=false 時先確認 Inventory.Cards 已增加、展開中的 Panel 不立即新增卡面，再用 UI Button 接 Inventory.NotifyChanged() 確認補更新；Notify Changed=true 保持原有即時更新。需由使用者配置測試 UI，本次未改場景。
- 未測（事件／整合）：每次成功的 On Collected 資料與座標正確、隱藏物品後仍可通知外部接收器、UI 遮擋時不可收集。未啟動 Unity、未建置；A03 的場景拾取整合與手機驗證仍待操作確認。

## 2026-11-16：卡牌欄切換按鈕圖片

- CardInventoryPanel 新增 Expanded Button Sprite、Collapsed Button Sprite，供 Inspector 指定卡牌欄展開／收合時的按鈕圖片。
- Awake 預設收合後與每次 Toggle 時更新 ToggleButton.image.sprite；缺少按鈕、Image 或 TrayBody 時不存取，圖片未指定則保留原圖。
- 按鈕 Transition 建議用 Color Tint 或 None，避免 Sprite Swap 的狀態圖覆蓋本次切圖。未修改 Scene、Prefab 或素材。
- 已靜態檢查初始化及切換路徑；Unity Editor 圖片呈現待驗證。

## 2026-11-15：第一版背包與卡牌欄

- 授權：使用者確認卡面停用保留、優先重用、不足才建立，並明確授權本次實作。只新增必要腳本；未修改 Scene、Prefab、既有腳本、套件與專案設定。
- 新增 `Assets/Scripts/Cards/CardInventory.cs`：MonoBehaviour 以私有 List<CardData> 保存本局卡牌，Cards 提供唯讀檢視；AddCard 允許同資產重複新增，RemoveCard 按資產參照移除第一筆。null 不處理；新增成功或實際移除成功才發出 Action Changed。
- 新增 `Assets/Scripts/UI/CardInventoryPanel.cs`：Inspector 指定 Inventory、CardView Prefab、Content、TrayBody、ScrollRect、ToggleButton；Awake 預設收合，按鈕自動綁定 Toggle。OnEnable 訂閱 Changed，OnDisable 解除事件與按鈕監聽。
- Panel 保存 List<CardView>：顯示時按背包順序 SetData 並啟用卡面，多餘卡面停用、不銷毀，不足才 Instantiate；收合只隱藏 TrayBody。展開時讀取最新資料，更新後重算布局、停止捲動並回最左側。不加入額外物件池系統。
- 本次不做持有上限、收集、拖曳、目標匹配、卡牌消耗、存讀檔、動畫或跨場景常駐。不修改 CardData、CardView、ClickableObject、PointerInputController 行為。
- 規格差異：依最新明確指示，本版允許重複卡；01／03 文件原先的單張限制與去重描述待另行授權更新。本次只在進度記錄標示差異。

### Inspector 與 UI 接線（由使用者操作）

1. 場景建立 Inventory 物件掛 CardInventory。沿用現有卡牌 Canvas（CardsPanel），掛 CardInventoryPanel，保持其啟用；透過 Inspector 指定 Inventory，不新增 Singleton。
2. 卡牌 Canvas 下放 ToggleButton 與 TrayBody 兩個同層物件。TrayBody 只占卡牌欄範圍，掛 Image 並開 Raycast Target，不放全螢幕遮罩；ToggleButton 不放在 TrayBody 內。程式自動接 Toggle，按鈕 On Click 不要再重複綁一次。
3. TrayBody 下建立 ScrollView（ScrollRect），其下 Viewport（Image、RectMask2D）、Content（Viewport 子物件）、HorizontalScrollbar。ScrollRect 指定 Viewport、Content、Scrollbar，Horizontal 開、Vertical 關、Movement Type 選 Clamped。
4. Content 左側錨點、Pivot X=0，高度配合 Viewport；HorizontalLayoutGroup 選 Middle Left，設定留白與間距，Control Child Size／Child Force Expand 的寬高均關閉，保留 CardView 原尺寸。ContentSizeFitter：Horizontal Preferred Size，Vertical Unconstrained。Viewport 應能容納卡面高度。
5. Content 起始留空，只供 Panel 產生卡面，原本場景中的示範卡片請由整合者手動移出。Panel 的 Card View Prefab 指定 Project 的共用 CardView Prefab（含 CardView 元件），不是場景實例；其餘欄位分別指定 Content、TrayBody、ScrollView 的 ScrollRect、ToggleButton。
6. 保留 Canvas GraphicRaycaster、唯一 EventSystem 與 StandaloneInputModule。TrayBody／Viewport 的 Image 開 Raycast Target，涵蓋欄內空白，裝飾文字依需要關閉；遮擋沿用 PointerInputController。欄外無阻擋圖即可繼續點擊場景，收合後只剩 ToggleButton 區域攔截。

### 檢查與待驗證

- 通過：所有專案 C# 一起使用 Unity 2022.3.17f1 實際 UnityEngine、uGUI、TMP 及 .NET Standard 2.1 參考組件獨立編譯；忽略 Inspector 指派欄位 CS0649，其餘警告視為錯誤，輸出僅置系統暫存目錄。
- 未測（Editor）：使用臨時 UI 按鈕分別接 Inventory.AddCard(CardData)、RemoveCard(CardData)，指定有效 CardData 資產。啟動只顯示 ToggleButton；新增同資產三次後展開應有三張，移除一次只少一張，移除不存在資產不變。
- 未測（重用）：展開新增至三張，移除至一張，Content 應保留三個子物件但只一個啟用；再加至三張，子物件數仍為三；加至四張才建立第四個。收合時變更資料，再展開須同步正確，反覆展開不增加物件或監聽。
- 未測（UI）：新增到超出寬度後可水平拖動與操作 Scrollbar；卡面單排靠左，停用卡面不留布局空格；更新後回最左側；欄內卡面與空白皆阻擋背景，欄外可操作；縮放後不裁切必要控制項。
- A04 相關展開收合與 A17 布局整合仍未測；空背包目前只顯示空卡牌區，本次未新增空背包文字。未啟動 Unity、未執行獨立建置；手機捲動亦待實機驗證。
- 限制：快取卡面由 Panel 管理，不要另外手動銷毀或移動；每次資料改變都從最左重新顯示。跨場景生命週期與攜帶上限待後續討論，不自動進入下一階段。

## 2026-11-15：CardView UI 欄位改為可選

- 依使用者指示，移除 CardView 的三項 UI 必填檢查；artworkImage、nameText、descriptionText 分別有綁定才更新，未綁定不報錯，也不影響其他欄位。
- 保留 CardData 保存、Awake 預設顯示及 SetData(null) 清空已綁定 UI 的行為。未修改 Scene 或 Prefab。
- 已靜態檢查各 UI 存取均有空值保護；Unity Editor 的部分綁定與全部未綁定情境待驗證。

## 2026-11-15：CardView 保存與預設資料

- 依使用者新決定，CardView 新增可由 Inspector 指定的 CardData 屬性，public get／private set，預設 null；取代先前「卡面不保存資料參照」的限制。
- SetData 每次先保存傳入資料（含 null），再執行原有 UI 更新；Awake 在已指定 CardData 時呼叫 SetData 一次，未指定時不初始化。
- 外部可由 cardView.CardData 查詢目前指定資料。Scene、Prefab 與 CardData 資產未修改。
- 通過：CardData 與 CardView 使用 Unity 2022.3.17f1 實際參考組件獨立編譯；忽略 Inspector 指派欄位 CS0649，其餘警告視為錯誤。
- 待驗證：Inspector 預設資料的 Awake 顯示、SetData 換卡後讀回屬性、SetData(null) 清空資料與畫面；未啟動 Unity。

## 2026-11-15：卡牌固定資料與顯示

- 授權範圍：必要 C# 腳本與操作說明；不修改 Scene、Prefab，不建立 CardData 資產，不實作 CardInventory、數量或使用規則。
- 新增 `Assets/Scripts/Cards/CardData.cs`：ScriptableObject，Inspector 編輯 id、displayName、description、artwork，對外以唯讀 Id、DisplayName、Description、Artwork 屬性提供。Create 選單為 The Last Exhibition / Card Data。ID 由製作者保持非空且唯一，本次不增加全域 ID 管理工具。
- 新增 `Assets/Scripts/UI/CardView.cs`：Inspector 綁定 artworkImage、nameText、descriptionText；公開 SetData(CardData) 更新三項顯示。不保存特定卡牌資產、不改資料、不管理背包。SetData(null) 清空內容與插畫；缺插畫停用該 Image，有插畫時恢復；不影響共用卡框。
- 唯讀檢查現有 `Assets/Prefabs/UI/CardView.prefab`：只有根物件卡框 Image 與 CardArtwork，尚無名稱／說明 TMP 元件。`CARD_OldKey.png` 目前已匯入為 Single Sprite。未修改上述資產或其 .meta。

### Inspector 與測試操作

1. 由使用者開啟 CardView Prefab，在根物件加入 CardView 腳本；新增 NameText、DescriptionText（UI / Text - TextMeshPro），分別安排名稱與說明區域，使用繁體中文字型並確認文字不溢出。
2. Artwork Image 指向子物件 CardArtwork 的 Image，不能指向卡框根 Image；Name Text、Description Text 綁定對應 TMP 元件。CardArtwork 開啟 Preserve Aspect，Source Image 清為 None，文字清空，避免 Prefab 固定顯示舊鑰匙資料；共用 UI_CardFrame 保持原設定。
3. Project 視窗自行建立 `Assets/Data/Cards/`，Create / The Last Exhibition / Card Data，命名 CardData_OldKey。Id 填 old_key，Display Name 填舊鑰匙，Description 可先填「一把舊鑰匙。」，Artwork 指向 CARD_OldKey 的 Sprite。檔名與 Id 分開，Id 依主線規格固定為 old_key。
4. 將設定好的 CardView 實例放在既有卡牌 Canvas。測試可用現有場景物件的 ClickableObject.On Click：拖入場景中的卡面實例，選 CardView.SetData(CardData)，物件參數填 CardData_OldKey；不要拖入 Project 視窗的 Prefab 資產本身。若保留其他調查事件，先留意其面板可能遮住卡面。
5. Play Mode 點擊該物件，確認名稱、說明、插畫皆由 CardData 載入；再用另一筆測試資料重呼叫同一方法，確認三項更新且卡框不變。物件參數清空後再呼叫，應清空卡面；缺插畫後改傳有插畫資料，應重新顯示。測試資料與事件由使用者手動配置，本次未建立。

### 檢查結果

- 通過：所有現有與新增專案腳本一起，以 Unity 2022.3.17f1 實際 UnityEngine、uGUI、TMP 及 .NET Standard 2.1 參考組件獨立編譯。忽略 Inspector 指派欄位 CS0649，其餘警告視為錯誤；組件只輸出至系統暫存目錄。
- 未測：Unity Editor 匯入、Prefab 欄位綁定、Play Mode 顯示／切換／清空、中文與縮放版面、缺引用錯誤提示及獨立建置。
- A03／A04 整體仍未完成，本次只交付資料與卡面呈現；拾取、背包及卡牌欄留待後續授權。

## 2026-11-14：共用文字面板

- 授權範圍：共用文字面板必要腳本及 Editor 操作說明，不修改現有 Lobby 或其他場景。
- 新增 `Assets/Scripts/UI/DialoguePanelController.cs`：ShowText(string title, string content)、Hide()、Awake 隱藏 Overlay、自動註冊 CloseButton 並於銷毀時解除。空白標題隱藏；空白內容警告並拒絕顯示，保留現有畫面。
- 新增 `Assets/Scripts/Interaction/DialogueTextTrigger.cs`：Inspector 保存面板參照、標題、內容；以無參數 Show() 轉接 ClickableObject.UnityEvent 到 ShowText 的兩個參數，不修改 ClickableObject。
- 沿用 PointerInputController 的 GraphicRaycaster UI 遮擋；透過全螢幕 Overlay 的 Image 阻擋場景，不增加輸入鎖或重寫輸入系統。沒有自動建立 UI、Scene、Prefab、素材或安裝套件。

### Editor 建立與接線

1. 使用現有 Canvas，或建立 Screen Space - Overlay Canvas；Canvas Scaler 設 Scale With Screen Size、1920x1080、Match 0.5，保留 GraphicRaycaster。場景只保留一個 EventSystem，使用 StandaloneInputModule。
2. Canvas 掛 DialoguePanelController，保持 Canvas 與 Controller 啟用。其下建立 DialogueOverlay（UI Image），四向 Stretch、offset 全為 0，黑色半透明，Raycast Target 開啟；放在 Canvas 最後一個子物件，避免其他 UI 蓋在上方。若有多個 Canvas，另確認此 Canvas 的排序在其他互動 UI 之上。
3. DialogueOverlay 下建立 DialoguePanel（UI Panel），置中、例如 1000x500；其下建立 TitleText、ContentText（TextMeshProUGUI）及 CloseButton。標題與內容使用獨立 GameObject；文字關閉 Raycast Target，ContentText 開啟換行並配置足夠空間。字型使用專案已授權且涵蓋繁體中文的 TMP Font Asset。
4. TitleText 預留頂部標題區，ContentText 預留內文區，CloseButton 放右上且不遮文字。以最長實際內文確認沒有裁切；本次沒有捲動或分頁功能。
5. Controller 四欄依序綁定 DialogueOverlay、TitleText、ContentText、CloseButton。Controller 不可掛在 Overlay 或其子物件，以免 Hide 後停用自己；Overlay 可在 Inspector 先停用，Awake 也會隱藏。CloseButton 由程式接 Hide，不需另接一次 On Click。
6. 公告欄加 DialogueTextTrigger，指定 Controller，Title 填「公告欄」，Content 填「畫家最後一次被看見，是在自己的工作室。」。ClickableObject 的 On Click 加入同物件的 DialogueTextTrigger.Show()；若已有測試事件則由整合者決定移除，腳本本次未修改既有事件接線。

### 驗證與限制

- 通過：兩個新腳本以 Unity 2022.3.17f1、uGUI、TextMeshPro 及 .NET Standard 2.1 實際參考組件獨立編譯；忽略 Inspector 指派欄位的 CS0649，其餘警告視為錯誤。輸出僅置系統暫存目錄。
- 未測（A02、A17 相關部分）：Editor 初始隱藏、公告欄開啟正確文字、空標題隱藏後再恢復、空白內容拒絕、遮罩與文字區點擊不觸發背景、CloseButton 關閉、重複開關、縮放與最長繁體中文內文不裁切。手機 UI 遮擋與獨立建置亦未測。
- 阻擋成立的前提：全螢幕 Image 的 Raycast Target 開啟、GraphicRaycaster 與 EventSystem 正確配置；本次尚未整合未來的卡牌拖曳或其他程式直接呼叫 Click() 的入口。
- 自動 UI 建立方案僅提出：未來可另經授權製作 Editor 工具，產生獨立 UI Prefab 供手動放入場景，本次未實作。

## 2026-11-14：點擊攝影機自動指定

- `PointerInputController.Awake()` 在 sceneCamera 為 null 時指定 Camera.main；Inspector 已指定的攝影機不變。
- 若場景沒有有效且標記為 MainCamera 的攝影機，沿用原有空值防護，不處理點擊。
- 已靜態檢查空值條件與原有防護；未執行 Unity Editor 驗證。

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
