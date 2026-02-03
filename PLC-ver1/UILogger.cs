using System.Text;

namespace PLC_ver1
{
    /// <summary>
    /// UI日誌管理類別，用於統一管理 TextBox 的訊息顯示
    /// 支援自動時間戳、訊息類型、行數限制等功能
    /// </summary>
    public class UILogger
    {
        private readonly TextBox _targetTextBox;
        private readonly StringBuilder _messageBuffer;
        private readonly int _maxLines;
        private readonly bool _autoScroll;
        private readonly bool _showTimestamp;
        private int _currentLineCount;

        /// <summary>
        /// 建立 UILogger 實例
        /// </summary>
        /// <param name="targetTextBox">要輸出的 TextBox 控件</param>
        /// <param name="maxLines">最大保留行數，0 表示無限制</param>
        /// <param name="autoScroll">是否自動捲動到最新訊息</param>
        /// <param name="showTimestamp">是否顯示時間戳</param>
        public UILogger(TextBox targetTextBox, int maxLines = 1000, bool autoScroll = true, bool showTimestamp = true)
        {
            _targetTextBox = targetTextBox ?? throw new ArgumentNullException(nameof(targetTextBox));
            _messageBuffer = new StringBuilder();
            _maxLines = maxLines;
            _autoScroll = autoScroll;
            _showTimestamp = showTimestamp;
            _currentLineCount = 0;
        }

        /// <summary>
        /// 寫入一般訊息
        /// </summary>
        public void Info(string message)
        {
            WriteMessage("INFO", message);
        }

        /// <summary>
        /// 寫入除錯訊息
        /// </summary>
        public void Debug(string message)
        {
            WriteMessage("DEBUG", message);
        }

        /// <summary>
        /// 寫入警告訊息
        /// </summary>
        public void Warning(string message)
        {
            WriteMessage("WARN", message);
        }

        /// <summary>
        /// 寫入錯誤訊息
        /// </summary>
        public void Error(string message)
        {
            WriteMessage("ERROR", message);
        }

        /// <summary>
        /// 寫入訊息（不帶類型標籤）
        /// </summary>
        public void Write(string message)
        {
            WriteMessage(null, message);
        }

        /// <summary>
        /// 寫入訊息並換行（不帶類型標籤）
        /// </summary>
        public void WriteLine(string message)
        {
            WriteMessage(null, message);
        }

        /// <summary>
        /// 清空所有訊息
        /// </summary>
        public void Clear()
        {
            if (_targetTextBox.InvokeRequired)
            {
                _targetTextBox.Invoke(new Action(() =>
                {
                    _targetTextBox.Clear();
                    _messageBuffer.Clear();
                    _currentLineCount = 0;
                }));
            }
            else
            {
                _targetTextBox.Clear();
                _messageBuffer.Clear();
                _currentLineCount = 0;
            }
        }

        /// <summary>
        /// 匯出目前所有訊息到檔案
        /// </summary>
        public void ExportToFile(string filePath)
        {
            File.WriteAllText(filePath, _targetTextBox.Text);
        }

        /// <summary>
        /// 核心寫入方法
        /// </summary>
        private void WriteMessage(string? level, string message)
        {
            if (string.IsNullOrEmpty(message))
                return;

            // 建立格式化訊息
            string formattedMessage = FormatMessage(level, message);

            // 檢查是否需要在 UI 執行緒上執行
            if (_targetTextBox.InvokeRequired)
            {
                _targetTextBox.Invoke(new Action(() => AppendToTextBox(formattedMessage)));
            }
            else
            {
                AppendToTextBox(formattedMessage);
            }
        }

        /// <summary>
        /// 格式化訊息
        /// </summary>
        private string FormatMessage(string? level, string message)
        {
            var sb = new StringBuilder();

            // 加上時間戳
            if (_showTimestamp)
            {
                sb.Append($"[{DateTime.Now:HH:mm:ss.fff}] ");
            }

            // 加上訊息類型
            if (!string.IsNullOrEmpty(level))
            {
                sb.Append($"[{level}] ");
            }

            // 加上訊息內容
            sb.Append(message);
            sb.AppendLine();

            return sb.ToString();
        }

        /// <summary>
        /// 附加訊息到 TextBox
        /// </summary>
        private void AppendToTextBox(string message)
        {
            _currentLineCount++;

            // 檢查是否超過最大行數限制
            if (_maxLines > 0 && _currentLineCount > _maxLines)
            {
                TrimLines();
            }

            // 附加訊息
            _targetTextBox.AppendText(message);

            // 自動捲動到最新訊息
            if (_autoScroll)
            {
                _targetTextBox.SelectionStart = _targetTextBox.Text.Length;
                _targetTextBox.ScrollToCaret();
            }
        }

        /// <summary>
        /// 移除超過限制的行數
        /// </summary>
        private void TrimLines()
        {
            var lines = _targetTextBox.Lines;
            if (lines.Length <= _maxLines)
                return;

            // 保留最新的 maxLines 行
            int linesToRemove = lines.Length - _maxLines;
            var newLines = lines.Skip(linesToRemove).ToArray();
            _targetTextBox.Lines = newLines;
            _currentLineCount = newLines.Length;
        }
    }

    /// <summary>
    /// 簡化版的日誌記錄器，用於快速訊息記錄（不需要格式化）
    /// </summary>
    public class SimpleUILogger
    {
        private readonly TextBox _targetTextBox;
        private readonly int _maxLines;

        public SimpleUILogger(TextBox targetTextBox, int maxLines = 500)
        {
            _targetTextBox = targetTextBox ?? throw new ArgumentNullException(nameof(targetTextBox));
            _maxLines = maxLines;
        }

        /// <summary>
        /// 附加訊息（保留原有的 += 風格但優化效能）
        /// </summary>
        public void Append(string message)
        {
            if (string.IsNullOrEmpty(message))
                return;

            if (_targetTextBox.InvokeRequired)
            {
                _targetTextBox.Invoke(new Action(() => DoAppend(message)));
            }
            else
            {
                DoAppend(message);
            }
        }

        private void DoAppend(string message)
        {
            _targetTextBox.AppendText(message);

            // 檢查行數限制
            if (_maxLines > 0)
            {
                var lines = _targetTextBox.Lines;
                if (lines.Length > _maxLines)
                {
                    int linesToRemove = lines.Length - _maxLines;
                    _targetTextBox.Lines = lines.Skip(linesToRemove).ToArray();
                }
            }

            // 自動捲動
            _targetTextBox.SelectionStart = _targetTextBox.Text.Length;
            _targetTextBox.ScrollToCaret();
        }

        /// <summary>
        /// 清空
        /// </summary>
        public void Clear()
        {
            if (_targetTextBox.InvokeRequired)
            {
                _targetTextBox.Invoke(new Action(() => _targetTextBox.Clear()));
            }
            else
            {
                _targetTextBox.Clear();
            }
        }
    }
}
