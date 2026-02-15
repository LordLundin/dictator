using NAudio.Wave;

namespace Dictator;

public class AudioRecorder : IDisposable
{
    private readonly WaveInEvent _waveIn;
    private MemoryStream? _wavStream;
    private WaveFileWriter? _wavWriter;
    private bool _isPaused;
    private bool _disposed;

    private static readonly WaveFormat RecordingFormat = new(16000, 16, 1); // 16kHz mono 16-bit

    public AudioRecorder()
    {
        _waveIn = new WaveInEvent
        {
            WaveFormat = RecordingFormat,
            BufferMilliseconds = 50
        };
        _waveIn.DataAvailable += OnDataAvailable;
    }

    public void StartRecording()
    {
        _wavStream = new MemoryStream();
        _wavWriter = new WaveFileWriter(_wavStream, RecordingFormat);
        _isPaused = false;
        _waveIn.StartRecording();
    }

    public void Pause()
    {
        _isPaused = true;
    }

    public void Resume()
    {
        _isPaused = false;
    }

    public bool IsPaused => _isPaused;

    public byte[] StopAndGetWavBytes()
    {
        _waveIn.StopRecording();
        _isPaused = false;

        if (_wavWriter == null || _wavStream == null)
            return [];

        _wavWriter.Flush();

        // WaveFileWriter needs to finalize the WAV header.
        // We copy the data, then close the writer.
        var buffer = _wavStream.ToArray();

        _wavWriter.Dispose();
        _wavWriter = null;
        _wavStream = null;

        return buffer;
    }

    private void OnDataAvailable(object? sender, WaveInEventArgs e)
    {
        if (_isPaused || _wavWriter == null) return;
        _wavWriter.Write(e.Buffer, 0, e.BytesRecorded);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        _waveIn.StopRecording();
        _waveIn.Dispose();
        _wavWriter?.Dispose();
        _wavStream?.Dispose();
    }
}
