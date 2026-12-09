namespace OrderProcessing;

// Base class for messages
public abstract class Message
{
    public DateTime Timestamp { get; set; }
    public string Sender { get; set; } = string.Empty;
}

// Different message types
public class TextMessage : Message
{
    public string Content { get; set; } = string.Empty;
}

public class ImageMessage : Message
{
    public string ImageUrl { get; set; } = string.Empty;
    public int Width { get; set; }
    public int Height { get; set; }
}

public class VideoMessage : Message
{
    public string VideoUrl { get; set; } = string.Empty;
    public int DurationSeconds { get; set; }
}

public class AudioMessage : Message
{
    public string AudioUrl { get; set; } = string.Empty;
    public int DurationSeconds { get; set; }
}

public class FileMessage : Message
{
    public string FileName { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
}

public class MessageHandler
{
    public void HandleMessages()
    {
        List<Message> messages = GetSampleMessages();

        foreach (Message message in messages)
        {
            HandleMessage(message);
        }
    }

    private void HandleMessage(Message message)
    {
        // Which pattern matching construct would be best here?
        // use type pattern instead of .GetType() == typeof(), also use relational patterns with switch expressions
        Console.WriteLine(message switch
        {
            TextMessage textMsg =>
                // What pattern matching pattern could help here?
                // use relational patterns
                $"Text from {textMsg.Sender}: \"{textMsg.Content}\"" +
                textMsg.Content.Length switch
                {
                    < 20 => " [Short]",
                    >= 20 and < 100 => " [Medium]",
                    >= 100 => " [Long]"
                },

            ImageMessage imgMsg =>
                $"Image from {imgMsg.Sender}: {imgMsg.ImageUrl} ({imgMsg.Width}x{imgMsg.Height})" +
                (imgMsg.Width * imgMsg.Height) switch
                {
                    < 100000 => " [Thumbnail]",
                    >= 100000 and < 1000000 => " [Standard]",
                    >= 1000000 => " [High Resolution]"
                },

            VideoMessage videoMsg =>
                $"Video from {videoMsg.Sender}: {videoMsg.VideoUrl} ({videoMsg.DurationSeconds}s)" +
                videoMsg.DurationSeconds switch
                {
                    < 30 => " [Clip]",
                    >= 30 and < 300 => " [Short Video]",
                    >= 300 => " [Long Video]"
                },

            AudioMessage audioMsg =>
                $"Audio from {audioMsg.Sender}: {audioMsg.AudioUrl} ({audioMsg.DurationSeconds}s)" +
                audioMsg.DurationSeconds switch
                {
                    < 10 => " [Sound Bite]",
                    >= 10 and < 60 => " [Voice Message]",
                    >= 60 => " [Audio Recording]"
                },

            FileMessage fileMsg =>
                $"File from {fileMsg.Sender}: {fileMsg.FileName} ({FormatFileSize(fileMsg.FileSizeBytes)})" +
                fileMsg.FileSizeBytes switch
                {
                    < 1024 * 1024 => " [Small File]",
                    >= 1024 * 1024 and < 10 * 1024 * 1024 => " [Medium File]",
                    >= 10 * 1024 * 1024 => " [Large File]"
                },

            _ => $"Unknown message type from {message.Sender}"
        });
    }

    private string FormatFileSize(long bytes)
    {
        return bytes switch
        {
            < 1024 => $"{bytes} bytes",
            >= 1024 and < 1024 * 1024 => $"{bytes / 1024.0:F2} KB",
            >= 1024 * 1024 and < 1024 * 1024 * 1024 => $"{bytes / (1024.0 * 1024.0):F2} MB",
            >= 1024 * 1024 * 1024 => $"{bytes / (1024.0 * 1024.0 * 1024.0):F2} GB",
        };
    }

    private List<Message> GetSampleMessages()
    {
        DateTime baseTime = DateTime.Now;

        return
        [
            new TextMessage
            {
                Sender = "Alice",
                Content = "Hello!",
                Timestamp = baseTime.AddMinutes(-10)
            },
            new TextMessage
            {
                Sender = "Bob",
                Content = "This is a medium length message that contains some useful information.",
                Timestamp = baseTime.AddMinutes(-9)
            },
            new TextMessage
            {
                Sender = "Charlie",
                Content = "This is a very long message that contains a lot of information and goes into great detail about various topics. It demonstrates how messages of different lengths are handled differently by the system.",
                Timestamp = baseTime.AddMinutes(-8)
            },
            new ImageMessage
            {
                Sender = "Diana",
                ImageUrl = "photo1.jpg",
                Width = 150,
                Height = 150,
                Timestamp = baseTime.AddMinutes(-7)
            },
            new ImageMessage
            {
                Sender = "Eve",
                ImageUrl = "photo2.jpg",
                Width = 1920,
                Height = 1080,
                Timestamp = baseTime.AddMinutes(-6)
            },
            new VideoMessage
            {
                Sender = "Frank",
                VideoUrl = "video1.mp4",
                DurationSeconds = 15,
                Timestamp = baseTime.AddMinutes(-5)
            },
            new VideoMessage
            {
                Sender = "Grace",
                VideoUrl = "video2.mp4",
                DurationSeconds = 180,
                Timestamp = baseTime.AddMinutes(-4)
            },
            new AudioMessage
            {
                Sender = "Henry",
                AudioUrl = "audio1.mp3",
                DurationSeconds = 5,
                Timestamp = baseTime.AddMinutes(-3)
            },
            new AudioMessage
            {
                Sender = "Ivy",
                AudioUrl = "audio2.mp3",
                DurationSeconds = 120,
                Timestamp = baseTime.AddMinutes(-2)
            },
            new FileMessage
            {
                Sender = "Jack",
                FileName = "document.pdf",
                FileSizeBytes = 500 * 1024,
                Timestamp = baseTime.AddMinutes(-1)
            },
            new FileMessage
            {
                Sender = "Karen",
                FileName = "presentation.pptx",
                FileSizeBytes = 25 * 1024 * 1024,
                Timestamp = baseTime
            }
        ];
    }
}
