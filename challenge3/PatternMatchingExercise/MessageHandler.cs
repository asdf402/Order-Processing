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
        // TODO: This is a classic switch-on-type scenario
        // Which pattern matching construct would be best here?

        if (message.GetType() == typeof(TextMessage))
        {
            TextMessage textMsg = (TextMessage)message;
            Console.Write($"Text from {textMsg.Sender}: \"{textMsg.Content}\"");

            // TODO: What pattern matching pattern could help here?
            if (textMsg.Content.Length < 20)
            {
                Console.WriteLine(" [Short]");
            }
            else if (textMsg.Content.Length >= 20 && textMsg.Content.Length < 100)
            {
                Console.WriteLine(" [Medium]");
            }
            else if (textMsg.Content.Length >= 100)
            {
                Console.WriteLine(" [Long]");
            }
        }
        else if (message.GetType() == typeof(ImageMessage))
        {
            ImageMessage imgMsg = (ImageMessage)message;
            Console.Write($"Image from {imgMsg.Sender}: {imgMsg.ImageUrl} ({imgMsg.Width}x{imgMsg.Height})");

            // TODO: Size classification could use relational and logical patterns
            int pixels = imgMsg.Width * imgMsg.Height;
            if (pixels < 100000)
            {
                Console.WriteLine(" [Thumbnail]");
            }
            else if (pixels >= 100000 && pixels < 1000000)
            {
                Console.WriteLine(" [Standard]");
            }
            else if (pixels >= 1000000)
            {
                Console.WriteLine(" [High Resolution]");
            }
        }
        else if (message.GetType() == typeof(VideoMessage))
        {
            VideoMessage videoMsg = (VideoMessage)message;
            Console.Write($"Video from {videoMsg.Sender}: {videoMsg.VideoUrl} ({videoMsg.DurationSeconds}s)");

            // TODO: Duration checking is a good candidate for relational patterns
            if (videoMsg.DurationSeconds < 30)
            {
                Console.WriteLine(" [Clip]");
            }
            else if (videoMsg.DurationSeconds >= 30 && videoMsg.DurationSeconds < 300)
            {
                Console.WriteLine(" [Short Video]");
            }
            else if (videoMsg.DurationSeconds >= 300)
            {
                Console.WriteLine(" [Long Video]");
            }
        }
        else if (message.GetType() == typeof(AudioMessage))
        {
            AudioMessage audioMsg = (AudioMessage)message;
            Console.Write($"Audio from {audioMsg.Sender}: {audioMsg.AudioUrl} ({audioMsg.DurationSeconds}s)");

            // TODO: This classification logic could use pattern matching
            if (audioMsg.DurationSeconds < 10)
            {
                Console.WriteLine(" [Sound Bite]");
            }
            else if (audioMsg.DurationSeconds >= 10 && audioMsg.DurationSeconds < 60)
            {
                Console.WriteLine(" [Voice Message]");
            }
            else if (audioMsg.DurationSeconds >= 60)
            {
                Console.WriteLine(" [Audio Recording]");
            }
        }
        else if (message.GetType() == typeof(FileMessage))
        {
            FileMessage fileMsg = (FileMessage)message;
            Console.Write($"File from {fileMsg.Sender}: {fileMsg.FileName} ({FormatFileSize(fileMsg.FileSizeBytes)})");

            // TODO: File size ranges could use relational patterns
            if (fileMsg.FileSizeBytes < 1024 * 1024)
            {
                Console.WriteLine(" [Small File]");
            }
            else if (fileMsg.FileSizeBytes >= 1024 * 1024 && fileMsg.FileSizeBytes < 10 * 1024 * 1024)
            {
                Console.WriteLine(" [Medium File]");
            }
            else if (fileMsg.FileSizeBytes >= 10 * 1024 * 1024)
            {
                Console.WriteLine(" [Large File]");
            }
        }
        else
        {
            Console.WriteLine($"Unknown message type from {message.Sender}");
        }
    }

    private string FormatFileSize(long bytes)
    {
        // TODO: These ranges could be expressed more elegantly with pattern matching
        if (bytes < 1024)
        {
            return $"{bytes} bytes";
        }
        else if (bytes >= 1024 && bytes < 1024 * 1024)
        {
            return $"{bytes / 1024.0:F2} KB";
        }
        else if (bytes >= 1024 * 1024 && bytes < 1024 * 1024 * 1024)
        {
            return $"{bytes / (1024.0 * 1024.0):F2} MB";
        }
        else if (bytes >= 1024 * 1024 * 1024)
        {
            return $"{bytes / (1024.0 * 1024.0 * 1024.0):F2} GB";
        }
        return $"{bytes} bytes";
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
