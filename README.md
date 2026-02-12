# 工業通訊開發指南

## 專案架構

這是一個工業物聯網通訊庫，支援多種工業協議（Modbus、PLC、CIP、MC、FINS等）。核心設計採用**通訊管道與設備協議分離**的架構。

### 核心元件

- **Ping9719.IoT/** - 主要通訊庫（多目標框架：net45 + netstandard2.0）
  - **Communication/** - 通訊基礎層：`ClientBase`抽象類提供TCP/串口/UDP的統一介面
  - **Modbus/** - Modbus協議實現（RTU/TCP/ASCII）
  - **PLC/** - 各廠牌PLC客戶端（三菱、西門子、歐姆龍、羅克韋爾、汇川）
  - **Device/** - 工業設備驅動（氣密、FCT、雷射刻印、RFID、掃碼、螺絲機、焊接機）
  - **Robot/** - 機器人客戶端（愛普生）
  - **Algorithm/** - 工業演算法（CRC、LRC、配對算法）

- **PLC-ver1/** - 實際生產應用（WinForms + SQL Server + Mitsubishi PLC）
- **ConsoleTest/** - 測試專案
- **Ping9719.IoT.WPF/Avalonia/** - UI控制項庫

### 全部文档：[doc]
[查看 "IoT" 文档 ( "IoT" document)](Ping9719.IoT/docs/README.md)   
[查看 "IoT" 版本文档 ( "IoT" Version document)](Ping9719.IoT/docs/VERSION.md)  

[查看 "IoT.WPF" 文档 ( "IoT.WPF" document)](Ping9719.IoT.WPF/docs/README.md)   
[查看 "IoT.Avalonia" 文档 ( "IoT.Avalonia" document)](Ping9719.IoT.Avalonia/docs/README.md)   
#

### 库：[library]
源代码：[Github (主库)](https://github.com/ping9719/IoT)  
源代码：[Gitee (备用库)](https://gitee.com/ping9719/IoT)   
#
## 關鍵設計模式

### 1. 通訊管道抽象（ClientBase）

所有設備協議通過`ClientBase`抽象類實現傳輸層切換：

```csharp
// 同一設備可用TCP或串口通訊
var client1 = new ModbusTcpClient(new TcpClient(ip, port));
var client2 = new ModbusTcpClient(new SerialPortClient(portName, baudRate));
```

**ConnectionMode三種模式**：
- `None` - 手動管理連線（需要自行Open/Close）
- `AutoOpen` - 自動短連線（每次Send/Receive自動打開並關閉）
- `AutoReconnection` - 自動斷線重連（適合長連線，調用Open後會自動重連）

### 2. 統一的IIoT介面

所有設備客戶端實現`IIoT`介面，提供統一的Read/Write方法：

```csharp
// 泛型讀寫支援bool/int/float等類型
client.Read<bool>("M100");           // 讀取單一位址
client.Read<int>("D200", 5);         // 讀取5個連續位址
client.Write("M100", true);          // 寫入單一值
client.Write("D200", 10, 20, 30);    // 寫入多個值
```

### 3. IoTResult統一返回結果

**所有操作必須檢查`IsSucceed`**：

```csharp
var result = client.Read<bool>("M100");
if (result.IsSucceed) {
    var value = result.Value;
} else {
    var error = result.ErrorText;     // 錯誤訊息
    var request = result.RequestText;  // 請求報文（16進制字串）
    var response = result.ResponseText; // 響應報文
}
```

`IoTResult`包含：
- `IsSucceed` - 成功標誌
- `Value` / `Values` - 返回值
- `ErrorText` - 錯誤訊息
- `Requests/Responses` - 原始報文（byte[]列表）
- `RequestText/ResponseText` - 報文16進制字串（用空格分隔）
- `StartTime/EndTime/TimeConsuming` - 執行時間統計

## PLC地址格式

每種PLC有不同的地址格式：

- **三菱MC協議** (PLC-ver1使用)：`M100`、`D200`、`X10`、`Y20`
- **Modbus**：`s=2;x=3;100`（站號=2;功能碼=3;地址=100）
- **西門子S7**：`DB1.DBW100`、`M100.0`

## 開發實踐

### 新增設備客戶端

1. 在`Device/`或`PLC/`下創建新類，實現`IIoT`介面
2. 構造函數接收`ClientBase`參數，設定通訊參數：
   ```csharp
   Client.TimeOut = 1500;
   Client.ReceiveMode = ReceiveMode.ParseTime(); // 或其他模式
   Client.ConnectionMode = ConnectionMode.AutoReconnection;
   ```
3. 實現Read/Write方法，組裝協議報文，使用`Client.SendReceive()`發送

### ReceiveMode接收模式

- `ParseByteAll()` - 接收所有緩衝區數據
- `ParseTime(ms)` - 接收指定時間內的數據（默認200ms）
- `ParseByteLength(length)` - 接收固定長度
- `ParseToString(endMark, timeout)` - 接收到特定結束符

### 字節序轉換（EndianFormat）

處理不同設備的字節序：`ABCD`、`BADC`、`CDAB`、`DCBA`
使用`EndianConversion`類進行轉換。

### PLC-ver1應用範例

- **Timer輪詢模式**：使用多個Timer分別處理主流程、吸盤、錯誤讀取
- **PlcMapping.cs**：定義PLC地址映射配置類（CarConfig、SuckerConfig等）
- **appsettings.json**：配置PLC IP/端口、資料庫連接字串、輪詢間隔
- **UILogger模式**：自訂Logger將PLC狀態即時輸出到TextBox

## 建置與測試

```powershell
# 建置解決方案
dotnet build Ping9719.IoT.sln

# 建置核心庫（多目標框架）
dotnet build Ping9719.IoT\Ping9719.IoT.csproj

# 執行測試專案
dotnet run --project ConsoleTest\ConsoleTest.csproj
```

## 常見陷阱

1. **不檢查IsSucceed** - 直接取Value會在失敗時拋出異常
2. **ConnectionMode設定錯誤** - 長連線設備用None會導致頻繁連線/斷線
3. **ReceiveMode不匹配** - ParseTime時間太短會截斷報文，太長會降低性能
4. **字節序錯誤** - 讀取多字節數據時未匹配設備的EndianFormat
5. **PLC地址格式錯誤** - 不同協議的地址格式差異大，需查閱對應文檔

## 外部依賴

- **Microsoft.Data.SqlClient** - SQL Server資料庫存取（PLC-ver1）
- **System.IO.Ports** - 串口通訊（僅netstandard2.0需要）
- 無其他第三方依賴，保持輕量
