# PLC-ver1 系統流程交接文件

> 撰寫日期：2026-06-15  
> 撰寫人：Alan  
> 此文件說明 PLC-ver1 的主要執行流程，以利後續維護人員快速上手。

---

## 目錄

1. [系統概覽](#1-系統概覽)
2. [輔助工具說明 (UILogger / LogHelper)](#2-輔助工具說明)
3. [PLCRead 主流程](#3-plcread-主流程)
   - 3.1 HandlePlcNormal_Start
   - 3.2 HandlePlcNormal 總覽
   - 3.3 呼叫車輛 (CheckCarCalling) 特殊流程 ⭐
   - 3.4 手動單流程
   - 3.5 自動單流程
   - 3.6 CarWorkCheck 車輛作業邏輯
   - 3.7 CheckNumberLegit 存入座標驗證
4. [SuckerRead 吸盤流程](#4-suckerread-吸盤流程)
   - 4.1 手動單吸盤
   - 4.2 自動單吸盤（含平行運作觸發）
5. [平行運作邏輯 (CallOtherAGV)](#5-平行運作邏輯) ⭐
   - 5.1 CallOtherAGV — 手動單平行
   - 5.2 CallOtherAGV_Auto — 自動單平行
6. [UpdateOrderAlrqty 完成邏輯](#6-updateorderalrqty-完成邏輯)
7. [ErrorRead 錯誤處理](#7-errorread-錯誤處理)
8. [流程圖（Mermaid）](#8-流程圖)
9. [流程圖產圖 Prompt](#9-流程圖產圖-prompt)

---

## 1. 系統概覽

**PLC-ver1** 是一套 WCS（Warehouse Control System）軟體，以 WinForms (.NET 8) 撰寫，負責協調自動化立體倉庫（ASRS）中的搬運車輛與吸盤機械手臂，透過 Mitsubishi PLC 發送／接收控制訊號。

### 1.1 主要元件

| 元件 | 說明 |
|------|------|
| `car1` / `car2` | 倉庫內的搬運車（AGV），負責取放棧板 |
| `car3` | 傑群廠商車輛，本系統不直接控制，通常作為「不做事的 agvidin」，直接視為完成 |
| 吸盤 (Sucker) | 機械手臂，負責將棧板從一輛車搬移到另一輛車 |
| `WCS_Task` | 資料庫任務佇列，依 `allseq` 欄位排序，依序執行 |
| `ioTimer` | 主流程 Timer，每隔固定毫秒觸發一次 `PLCRead` |
| `suckerTimer` | 吸盤流程 Timer，觸發 `SuckerRead`（由主流程在條件滿足時啟動，執行完畢後停止） |
| `errorTimer` | 錯誤偵測 Timer，**全程持續執行**，觸發 `ErrorRead` |

### 1.2 重要 PLC 旗標

| 點位 | 說明 |
|------|------|
| `M150` | PLC 異常旗標，為 true 代表設備有錯誤 |
| `M4000` | PC 使用中旗標，PC 寫入時設為 true，防止 PLC 側干預 |
| `M4008` | 允許寫入存入座標旗標，配合 `CheckNumberLegit` 使用 |
| `M4013` | 現場人員操作中旗標，為 true 時系統暫停自動流程 |
| `M301` | 車一（car1）正在動作中 |
| `M601` | 車二（car2）正在動作中 |

### 1.3 PLCstart 欄位值說明

`WCS_Task.PLCstart` 欄位控制目前任務需要進行的 PLC 作業類型：

| 值 | 意義 |
|----|------|
| `""` / `"N"` | 尚未排程 / 不需要 PLC 溝通 |
| `"Y"` | 需要自動吸盤作業（PLC 控制吸盤） |
| `"C"` | 現場人員手動吸盤，PC 只負責派車到位 |
| `"Y2"` | 平行運作旗標 — 自動吸盤（由 `CallOtherAGV_Auto` 寫入，代表可平行啟動的任務） |
| `"C2"` | 平行運作旗標 — 手動吸盤（由 `CallOtherAGV` 查詢，代表可在前一筆 C 單作業期間同時派車） |

### 1.4 asrstype 欄位值說明

| 值 | 意義 |
|----|------|
| `"0"` | 手動單 — 通常是非 ASRS 作業，車子到外面位置即可，吸盤由現場人員手動操作 |
| `"1"` | 自動單 — ASRS 作業，車子需到吸盤位置，由系統自動啟動吸盤 |

---

## 2. 輔助工具說明

這些工具貫穿整個流程，但並非主要業務邏輯，簡單了解即可。

### UILogger（`debugLogger` / `countLogger`）

- **用途**：將執行訊息即時顯示在主畫面的 TextBox 上，純粹用於畫面呈現，**不寫入資料庫**。
- `debugLogger`：顯示詳細的 Debug / Info / Warning 訊息（對應畫面上的 `tbTestMsg`）。
- `countLogger`：顯示作業進度，例如「已完成 N 片」（對應畫面上的 `tbCount`）。
- 方法有 `Info()`、`Debug()`、`Warning()`、`Clear()`，視重要程度使用。

### LogHelper（`log`）

- **用途**：將重要操作事件寫入資料庫 `WCS_OperationLog`，留存完整作業紀錄供追查。
- 常見呼叫點：「啟動車一」、「車一動作中」、「車一動作完成」、「吸盤啟動」、「吸盤完成一次」、「工單完成」、「錯誤」等。

---

## 3. PLCRead 主流程

> `ioTimer` 每個 tick 呼叫 `PLCRead()`。

```
PLCRead()
 │
 ├─ getAllPLCData()          ← 讀取所有 PLC 點位，更新畫面左側狀態 TextBox
 │
 ├─ 讀 M150 (PLC 有異常?)
 │    └─ YES → HandlePlcError() → return
 │
 ├─ 讀 M4013 (現場人員操作中?)
 │    └─ YES → HandleOnSiteActioning() → return
 │
 └─ 正常 → HandlePlcNormal_Start()
            HandlePlcNormal()
```

### 3.1 HandlePlcNormal_Start()

每次進入正常流程前的前置清理：

- 若 `WCS_PLC_Status.plcstatue` 是 `'E'`（錯誤中）→ 更新回 `''`（已恢復）
- 若 `WCS_PLC_Status.plcstatue` 是 `'HW'`（人機操作中）→ 更新回 `''`（已恢復）

---

### 3.2 HandlePlcNormal 總覽

```
HandlePlcNormal()
 │
 ├─ [步驟 1] CheckUIStop()
 │    └─ webstatus = 'P' (緊急停止)? YES → M4000=false → return
 │
 ├─ [步驟 2] CheckCarCalling()               ← 詳見 3.3
 │    └─ webstatus = 'Call' (呼叫車輛)? YES → 呼叫車輛特殊流程 → return
 │
 ├─ [步驟 3] 從 WCS_Task 讀取 TOP 1 (ORDER BY allseq)
 │    └─ 無任務? → M4000=false → return
 │
 └─ [步驟 4] PLCstart == "Y" 或 "C"?
      ├─ NO → M4000=false → return (此單尚不需要 PLC 溝通)
      │
      └─ YES
           M4000=true (標記 PC 使用中)
           讀 M301/M601 (判斷哪台車可以使用)
           │
           ├─ 手動單 (asrstype="0") 或 taskRunningM=true → 詳見 3.4
           ├─ 自動單 (asrstype="1") 或 taskRunningA=true → 詳見 3.5
           └─ 都不符合 (車輛忙碌中) → return (等下次 tick)
```

---

### 3.3 呼叫車輛 (CheckCarCalling) 特殊流程 ⭐

> 此流程**不消費 WCS_Task**，而是透過 `WCS_PLC_Status.webstatus = 'Call'` 觸發，是一個獨立的旁路流程。

**觸發來源**：主畫面 UI 上方「呼叫車輛」按鈕（由 Web 或上位系統寫入 `WCS_PLC_Status`）。

```
[UI/Web 端按下「呼叫車輛」]
    ↓
WCS_PLC_Status 設定:
  webstatus = 'Call'
  agvid = '指定車號'
  aisleno / bayno / levelno = '目標座標'
    ↓
[PLCRead → HandlePlcNormal → 步驟 2]
    ↓
CheckCarCalling() 偵測到 webstatus = 'Call'
    ↓
M4000 = true（標記 PC 使用中）
    ↓
FillTaskInfoWithStatus()
  ← 從 WCS_PLC_Status 讀取，填入 _taskInfo
     _taskInfo.agvid = 指定車號
     _taskInfo.aisleno/bayno/levelno = 目標座標
     _taskInfo.asrstype = "0"（固定，不走吸盤）
     _taskInfo.PLCstart = "C"（固定）
    ↓
CarWorkCheck(agvid, "out", _taskInfo, writeLog=false)
  ← 下令指定車輛前往指定位置（不寫 Log）
    ↓
[每次 tick 等待車輛抵達]
    ↓ (到達後 CarWorkCheck 回傳 true)
HandalCallCarFinish()
  ← UPDATE WCS_PLC_Status SET webstatus = ''
  ← 清除呼叫狀態
    ↓
return（後續 tick 自動恢復正常任務流程）
```

> **重點**：
> - 呼叫車輛期間 **不會** 啟動吸盤。
> - 此流程是利用 `CarWorkCheck` 的派車邏輯，但只等車到達，不進吸盤。
> - `HandlePlcNormal` 的步驟 2 **優先於** 步驟 3（讀任務），因此呼叫車輛中不會去執行任務佇列。

---

### 3.4 手動單流程 (HandlePlcNormal 內)

```
手動單（asrstype="0"，PLCstart="Y" 或 "C"）
 │
 taskRunningM = true（標記手動單執行中，讓後續 tick 跳過 isManualCanExecute 判斷直接進來）
 │
 ├─ CheckNumberLegit(agvid)   ← 驗證 PLC 存入座標合理
 │    └─ 不合理 → return（等下次 tick 寫入正確座標）
 │
 ├─ UpdateOrderStatus()       ← 更新 WCS_Task.dstatus=2、WCS_TransOrder_d.dstatus=2
 │
 ├─ CarWorkCheck(agvid, "out", _taskInfo)   ← 詳見 3.6
 │    └─ 未到達 → return
 │
 └─ 到達後:
      ├─ PLCstart == "Y" → 停 ioTimer，啟動 suckerTimer   ← 進入 SuckerRead 吸盤流程
      │    taskRunningM = false
      │
      └─ PLCstart == "C" (手動吸盤，現場人員作業中)
           CallOtherAGV()   ← 詳見 5.1，趁現場人員作業時平行派另一台車
           ├─ 回傳 true  → taskRunningM = false（主任務也視為完成，進下一單）
           └─ 回傳 false → return（繼續等待，下次 tick 再呼叫）
```

> **注意**：手動單 PLCstart=="C" 時，主任務（car 已到位）和 `CallOtherAGV` 的平行任務要**同時完成**，`taskRunningM` 才會清除。

---

### 3.5 自動單流程 (HandlePlcNormal 內)

```
自動單（asrstype="1"，PLCstart="Y" 或 "C"）
 │
 taskRunningA = true
 │
 ├─ CheckNumberLegit(agvid) AND CheckNumberLegit(agvidin)
 │    └─ 任一不合理 → return
 │
 ├─ UpdateOrderStatus()
 │
 ├─ CarWorkCheck(agvid, "out")    ← agvid 車去取出棧板
 │    └─ 未到達 → return
 │
 ├─ agvid 車完成後，依 agvidin 處理:
 │    ├─ agvidin == "car2" 或 "car1"
 │    │    CarWorkCheck(agvidin, "in")  ← agvidin 車去對應位置
 │    │    └─ 未到達 → return（只有 agvid 車完成才啟動 agvidin 車）
 │    │
 │    └─ agvidin == "car3"
 │         不派車，直接視為 car2/car1 完成（car3 不受本系統控制）
 │
 └─ 兩車都完成後:
      ├─ PLCstart == "Y" → 停 ioTimer，啟動 suckerTimer   ← 進入 SuckerRead 吸盤流程
      └─ PLCstart == "C" → 僅 Log，不啟動吸盤（現場人員作業）
```

> **注意**：自動單 PLCstart=="C" 時，**不呼叫 CallOtherAGV**，平行邏輯移至 SuckerRead 的 `CallOtherAGV_Auto()` 處理（因為自動單的平行是在吸盤作業「同時」派另一台車）。

---

### 3.6 CarWorkCheck 車輛作業邏輯

> **功能**：確認指定車輛已取到正確棧板並抵達指定位置，否則下令出發。  
> **回傳**：抵達且棧板正確 → `true`；否則 → `false`。

```
CarWorkCheck(carid, move, taskInfo)
 │
 ├─ 根據 PLCstart 設定板材旗標（M1556=4*8, M1557=5*10）
 │
 ├─ 讀取車的狀態:
 │    havePlate     ← 車上是否有棧板
 │    carWorking    ← 車是否動作中
 │    carArriveMid  ← 車是否抵達吸盤位置（asrstype="1" 時使用）
 │    carArriveBack ← 車是否抵達外面位置（asrstype="0" 時使用）
 │    carArrive = asrstype=="1" ? carArriveMid : carArriveBack
 │
 ├─ havePlate? → 讀上次取出座標 → 判斷 sameLocation
 │
 ├─ 需要出發（!sameLocation 或 !havePlate）且車沒有在動作中?
 │    → 寫目標座標到 PLC（aisleno, bayno, levelno）
 │    → Thread.Sleep(1000)（確保資料寫入穩定）
 │    → ConfirmActivate(carAddress.carActive)  ← 確保車啟動並確認
 │    → WriteWCSLog("啟動車X")
 │    → return false
 │
 ├─ 車在動作中且尚未記錄?
 │    → WriteWCSLog("車X動作中")（只記一次）
 │    → return false
 │
 ├─ havePlate && sameLocation && carArrive?
 │    → WriteWCSLog("車X動作完成")
 │    → return true  ✅
 │
 └─ 車有正確棧板但停在錯誤位置（沒有在動作中）?
      → ConfirmActivate(moveToMiddle 或 moveToBack)  ← 補正位置
      → return false
```

**ConfirmActivate(address)**：迴圈寫入啟動訊號，直到 PLC 回應「開始動作」才停止，確保訊號確實被 PLC 接收。

---

### 3.7 CheckNumberLegit 存入座標驗證

> **用途**：防止車輛存入座標為 `0,0,0`（不合理值），避免棧板放到錯誤位置。

```
CheckNumberLegit(agvid)
 │
 ├─ 讀 PLC 存入座標（aisleIn, bayIn, levelIn）
 ├─ 讀 M4008（canWriteIn，是否允許寫入存入座標）
 ├─ 讀 havePlate（有棧板才需要判斷）
 │
 ├─ 座標合理（非 0,0,0）或無棧板 → return true  ✅
 │
 └─ 座標不合理 且有棧板:
      ├─ M4008 = false → 寫 M4008=true（申請寫入權限）→ return false
      └─ M4008 = true  → 讀上次取出座標 → 寫入存入座標 → return false
         （下次 tick 確認已寫入完成再回 true）
```

> **說明**：`M4008` 是一個握手旗標，PC 端設 true 表示「我要寫入了」，`ConfirmActivate` 在車啟動後會把它清掉，代表寫入完成。

---

## 4. SuckerRead 吸盤流程

> `suckerTimer` 每個 tick 呼叫 `SuckerRead()`。  
> 此 Timer 由 PLCRead 主流程在「車輛到位、條件滿足」時才啟動，執行完成後停止並重啟 `ioTimer`。

```
SuckerRead()
 │
 ├─ getAllPLCData()
 │
 ├─ 讀 M150 → 有錯 → HandlePlcError() → return
 ├─ 讀 M4013 → 現場操作 → HandleOnSiteActioning() → return
 ├─ !suckerReady 或 isStop → ResetCustomFlag() → return
 │
 └─ 吸盤 Ready 且未緊急停止:
      ├─ 手動單 (asrstype="0") → 詳見 4.1
      └─ 自動單 (asrstype="1") → 詳見 4.2
```

---

### 4.1 SuckerRead 手動單

> 手動單（傑群環境）基本不走自動吸盤，此流程較少用到。

```
手動單吸盤
 │
 ├─ agvid=="car1" && !suckerWorking → ConfirmActivate(oneToThree)  ← 吸盤 車一→車三
 ├─ agvid=="car2" && !suckerWorking → ConfirmActivate(twoToThree)  ← 吸盤 車二→車三
 │
 └─ 等待 finishOnce（PLC 旗標，代表吸盤完成一次動作）:
      suckerTimer.Stop()
      alrqty++
      UpdateOrderAlrqty()
      ├─ alrqty != qty → ioTimer.Start()（回主流程繼續下一片）→ return
      └─ alrqty == qty → Reset() + ioTimer.Start()（工單完成，取下一單）
```

---

### 4.2 SuckerRead 自動單（含平行運作觸發）

```
自動單吸盤
 │
 ├─ 先寫板厚到 D930（給 PLC 知道這片板材厚度）
 │
 ├─ 根據 agvid/agvidin 決定吸盤方向:
 │    car1 → car2: ConfirmActivate(oneToTwo)
 │    car2 → car1: ConfirmActivate(twoToOne)
 │    car1 → car3: ConfirmActivate(oneToThree),  parCheck=true  ← 啟用平行檢查旗標
 │    car2 → car3: ConfirmActivate(twoToThree),  parCheck=true  ← 啟用平行檢查旗標
 │
 ├─ parCheck == true?    ← agvidin 是 car3 時（吸到車三，另一台車可以平行動作）
 │    └─ CallOtherAGV_Auto()   ← 詳見 5.2
 │         ├─ return true  → parCheck=false, taskRunningA=false（平行任務完成）
 │         └─ return false → 繼續等待（下次 tick 再呼叫）
 │
 ├─ 記錄吸盤動作中 Log（只記一次，suckerWorkingLogged）
 │
 └─ 等待 finishOnce:
      suckerTimer.Stop()
      alrqty++
      WriteWCSLog("吸盤完成一次")
      UpdateOrderAlrqty()
      ├─ alrqty != qty → ioTimer.Start()（回主流程繼續下一片）→ return
      └─ alrqty == qty → WriteWCSLog("工單完成") + Reset() + 清空 UI Log + ioTimer.Start()
```

---

## 5. 平行運作邏輯 ⭐

### 核心概念

平行運作是指：**主任務的車已到位、現場在作業（或吸盤在動作）的期間**，同時讓另一台車去執行另一個任務，不讓車輛閒置。

有兩種情境：

| 情境 | 函式 | 呼叫時機 |
|------|------|----------|
| 手動單平行 | `CallOtherAGV()` | 主任務 PLCstart="C"，車已到位，每次 tick 呼叫 |
| 自動單平行 | `CallOtherAGV_Auto()` | 自動單吸盤啟動後，agvidin="car3"，parCheck=true，每次 tick 呼叫 |

---

### 5.1 CallOtherAGV() — 手動單平行

> **查詢條件**：`WCS_Task WHERE PLCstart = 'C2'`  
> `PLCstart='C2'` 代表「這筆任務指定在前一筆 C 單執行期間平行派車」，需在 DB 中預先設好。

```
CallOtherAGV()
 │
 ├─ SELECT TOP 1 FROM WCS_Task WHERE PLCstart='C2'
 │
 ├─ 無結果 → return true（不需要平行，或平行已完成）
 │
 └─ 有結果 → 填入 _taskInfo2
      UpdateOrderStatus(_taskInfo2)（更新 C2 任務狀態為進行中）
      │
      ├─ CheckNumberLegit(_taskInfo2.agvid)
      │    └─ 不合理 → return false
      │
      └─ CarWorkCheck(_taskInfo2.agvid, "out", _taskInfo2)
           ├─ 未完成 → return false（車還在路上，下次 tick 繼續）
           └─ 完成   → return true  ✅（平行車輛到位，通知主流程可以結束）
```

**完整呼叫情境**（在主流程 `HandlePlcNormal` 手動單 PLCstart="C" 分支）：

```
主任務車已到位（CarWorkCheck 回 true）且 PLCstart=="C"
    ↓
每次 tick 呼叫 CallOtherAGV()
    ↓
[直到平行任務車輛也到位，回傳 true]
    ↓
taskRunningM = false（手動單結束，進入下一單）
```

---

### 5.2 CallOtherAGV_Auto() — 自動單平行

> **查詢條件**：`WCS_Task WHERE NOT (目前 wcstono + wcstosno) AND asrstype='1' ORDER BY allseq ASC`  
> 排除目前正在執行的任務，找下一筆可以平行處理的自動單。

```
CallOtherAGV_Auto()
 │
 ├─ SELECT TOP 1 排除目前任務、asrstype='1'、ORDER BY allseq
 │
 ├─ 無結果 → return true（不需要平行）
 │
 └─ 有結果 → 填入 _taskInfo2
      UpdateOrderStatus(_taskInfo2)
      │
      ├─ [情況 A] 同調撥單號（_taskInfo2.wcstono == _taskInfo.wcstono）
      │    ← 代表下一個項目是同一個調撥單的後續動作
      │    agvid 改為相反車（car1 ↔ car2）
      │    UpdateAgvId() + 寫 PLCstart='Y2'（標記為平行自動吸盤）
      │    CheckNumberLegit(_taskInfo2.agvid)  → 不合理 return false
      │    CarWorkCheck(_taskInfo2.agvid, "out", _taskInfo2)
      │    ├─ 未完成 → return false
      │    └─ 完成   → return true  ✅
      │
      └─ [情況 B] 不同調撥單號（_taskInfo2.wcstono != _taskInfo.wcstono）
           │
           ├─ 兩個任務使用相同 agvid（同一台車）→ return true（無法平行，等主任務結束）
           │
           └─ 不同車:
                更新 _taskInfo2.PLCstart:
                  asrstype="0" → 'C2'（手動吸盤平行旗標）
                  asrstype="1" → 'Y2'（自動吸盤平行旗標）
                CheckNumberLegit  → 不合理 return false
                CarWorkCheck("out")
                ├─ 未完成 → return false
                └─ 完成   → return true  ✅
```

**情況 A 說明**：同一個調撥單，agvid 車已在吸盤作業（→ car3），下一個項目要用「相反的那台車」搬，所以直接把 agvid 反轉並開始派車。

**情況 B 說明**：不同調撥單，各自有自己的 agvid，只要不是同一台車就可以平行。把下一筆的 `PLCstart` 更新為 `Y2` 或 `C2` 後開始派車。

---

## 6. UpdateOrderAlrqty 完成邏輯

> 每次吸盤完成一次動作後呼叫，負責更新資料庫作業進度，並在全部完成時觸發收尾動作。

```
UpdateOrderAlrqty(qty, alrqty, wcstono, wcstosno, movetype)
 │
 ├─ alrqty != qty（尚未完成）
 │    UPDATE WCS_Task.alrqty         ← 更新已完成數量
 │    UPDATE WCS_TransOrder_d.alrqty
 │
 └─ alrqty == qty（全部完成）
      DELETE WCS_Task（刪除此筆任務）
      UPDATE WCS_TransOrder_d SET dstatus=3, endtime=NOW, alrqty
      EXEC FNWcs_WcsMStatus（SP，更新調撥單頭檔狀態）
      │
      ├─ 若為自動單（asrstype="1"）:
      │    UPDATE WCS_Task SET alrtotalqty+1（同單號統計完成數）
      │    查下一筆 Task（by allseq）:
      │    ├─ 下一筆是自動單        → SET PLCstart='Y'（啟動下一筆）
      │    └─ 下一筆是手動單 且 PLCstart='C2' → SET PLCstart='C'（恢復為一般 C 單）
      │
      └─ 呼叫 SP FNInv_Handle_WCS_TransOrder_d（處理庫存異動，含入/出庫）
```

---

## 7. ErrorRead 錯誤處理

> `errorTimer` 全程持續執行，無論 `ioTimer` 或 `suckerTimer` 是否在運行。

```
ErrorRead()（每隔 errorLoopInterval ms）
 │
 ├─ 讀 M150 → 有錯 → HandlePlcError() → return
 ├─ 讀 M4013 → 現場操作 → HandleOnSiteActioning() → return
 └─ 正常 且 ioTimer 與 suckerTimer 都關閉
      → 重啟 ioTimer（主流程恢復，避免因異常結束後系統卡死）
```

### HandlePlcError() 處理流程

1. 停止 `ioTimer` + `suckerTimer`
2. `ResetCustomFlag()`（重置所有自訂旗標）
3. `M4000=false`，`plcAction=0`
4. 更新 `WCS_PLC_Status.plcstatue='E'`，寫入 `er_code`
5. 更新 `WCS_Task`：`plcstatus=1, PLCstart='N', dstatus='1'`（中斷所有進行中任務）
6. 將 `dstatus=2` 的 `WCS_TransOrder_d` 還原為 `dstatus=1`
7. 呼叫 SP `FNWcs_WcsMStatus` 更新頭檔

### HandleOnSiteActioning() 處理流程

1. `ResetCustomFlag()`
2. 更新 `WCS_PLC_Status.plcstatue='HW'`
3. 更新 `WCS_Task`：`PLCstart='', dstatus='1'`（清空任務，等重新排程）

---

## 8. 流程圖

以下是整體主流程的 Mermaid 圖，可貼入 [Mermaid Live Editor](https://mermaid.live/) 或支援 Mermaid 的文件工具渲染：

```mermaid
flowchart TD
    START(["ioTimer Tick"]) --> A["getAllPLCData()"]
    A --> B{"M150 異常?"}
    B -->|YES| B1["HandlePlcError()"]
    B -->|NO| C{"M4013 現場操作?"}
    C -->|YES| C1["HandleOnSiteActioning()"]
    C -->|NO| D["HandlePlcNormal_Start()"]
    D --> E["HandlePlcNormal()"]

    E --> E1{"CheckUIStop()\n webstatus='P'?"}
    E1 -->|YES| E1a["M4000=false → return"]
    E1 -->|NO| E2{"CheckCarCalling()\n webstatus='Call'?"}

    E2 -->|YES| CALL1["FillTaskInfoWithStatus()"]
    CALL1 --> CALL2["CarWorkCheck(agvid, out)\n writeLog=false"]
    CALL2 -->|未到達| CALLR["return (等下次 tick)"]
    CALL2 -->|到達| CALL3["HandalCallCarFinish()\n清除 webstatus → return"]

    E2 -->|NO| E3["讀 WCS_Task TOP 1\n ORDER BY allseq"]
    E3 -->|無任務| E3a["M4000=false → return"]
    E3 -->|有任務| E4{"PLCstart ==\n'Y' 或 'C'?"}
    E4 -->|NO| E4a["M4000=false → return"]
    E4 -->|YES| E5["M4000=true\n讀 M301/M601"]

    E5 --> E6{"asrstype?"}
    E6 -->|"'0' 手動單\nor taskRunningM"| M1["taskRunningM=true\nCheckNumberLegit(agvid)"]
    E6 -->|"'1' 自動單\nor taskRunningA"| A1["taskRunningA=true\nCheckNumberLegit(agvid+agvidin)"]
    E6 -->|車忙碌中| E6r["return"]

    M1 -->|不合理| M1r["return"]
    M1 -->|合理| M2["UpdateOrderStatus()\nCarWorkCheck(agvid, out)"]
    M2 -->|未到達| M2r["return"]
    M2 -->|到達 PLCstart=Y| M3["停 ioTimer\n啟動 suckerTimer"]
    M2 -->|到達 PLCstart=C| M4["CallOtherAGV()"]
    M4 -->|true| M4a["taskRunningM=false"]
    M4 -->|false| M4r["return (等下次 tick)"]

    A1 -->|不合理| A1r["return"]
    A1 -->|合理| A2["UpdateOrderStatus()\nCarWorkCheck(agvid, out)"]
    A2 -->|未到達| A2r["return"]
    A2 -->|到達| A3{"agvidin?"}
    A3 -->|car2/car1| A4["CarWorkCheck(agvidin, in)"]
    A3 -->|car3| A5["car2DoneWork=true\n(car3不做事)"]
    A4 -->|未到達| A4r["return"]
    A4 -->|到達| A6{"PLCstart?"}
    A5 --> A6
    A6 -->|Y| A7["停 ioTimer\n啟動 suckerTimer"]
    A6 -->|C| A8["Log only\n等下次 tick"]

    M3 --> SUCKER
    A7 --> SUCKER

    subgraph SUCKER ["SuckerRead (suckerTimer Tick)"]
        direction TB
        S0["getAllPLCData()"] --> S1{"M150 or M4013?"}
        S1 -->|YES| S1a["HandlePlcError/OnSite → return"]
        S1 -->|NO| S2{"suckerReady\n且未停止?"}
        S2 -->|NO| S2a["ResetCustomFlag → return"]
        S2 -->|YES| S3{"asrstype?"}

        S3 -->|"'0' 手動單"| SM1["ConfirmActivate(oneToThree/twoToThree)"]
        SM1 --> SM2{"finishOnce?"}
        SM2 -->|NO| SM2r["return"]
        SM2 -->|YES| SM3["suckerTimer.Stop()\nalrqty++\nUpdateOrderAlrqty()"]
        SM3 -->|未完成| SM4["ioTimer.Start() → return"]
        SM3 -->|完成| SM5["Reset() + ioTimer.Start()"]

        S3 -->|"'1' 自動單"| SA1["寫 D930 板厚\nConfirmActivate(依 agvid/agvidin)"]
        SA1 -->|agvidin=car3| PAR["parCheck=true\nCallOtherAGV_Auto()"]
        PAR -->|true| PAR1["parCheck=false\ntaskRunningA=false"]
        PAR -->|false| PAR2["return (等下次 tick)"]
        SA1 --> SA2{"finishOnce?"}
        PAR1 --> SA2
        SA2 -->|NO| SA2r["return"]
        SA2 -->|YES| SA3["suckerTimer.Stop()\nalrqty++\nLog + UpdateOrderAlrqty()"]
        SA3 -->|未完成| SA4["ioTimer.Start() → return"]
        SA3 -->|完成| SA5["Reset() + 清空 UI Log\nioTimer.Start()"]
    end
```

---

## 9. 流程圖產圖 Prompt

若上方 Mermaid 圖在您使用的工具中渲染效果不佳，可將以下 Prompt 貼入 ChatGPT、Claude 或其他 AI 工具請其產生圖片或調整格式：

---

**Prompt（繁體中文描述版）：**

```
請幫我畫一張 PLC 倉儲控制系統的流程圖，包含以下兩個主要迴圈：

【PLCRead 主流程（ioTimer 觸發）】
入口 → 讀所有 PLC 資料 → 
  若 M150 有異常 → HandlePlcError → 結束
  若 M4013 現場操作中 → HandleOnSiteActioning → 結束
  否則 → HandlePlcNormal_Start → HandlePlcNormal

HandlePlcNormal 細節：
1. CheckUIStop（查 webstatus='P'）：是 → return
2. CheckCarCalling（查 webstatus='Call'）：是 →
   FillTaskInfoWithStatus（從 WCS_PLC_Status 填入車號與座標）→
   CarWorkCheck（派車前往）→ 未到達 return；到達 → HandalCallCarFinish（清除 webstatus）→ return
3. 讀 WCS_Task TOP 1 by allseq：無任務 → M4000=false → return
4. PLCstart 是否為 Y 或 C：否 → M4000=false → return
5. 設 M4000=true，判斷單別：
   手動單（asrstype=0）：taskRunningM=true → CheckNumberLegit → UpdateOrderStatus → CarWorkCheck(out)
     → 到達且PLCstart=Y：停 ioTimer，啟動 suckerTimer
     → 到達且PLCstart=C：呼叫 CallOtherAGV() → 完成：taskRunningM=false
   自動單（asrstype=1）：taskRunningA=true → CheckNumberLegit（兩車）→ UpdateOrderStatus →
     CarWorkCheck(agvid, out) → 完成後 agvidin=car2/car1：CarWorkCheck(in)；agvidin=car3：視為完成
     → 兩車完成且PLCstart=Y：停 ioTimer，啟動 suckerTimer

【SuckerRead 吸盤流程（suckerTimer 觸發）】
入口 → 讀資料 → 檢查異常/現場/停止（有則中止）
手動單：ConfirmActivate（吸盤）→ 等 finishOnce → alrqty++ → 未完成：重啟 ioTimer；完成：Reset + 重啟 ioTimer
自動單：寫板厚 → ConfirmActivate（依 agvid/agvidin 方向）→
  若 agvidin=car3：parCheck=true → 每 tick 呼叫 CallOtherAGV_Auto() → 完成：parCheck=false, taskRunningA=false
  等 finishOnce → alrqty++ → 未完成：重啟 ioTimer；完成：Reset + 清 UI Log + 重啟 ioTimer

【CallOtherAGV 手動單平行】
查 WCS_Task WHERE PLCstart='C2'：無 → return true；有 → CheckNumberLegit + CarWorkCheck → 完成 return true；未完成 return false

【CallOtherAGV_Auto 自動單平行】
查下一筆 asrstype=1 排除目前任務：無 → return true
同調撥單號：把 agvid 改成相反車，UpdateAgvId + PLCstart='Y2' + CheckNumberLegit + CarWorkCheck → 完成 return true
不同調撥單號：同車 → return true（無法平行）；不同車：更新 PLCstart='C2'/'Y2' + CarWorkCheck → 完成 return true
```

---

*文件結束*
