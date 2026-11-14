# 03 技術設計

版本：1.0｜更新日期：2026-11-30｜現況：完整遊戲已完成，進入教學整理。本文件依現行 C#、Scene、Prefab、CardData 與 Project Settings 靜態核對，不代表本次重新測試。

## 專案與場景

Unity 專案為上層工作目錄內的 `TheLastPainting/`，版本 2022.3.17f1。Build Settings 依序啟用 `Assets/Scenes/Lobby.unity`、`Gallery.unity`、`Atelier.unity`、`Ending.unity`。三個解謎房間加獨立結局，不是三個 Scene。

使用 Built-in、舊 Input Manager（activeInputHandler＝0）、UGUI、TextMesh Pro；主要套件為 com.unity.2d.sprite 1.0.0、com.unity.ugui 1.0.0、com.unity.textmeshpro 3.0.6。既有遊戲不使用早期 GameManager、Interactable、CardTarget 或通用卡牌結果列舉。

## 元件與實際職責

| 元件 | 職責 |
|---|---|
| PointerInputController | 滑鼠／單指輸入、UI 遮擋、正交 Camera 轉座標、Physics2D 命中、游標 |
| ClickableObject | 派發同物件 IClickableEventHandler.OnClick，再呼叫 onClick UnityEvent |
| DialogueTextTrigger / DialoguePanelController | 場景調查文字與共用可關閉面板，支援選填標題及 TMP Rich Text |
| HintMessageController | 不阻擋操作的短提示，新訊息取代舊訊息，換場景清除 |
| CardData / CardInventory | 固定卡牌資料與本輪可重複持有的清單、容量、變更通知 |
| CollectibleItem / CardCollectionEffect | 成功加入資料後收集動畫、來源顯隱、通知背包 UI |
| CardInventoryPanel / CardView | 展開收合、CardView 重用與資料呈現；手勢分流 |
| CardDragController | 暫時卡面、Hover／Drop 查詢、投放前清理、取消 |
| ICardDropHandler / CardDropTarget | CanAccept／TryApplyCard 契約及場景卡牌參照配對、消耗、成功通知 |
| ICardDropSuccessHandler | 已成功投放後的 OnCardDropSuccess(CardData) 通知 |
| CardDiscardUIController / CardDiscardTarget | 拖可丟棄卡才顯示垃圾桶，實際移除前再驗證 CanDiscard |
| GameData / GameUI | 各自唯一且本輪跨場景保留的資料／UI 根物件 |
| SceneTransitionController / SceneTransitionTrigger | 獨立跨輪轉場根物件與各入口的場景名／結束本輪設定 |
| Ending | 等待轉場完成、隱藏遊戲 UI、結局序列及最後開放按鈕 |

房間控制器為 DoorController、MysteryPainting、DisplayCabinet、PortalPainting、AlchemyDevice、FinalPainting、SelfPortrait。各房間狀態與接線見 [02_GameFlow.md](02_GameFlow.md)，六卡資料見 [01_GameDesign.md](01_GameDesign.md)。

## 輸入與點擊資料流

1. PointerInputController.Update 優先處理觸控分支，單指 TouchPhase.Began 派發；否則處理滑鼠左鍵按下。Camera 未指定時 Awake 使用 Camera.main。
2. TryGetUIHit 以當次座標呼叫 EventSystem.RaycastAll，只把 GraphicRaycaster 結果當成 UI；UI 命中就阻擋世界操作。
3. TryGetSceneHit 要求啟用中的正交 Camera、座標在 pixelRect 內且不在轉場；ScreenToWorldPoint 後呼叫 Physics2D.OverlapPoint。
4. 重疊 Collider2D 採單一命中的最小 Z，不依 SpriteRenderer Sorting Order 自訂排序；場景視覺與 Collider 深度需相容。
5. 從命中 Collider 往最近父層找 ClickableObject；它在 Awake 只快取**同 GameObject** 的 IClickableEventHandler，呼叫仍存在且啟用的 Handler，最後執行 onClick。父子物件 Handler 不會被廣播。

LateUpdate 顯示可調查放大鏡、或拖曳時可投放游標；觸控／失焦／轉場時回預設。觸控程式存在，不代表這次驗證過行動裝置。

## CardData 與背包

