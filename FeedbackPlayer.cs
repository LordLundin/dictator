using System.Runtime.InteropServices;

namespace Dictator;

public static class FeedbackPlayer
{
    [DllImport("kernel32.dll")]
    private static extern bool Beep(uint frequency, uint duration);

    public static void PlayReady()
    {
        // Two rising tones — "I'm ready"
        Task.Run(() =>
        {
            Beep(600, 150);
            Beep(900, 150);
        });
    }

    public static void PlayRecordingStarted()
    {
        // Single high tone — "recording"
        Task.Run(() => Beep(1000, 200));
    }

    public static void PlayPaused()
    {
        // Two falling tones — "paused"
        Task.Run(() =>
        {
            Beep(800, 150);
            Beep(500, 150);
        });
    }

    public static void PlayResumed()
    {
        // Two rising tones — "resumed"
        Task.Run(() =>
        {
            Beep(500, 150);
            Beep(800, 150);
        });
    }

    public static void PlayStopped()
    {
        // Single low tone — "stopped, processing"
        Task.Run(() => Beep(400, 300));
    }

    public static void PlayTranscriptionComplete()
    {
        // Three quick rising tones — "done, text on clipboard"
        Task.Run(() =>
        {
            Beep(800, 100);
            Beep(1000, 100);
            Beep(1200, 150);
        });
    }

    public static void PlayError()
    {
        // Three low repeated tones — "something went wrong"
        Task.Run(() =>
        {
            Beep(300, 200);
            Thread.Sleep(100);
            Beep(300, 200);
            Thread.Sleep(100);
            Beep(300, 200);
        });
    }
}
