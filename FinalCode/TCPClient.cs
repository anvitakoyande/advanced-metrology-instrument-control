using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;

public sealed class TspClient : IDisposable
{
    private readonly TcpClient _tcp;
    private readonly NetworkStream _stream;
    private readonly byte[] _one = new byte[1];

    public int ReadTimeoutMs
    {
        get => _stream.ReadTimeout;
        set => _stream.ReadTimeout = value;
    }

    public int WriteTimeoutMs
    {
        get => _stream.WriteTimeout;
        set => _stream.WriteTimeout = value;
    }

    public TspClient(string ip, int port)
    {
        _tcp = new TcpClient(ip, port);
        _stream = _tcp.GetStream();
        _stream.ReadTimeout = 5000;
        _stream.WriteTimeout = 5000;
    }

    ///Send a TSP command that does NOT return data
    public void Send(string command)
    {
        var buf = Encoding.ASCII.GetBytes(command + "\n");
        _stream.Write(buf, 0, buf.Length);
        _stream.Flush();
    }

    ///Send a command and read back a single line reply (until '\n')
    public string Query(string command)
    {
        Send(command);
        var sb = new StringBuilder();
        while (true)
        {
            int b = _stream.ReadByte();
            if (b < 0) break;
            char c = (char)b;
            if (c == '\n') break;
            sb.Append(c);
        }
        return sb.ToString().Trim();
    }

    //Read everything currently available without blocking long
    public string ReadAll(int idleGapMs = 50, int maxWaitMs = 2000)
    {
        var sb = new StringBuilder();
        int waited = 0;

        // keep draining while data keeps arriving
        // or until maxWait reached
        while (true)
        {
            while (_tcp.Available > 0)
            {
                int n = _stream.Read(_one, 0, 1);
                if (n <= 0) break;
                sb.Append((char)_one[0]);
                waited = 0; //  received something
            }

            if (waited >= maxWaitMs) break;
            Thread.Sleep(idleGapMs);
            waited += idleGapMs;

            if (_tcp.Available == 0 && sb.Length > 0) break; 
            // quiet period
        }

        return sb.ToString();
    }

    /// <summary>Convenience helpers used by your routines.</summary>
    public static string Fmt(double x) => x.ToString("G10", 
        System.Globalization.CultureInfo.InvariantCulture);
    public double ReadDouble(string cmd) => double.Parse(Query(cmd), 
        System.Globalization.CultureInfo.InvariantCulture);

    public void Dispose()
    {
        try { _stream?.Dispose(); } catch { }
        try { _tcp?.Close(); } catch { }
    }

    // Backwards-compat if any old code still calls Close()
    public void Close() => Dispose();
}