CardData 是 ScriptableObject，序列化欄位為 id、displayName、description、artwork、canDiscard，對應只讀屬性 Id、DisplayName、Description、Artwork、CanDiscard。不保存持有數量或謎題狀態。

CardInventory 使用 List<CardData>，允許同一資產重複多筆；不是字典去重，也不是每種卡最多一張。maxCapacity 預設 13，MaxCapacity 至少為 1；目前 GameData Prefab 未序列化覆寫容量，使用程式預設值。Count 為實際筆數，IsFull 依 Count／MaxCapacity 判定。

- TryAddCard：空資料或滿載回 false；成功加入一筆，可選擇 notifyChanged。
- TryRemoveCard：移除第一筆相同參照，回傳是否成功；不刪除 CardData 資產。
- AddCard／RemoveCard 保留 Inspector 相容入口；ContainsCard 判斷是否持有。
- Changed 是 UI 更新事件，NotifyChanged 可延後通知。inventoryFullMessage 預設「背包已滿」。

Fire 是目前唯一 canDiscard＝true 的資產；CardDiscardTarget.CanAccept 只驗證接收狀態及持有，不先用 CanDiscard 排除 Hover；TryApplyCard 才做最終丟棄保護與移除一張。正常 UI 僅在拖 Fire 時顯示垃圾桶。

## 收集、卡牌欄與拖曳

CollectibleItem.OnClick 先 TryAddCard(cardData, false)，成功才設定 collecting、啟動 CardCollectionEffect 並按 hideAfterCollect 隱藏來源，然後呼叫 onCollected。滿載失敗只顯示 Hint，不隱藏物品、不觸發收集事件。hideAfterCollect＝false 允許動畫完成後重複收集。

CardCollectionEffect 將世界座標轉到 Canvas，負責暫時卡面、來源 ClickableObject 鎖、並行效果及遮擋區；效果收尾負責 NotifyChanged，沒有可啟動效果則由 CollectibleItem 補通知。不要再把同一動畫重接到 onCollected。

CardInventoryPanel 訂閱實際 CardInventory.Changed，停用解除同一物件的訂閱。欄收合時不刷新，展開再讀清單；卡面不足才 Instantiate，多餘停用重用。Toggle／Refresh 會取消手勢並整理捲動。沒有舊規格承諾的空背包文字欄位。

CardView.SetData 設圖、名稱與選填描述；目前 CardView Prefab 的 descriptionText 未綁定，資料存在但卡面不顯示描述。水平初始位移（含 45 度平手）交 ScrollRect，垂直位移才啟動 CardDragController；同一手勢選定後不切換。

CardDragController 建立不攔截 Raycast 的暫時 CardView，不在開始拖曳時移除資料。收集動畫或轉場期間不開始拖曳；失焦、停用、換場景或來源失效時取消。投放先查最上層 UI 的 ICardDropHandler，UI 無接收者也不穿透；無 UI 才查場景 Collider 父層接收者。**EndDrag 先保存卡與接收者，清除暫時卡面，再呼叫 TryApplyCard**，避免消耗重排 UI 時存取失效卡面。游標與投放共用接收者及 CanAccept。

## CardDropTarget 事件順序與消耗

每個 CardDropTarget 持有單一 acceptedCard、consumeOnSuccess 與 onSuccess。SetAcceptedCard／SetConsumeOnSuccess 可隨房間狀態更新；不是通用規則陣列、Use／Waste 列舉或 oneShot 機制。CanAccept 使用 CardData 參照相等、元件啟用、非 processing 及背包持有條件。

TryApplyCard 的順序：

1. 驗證並保存本次 onSuccess、Handler 與 consumeOnSuccess，設 processing。
2. 需要消耗時 TryRemoveCard(cardData, false)；失敗停止。不消耗時再次檢查持有。
3. 呼叫 Awake 快取的**同物件** ICardDropSuccessHandler.OnCardDropSuccess(cardData)，只通知仍存在且啟用的元件。
4. 呼叫 onSuccess UnityEvent。
5. finally 中，已消耗時 NotifyChanged，再解除 processing；即使回呼停用／銷毀目標或拋出例外也執行收尾。

成功 Handler 改變接受卡／消耗設定只影響下一次。本次先消耗，再執行 Handler 與 UnityEvent，最後同步 UI；不是先播事件才移除。無效投放不消耗，事件不是可回滾交易。

