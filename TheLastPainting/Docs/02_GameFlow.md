# 02 劇情、場景與事件

版本：1.0｜更新日期：2026-11-30｜依據：四個 Scene 的序列化接線與房間控制 Script。完整流程已由使用者測試；本次未重新執行。

## 完整通關路徑

Lobby → Gallery → Atelier → Ending。六種卡牌資料集中見 [01_GameDesign.md](01_GameDesign.md)，實際事件順序與生命週期見 [03_TechnicalDesign.md](03_TechnicalDesign.md)。

## 場景 1：美術館大廳（Lobby）

| 物件 | 操作／結果 |
|---|---|
| NoticeBoard | 點擊顯示展覽館公告與探索指南；同物件保留 ClickEventProbe 除錯元件 |
| OldKey | 點擊取得舊鑰匙卡，來源隱藏 |
| LockedDoor | 拖 OldKey：消耗一張，依 onSuccess 順序 Unlock，再停用接收元件；首次點擊開門，再次點擊進 Gallery |

門的鎖住與解鎖狀態共用 OBJ_LockedDoor 圖，開啟後換 OBJ_OpenedDoor，並非三張不同門圖。

## 場景 2：展覽室（Gallery）

| 物件 | 操作／結果 |
|---|---|
| ExhibitionPlaque、PainterNotes | 點擊讀畫家晚年故事與解謎提示 |
| Fireplace | 可重複收集 Fire，受容量與收集動畫鎖限制 |
| MysteryPainting | Dark 分支接受 Fire 並消耗一張；Reveal 切至 Revealed 分支 |
| OBJ_AncientEmblem | 揭露後可點擊收集古老徽章，一次性 |
| DisplayCabinet | Closed 分支接受 AncientEmblem 並消耗；Open 切到 Opened 分支 |
| OBJ_ArtistBrush | 櫃內畫筆另行點擊收集，一次性；不是開櫃自動發卡 |
| PortalPainting | 使用 ArtistBrush，不消耗，Complete 將未完成入口畫變成完成狀態；下一次點擊開啟畫中門，再點一次才進 Atelier |

## 場景 3：畫家的畫室（Atelier）

| 物件 | 操作／結果 |
|---|---|
| ResearchNotebook、PainterLetter | 點擊閱讀顏料順序與父女回憶的劇情 |
| SpiritLamp | 可重複收集 Fire，來源不消失 |
| RawPigment | 點擊取得原始顏料，一次性 |
| AlchemyDevice | Empty 接受 RawPigment，消耗後變 Loaded；Loaded 接受 Fire，消耗後變 Completed 並顯示 MemoryPigment 產物 |
| MemoryPigment | 煉金完成後另行點擊收集；收集後不因再次調查裝置而重生 |
| FinalPainting | Unfinished 接受 MemoryPigment 並消耗，變 Prepared；再接受 ArtistBrush，不消耗，變 Completed |
| FinalPainting.onCompleted | 完成後顯示完成圖與短提示，等待場景設定的 completionDelay＝4 秒，再經 SceneTransitionTrigger.Load 前往 Ending |
| SelfPortrait（可選） | Fire 消耗後經 Scare 切成 Scared，保留一般點擊提示；不影響主線、不給新卡 |

AlchemyDevice、FinalPainting 由同物件 ICardDropSuccessHandler 推進狀態；onSuccess 不重接同一方法。錯誤階段的卡牌不被接受，也不消耗。FinalPainting 初始化為 Completed 只還原外觀，不自動播放完成事件；完成後點擊不再顯示另一段提示。

## 場景 4：結局（Ending）

Ending.Awake 隱藏 GameUI 的遊戲操作分支；等待獨立轉場完成後展示完整畫作、暗幕、兩段結局文字及 EndingPanel。場景設定為欣賞畫作 5 秒、文字停留各 3.5 秒，實際演出仍由 Ending 欄位控制，不以 Script 預設值替代 Scene 值。

RestartButton 的 SceneTransitionTrigger 設定 sceneName＝Lobby、endCurrentGame＝true；透過獨立轉場物件結束本輪並回 Lobby，詳見技術文件。不沿用「點出口離館，第三房間疊加結局面板」的舊流程。

## 卡牌反應與重複操作

所有主線投放及消耗已列於各房間表。卡牌目標只接受當前設定的一種 CardData；完成後由分支停用、元件停用或動態更新 acceptedCard 防止重複推進，不是通用 oneShot 欄位。

- 無效卡、空白處、被 UI 遮擋的場景目標不消耗。
- 可補充 Fire 在 Gallery／Atelier 皆有來源；只有 Fire 可主動丟棄，不得把舊的「全卡不可丟棄」規則帶回教案。
- 必要卡片有丟棄保護；滿背包時可丟 Fire 後重新收集必要物品。
- 重新開始銷毀本輪 GameData／GameUI，再由 Lobby 建立新物件；房間狀態隨 Scene 重載重建，不靠全域 GameManager 手動清空全部謎題。
