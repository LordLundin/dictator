namespace Dictator;

public class TrayApp : Form
{
    private enum AppState { Idle, Recording, Paused, Transcribing }

    private readonly NotifyIcon _trayIcon;
    private readonly Config _config;
    private HotkeyManager? _hotkeyManager;
    private AudioRecorder? _recorder;
    private WhisperClient? _whisperClient;
    private AppState _state = AppState.Idle;

    public TrayApp(Config config)
    {
        _config = config;

        // Hidden form — only exists to receive WM_HOTKEY messages
        ShowInTaskbar = false;
        WindowState = FormWindowState.Minimized;
        FormBorderStyle = FormBorderStyle.None;
        Opacity = 0;

        _trayIcon = new NotifyIcon
        {
            Icon = CreateTrayIcon(),
            Text = "Dictator — Idle",
            Visible = true,
            ContextMenuStrip = BuildContextMenu()
        };

        Load += OnFormLoad;
        FormClosing += OnFormClosing;
    }

    private void OnFormLoad(object? sender, EventArgs e)
    {
        _hotkeyManager = new HotkeyManager(Handle);
        _whisperClient = new WhisperClient(_config.ApiKey, _config.Language);
        FeedbackPlayer.PlayReady();
    }

    private void OnFormClosing(object? sender, FormClosingEventArgs e)
    {
        _hotkeyManager?.Dispose();
        _recorder?.Dispose();
        _trayIcon.Visible = false;
        _trayIcon.Dispose();
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == HotkeyManager.WM_HOTKEY)
        {
            var id = m.WParam.ToInt32();
            switch (id)
            {
                case HotkeyManager.HOTKEY_RECORD:
                    OnRecordHotkey();
                    break;
                case HotkeyManager.HOTKEY_PAUSE:
                    OnPauseHotkey();
                    break;
                case HotkeyManager.HOTKEY_STOP:
                    OnStopHotkey();
                    break;
            }
        }

        base.WndProc(ref m);
    }

    private void OnRecordHotkey()
    {
        if (_state != AppState.Idle) return;

        _recorder = new AudioRecorder();
        _recorder.StartRecording();
        _state = AppState.Recording;
        UpdateTrayStatus("Recording...");
        FeedbackPlayer.PlayRecordingStarted();
    }

    private void OnPauseHotkey()
    {
        if (_state == AppState.Recording)
        {
            _recorder?.Pause();
            _state = AppState.Paused;
            UpdateTrayStatus("Paused");
            FeedbackPlayer.PlayPaused();
        }
        else if (_state == AppState.Paused)
        {
            _recorder?.Resume();
            _state = AppState.Recording;
            UpdateTrayStatus("Recording...");
            FeedbackPlayer.PlayResumed();
        }
    }

    private async void OnStopHotkey()
    {
        if (_state != AppState.Recording && _state != AppState.Paused) return;

        _state = AppState.Transcribing;
        UpdateTrayStatus("Transcribing...");
        FeedbackPlayer.PlayStopped();

        var wavBytes = _recorder?.StopAndGetWavBytes() ?? [];
        _recorder?.Dispose();
        _recorder = null;

        if (wavBytes.Length == 0)
        {
            _state = AppState.Idle;
            UpdateTrayStatus("Idle");
            FeedbackPlayer.PlayError();
            return;
        }

        try
        {
            var text = await _whisperClient!.TranscribeAsync(wavBytes);

            if (!string.IsNullOrWhiteSpace(text))
            {
                Clipboard.SetText(text);
                FeedbackPlayer.PlayTranscriptionComplete();
            }
            else
            {
                FeedbackPlayer.PlayError();
            }
        }
        catch
        {
            FeedbackPlayer.PlayError();
        }

        _state = AppState.Idle;
        UpdateTrayStatus("Idle");
    }

    private void UpdateTrayStatus(string status)
    {
        _trayIcon.Text = $"Dictator — {status}";
    }

    private ContextMenuStrip BuildContextMenu()
    {
        var menu = new ContextMenuStrip();
        menu.Items.Add("Exit", null, (_, _) => Application.Exit());
        return menu;
    }

    private static Icon CreateTrayIcon()
    {
        // Generate a simple red circle icon programmatically
        var bmp = new Bitmap(32, 32);
        using (var g = Graphics.FromImage(bmp))
        {
            g.Clear(Color.Transparent);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var brush = new SolidBrush(Color.FromArgb(220, 50, 50));
            g.FillEllipse(brush, 2, 2, 28, 28);
        }
        return Icon.FromHandle(bmp.GetHicon());
    }
}
