public class CountingStream : Stream
{
    private readonly Stream inner;
    private readonly bool leaveOpen;

    public long BytesRead { get; private set; }
    public long BytesWritten { get; private set; }

    public int ReadCalls { get; private set; }
    public int WriteCalls { get; private set; }

    public CountingStream(Stream inner, bool leaveOpen = false)
    {
        this.inner = inner;
        this.leaveOpen = leaveOpen;
    }

    public override int Read(byte[] buffer, int offset, int count)
    {
        int n = inner.Read(buffer, offset, count);
        ReadCalls++;
        BytesRead += n;
        return n;
    }

    public override void Write(byte[] buffer, int offset, int count)
    {
        inner.Write(buffer, offset, count);
        WriteCalls++;
        BytesWritten += count;
    }

    public override bool CanRead => inner.CanRead;
    public override bool CanWrite => inner.CanWrite;
    public override bool CanSeek => inner.CanSeek;

    public override long Length => inner.Length;

    public override long Position
    {
        get => inner.Position;
        set => inner.Position = value;
    }

    public override void Flush() => inner.Flush();

    public override long Seek(long offset, SeekOrigin origin)
        => inner.Seek(offset, origin);

    public override void SetLength(long value)
        => inner.SetLength(value);

    protected override void Dispose(bool disposing)
    {
        if (disposing && !leaveOpen)
        {
            inner.Dispose();
        }

        base.Dispose(disposing);
    }
}