Gallery 的 MysteryPainting／DisplayCabinet、PortalPainting 與 SelfPortrait 沿用場景 UnityEvent。Atelier 的 AlchemyDevice／FinalPainting 實作成功 Handler，不能再於 onSuccess 重接 ApplyAcceptedCard，否則可能一次推進兩階段。AlchemyDevice 兩階段都消耗；FinalPainting 顏料階段消耗、畫筆階段保留。

## GameData、GameUI 與獨立轉場生命週期

- GameData（DefaultExecutionOrder -1000）快取自身子階層 CardInventory；GameUI（-900）快取五個 UI Controller。兩者為根物件，DontDestroyOnLoad 保留本輪資料。
- SceneTransitionController（-1100）是另一個獨立根物件，含轉場 Canvas／FadeOverlay，跨房間及重新開始保留，不是 GameUI 子物件。
- 三者都有 Instance、SubsystemRegistration 清理 static、Awake 重複物件停用銷毀，以及只由真正實例 OnDestroy 清空參照的保護。Instance getter 被動搜尋，不自動 Instantiate。
- Lobby 放置正式根物件；Gallery／Atelier 的 GameData、GameUI、轉場副本為 EditorOnly，Ending 有 EditorOnly 轉場副本，供直接測場景。正式流程從 Lobby 開始。
- 各 Scene 有自己的 InputController（解謎房間）及 EventSystem；四個 Scene 各一個 EventSystem，共用 Prefab 無額外 EventSystem。輸入物件不跨場景保留。

SceneTransitionTrigger 保存 sceneName、endCurrentGame，Load 只取既有 SceneTransitionController；缺少或停用時報錯，不自動建立。一般呼叫 LoadScene；結束本輪呼叫 LoadSceneAndEndGame。

轉場先設 IsTransitioning，黑幕攔截 Raycast、取消拖牌與捲動、停止 EventSystem 導航，淡出後 LoadSceneAsync(Single)，再淡入與恢復。新 Scene 的 EventSystem 也會鎖定。現行轉場不做舊草案的 Canvas 攝影機自動補綁。

### 結局與重新開始

Ending.Awake 呼叫 GameUI.HideGameplayUI，清除拖曳、對話及 Hint，停用遊戲 UI 分支，但保留 GameUI／GameData 根物件。Ending.Start 等待轉場完成，才開始畫作欣賞、暗幕、文字及 EndingPanel；完整顯示後才開放按鈕。

RestartButton → SceneTransitionTrigger（Lobby、endCurrentGame＝true）→ 獨立轉場淡至黑幕 → 先停用並 Destroy 舊 GameUI，後停用並 Destroy 舊 GameData → 等待兩者真正銷毀及 Instance 清除 → 載入 Lobby → 場景建立新的 GameData／GameUI。SceneTransitionController 保留完成淡入，重複副本由 Awake 排除。不是對舊背包 Clear 後再沿用舊 UI。

## Editor Debug Tool 與資料夾

- `Assets/Editor/CardInventoryEditor.cs`：DrawDefaultInspector 後加 Debug Tools；僅在 Play Mode 的場景實例可用，指定 CardData 後 Add Card 呼叫 TryAddCard，沿用容量與 UI 通知，不播放收集動畫。選牌為 Editor 暫存欄位，不寫回 Runtime 資料。
- `ClickEventProbe`：點擊介面與可接線方法，輸出受 UNITY_EDITOR 限制。
- `SelectionRoot`：SelectionBase 輔助 Scene 選取整組物件。
- 目前 32 個 Runtime Script、1 個 Editor Script；完整索引見上層盤點文件，避免本文件重複維護全部類別清單。
- 實際目錄為 `Assets/Scripts/{Cards,Core,Interaction,UI,Utilities}`、`Assets/Editor/`、`Assets/Scenes/`、`Assets/Prefabs/{Core,Interaction,UI}`、`Assets/Data/Cards/`、`Assets/Art/`、`Assets/Fonts/`；沒有 Assets/TheLastPainting/ 套一層的架構。

## 教學邊界與待確認

學生撰寫哪些 Script、教師提供哪些框架與每週進度未定，見 [04_TeachingPlan.md](04_TeachingPlan.md)。不得把現行技術描述解讀為重構授權。Product Name 儲存值與正式名稱的差異、程式殘留舊選單名稱見 README／上層盤點；本次不改任何 Unity 設定或資產。
