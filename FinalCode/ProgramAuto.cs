using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using ScottPlot;



    class ProgramAuto
{
    // ===== common settings =====
    private static string IP = "192.168.1.237";
    private static int PORT = 5025;

    
    public static void ConfigureEndpoint(string ip, int port)
    {
        if (!string.IsNullOrWhiteSpace(ip)) IP = ip.Trim();
        if (port > 0) PORT = port;
    }
    // ===== tiny helpers (socket + query) =====
    private static void Send(StreamWriter w, string cmd)
    {
        w.WriteLine(cmd);
        // writer.AutoFlush is set true in callers
    }

    private static string Query(StreamWriter w, StreamReader r, string cmd)
    {
        w.WriteLine(cmd);
        return r.ReadLine() ?? "";
    }

    private static string Fmt(double x) =>
        x.ToString("G10", CultureInfo.InvariantCulture);

    private static double ReadDouble(string prompt, double defVal)
    {
        Console.Write(prompt);
        string s = Console.ReadLine();
        if (double.TryParse(s, NumberStyles.Float,
            CultureInfo.InvariantCulture, out double v))
            return v;
        return defVal;
    }

    // 1 & 2: Auto IV for a resistor (0 → Vmax) 

    public static void RunAutoFixed(double R, double Ilimit)
    {
        // just call RunAuto but bypass ReadDouble
        Console.WriteLine($"Fixed sweep: R={R} Ω, Ilimit={Ilimit} A");
        //  can reuse RunAuto’s logic here,
        //  but replace the ReadDouble() with given R, Ilimit
    }
    public static void RunAuto(string[] args)
    {
        // Prefer values from args so menu option "1" does not prompt.
        double R;
        if (args != null && args.Length >= 1 && double.TryParse(args[0], NumberStyles.Float,
            CultureInfo.InvariantCulture, out double rArg))
            R = rArg;
        else
            R = ReadDouble("Enter resistor value in ohms (e.g., 9100): ", 9100);

        double Ilimit;
        if (args != null && args.Length >= 2 && double.TryParse(args[1], NumberStyles.Float,
            CultureInfo.InvariantCulture, out double iArg))
            Ilimit = iArg;                      
        // e.g., pass "0.005" for 5 mA if you want
        else
            Ilimit = ReadDouble("Enter max current limit in A (default 0.002 = 2 mA): ", 0.002);

        // Safe Vmax and ensure at least 0.5 V span
        double Vmax = Math.Min(R * Ilimit, 10.0);
        if (Vmax < 0.5) Vmax = 0.5;

        int N = 10;                      
        // 11 points (0..10)
        double Vstep = Vmax / N;

        bool launchedFromArgs = (args != null && args.Length >= 1);
        if (!launchedFromArgs)
        {
            Console.WriteLine($"\nI-V plan: 0 → {Vmax:F3} V in {N + 1} points (Δ≈{Vstep:F3} V), " +
                $"Ilimit={Ilimit * 1e3:F1} mA");
            Console.Write("Proceed? (y/n): ");
            if (!"y".Equals((Console.ReadLine() ?? "").Trim(), 
                StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Cancelled.");
                return;
            }
        }

        string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string csv = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), 
            $"IV_{R}Ohm_{stamp}.csv");
        string png = Path.ChangeExtension(csv, ".png");

        using var tcp = new TcpClient(IP, PORT);
        using var s = tcp.GetStream();
        using var w = new StreamWriter(s) { AutoFlush = true };
        using var r = new StreamReader(s);

        // Configure SMU
        Send(w, "errorqueue.clear()");
        Send(w, "smua.reset()");
        Send(w, "smua.source.func = smua.OUTPUT_DCVOLTS");
        Send(w, "smua.source.rangev = 20");
        Send(w, $"smua.source.limiti = {Fmt(Ilimit)}");
        Send(w, "smua.measure.autorangei = smua.AUTORANGE_ON");
        Send(w, "smua.source.levelv = 0");
        Send(w, "smua.source.output = 1");

        var volts = new List<double>();
        var currs = new List<double>();

        using (var sw = new StreamWriter(csv, false, new UTF8Encoding(false)))
        {
            sw.WriteLine("Voltage,Current");
            for (int n = 0; n <= N; n++)
            {
                double v = n * Vstep;
                Send(w, $"smua.source.levelv = {Fmt(v)}");
                Thread.Sleep(200);

                string i = Query(w, r, "print(smua.measure.i())");
                string vv = Query(w, r, "print(smua.measure.v())");

                if (double.TryParse(vv, NumberStyles.Float, 
                    CultureInfo.InvariantCulture, out double vNum) &&
                    double.TryParse(i, NumberStyles.Float, 
                    CultureInfo.InvariantCulture, out double iNum))
                {
                    volts.Add(vNum);
                    currs.Add(iNum);
                }

                Console.WriteLine($"{vv},{i}");
                sw.WriteLine($"{vv},{i}");
            }
            Send(w, "smua.source.output = 0");
        }

        // Plot (ScottPlot v4)
        try
        {
            var plt = new ScottPlot.Plot(900, 600);
            plt.AddScatter(volts.ToArray(), currs.ToArray(), markerSize: 4);
            plt.XLabel("Voltage (V)");
            plt.YLabel("Current (A)");
            plt.Title($"I–V ({R} Ω), Ilimit={Ilimit * 1e3:F1} mA, Vmax={Vmax:F2} V");
            plt.Grid(true);
            plt.SaveFig(png);
            Console.WriteLine($"Saved plot: {png}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Plot skipped: {ex.Message}");
        }

        Console.WriteLine($"Saved CSV: {csv}");
    }

    // 3: Bipolar IV sweep (-V → +V → 0) 
    public static void RunBipolarSweep(double Rohms = 9100, double IcompA = 1e-3,
                                   double VmaxCap = 10.0, int nStepsPerSide = 10)
    {
        double vLimit = Math.Min(Rohms * IcompA, VmaxCap);
        if (vLimit < 0.5) vLimit = 0.5;

        var vs = new List<double>();
        for (int k = nStepsPerSide; k >= 1; k--) vs.Add(-vLimit * k / nStepsPerSide);
        vs.Add(0);
        for (int k = 1; k <= nStepsPerSide; k++) vs.Add(vLimit * k / nStepsPerSide);
        vs.Add(0);

        string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string csv = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                                  $"IV_bipolar_{Rohms}Ohm_{stamp}.csv");
        string png = Path.ChangeExtension(csv, ".png");

        using var tcp = new TcpClient(IP, PORT);
        using var s = tcp.GetStream();
        using var w = new StreamWriter(s) { AutoFlush = true };
        using var r = new StreamReader(s);

        Send(w, "errorqueue.clear()");
        Send(w, "smua.reset()");
        Send(w, "smua.source.func = smua.OUTPUT_DCVOLTS");
        Send(w, "smua.source.rangev = 20");
        Send(w, $"smua.source.limiti = {Fmt(IcompA)}");
        Send(w, "smua.measure.autorangei = smua.AUTORANGE_ON");
        Send(w, "smua.source.levelv = 0");
        Send(w, "smua.source.output = 1");

        var volts = new List<double>();
        var currs = new List<double>();

        using (var sw = new StreamWriter(csv, false, new UTF8Encoding(false)))
        {
            sw.WriteLine("Voltage,Current");
            foreach (var v in vs)
            {
                Send(w, $"smua.source.levelv = {Fmt(v)}");
                Thread.Sleep(200);
                string i = Query(w, r, "print(smua.measure.i())");
                string vv = Query(w, r, "print(smua.measure.v())");

                if (double.TryParse(vv, NumberStyles.Float, 
                    CultureInfo.InvariantCulture, out double vNum) &&
                    double.TryParse(i, NumberStyles.Float, 
                    CultureInfo.InvariantCulture, out double iNum))
                {
                    volts.Add(vNum);
                    currs.Add(iNum);
                }

                Console.WriteLine($"{vv},{i}");
                sw.WriteLine($"{vv},{i}");
            }
            Send(w, "smua.source.output = 0");
        }

        try
        {
            var plt = new ScottPlot.Plot(900, 600);
            plt.AddScatter(volts.ToArray(), currs.ToArray(), markerSize: 4);
            plt.XLabel("Voltage (V)");
            plt.YLabel("Current (A)");
            plt.Title($"Bipolar I–V ({Rohms} Ω), |Vmax|={vLimit:F2} V," +
                $" Icomp={IcompA * 1e3:F1} mA");
            plt.Grid(true);
            plt.SaveFig(png);
            Console.WriteLine($"Saved plot: {png}");
        }
        catch (Exception ex) { Console.WriteLine($"Plot skipped: {ex.Message}"); }

        Console.WriteLine($"Saved CSV: {csv}");
    }

    // 4: Pulsed IV sweep (short ON, cool OFF) 
    public static void RunPulsedSweep(double Rohms = 9100, double IcompA = 1e-3, 
        double VmaxCap = 10.0,  int nSteps = 10, int pulseMs = 50, int coolMs = 150)
    {
        double vLimit = Math.Min(Rohms * IcompA, VmaxCap);
        if (vLimit < 0.5) vLimit = 0.5;

        var vs = new List<double>();
        for (int k = 0; k <= nSteps; k++) vs.Add(vLimit * k / nSteps);

        string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string csv = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                                  $"IV_pulsed_{Rohms}Ohm_{stamp}.csv");
        string png = Path.ChangeExtension(csv, ".png");

        using var tcp = new TcpClient(IP, PORT);
        using var s = tcp.GetStream();
        using var w = new StreamWriter(s) { AutoFlush = true };
        using var r = new StreamReader(s);

        Send(w, "errorqueue.clear()");
        Send(w, "smua.reset()");
        Send(w, "smua.source.func = smua.OUTPUT_DCVOLTS");
        Send(w, "smua.source.rangev = 20");
        Send(w, $"smua.source.limiti = {Fmt(IcompA)}");
        Send(w, "smua.measure.autorangei = smua.AUTORANGE_ON");
        Send(w, "smua.source.levelv = 0");

        var volts = new List<double>();
        var currs = new List<double>();

        using (var sw = new StreamWriter(csv, false, new UTF8Encoding(false)))
        {
            sw.WriteLine("Voltage,Current");
            foreach (var v in vs)
            {
                Send(w, $"smua.source.levelv = {Fmt(v)}");
                Send(w, "smua.source.output = 1");
                Thread.Sleep(pulseMs);

                string i = Query(w, r, "print(smua.measure.i())");
                string vv = Query(w, r, "print(smua.measure.v())");

                if (double.TryParse(vv, NumberStyles.Float, 
                    CultureInfo.InvariantCulture, out double vNum) &&
                    double.TryParse(i, NumberStyles.Float, 
                    CultureInfo.InvariantCulture, out double iNum))
                {
                    volts.Add(vNum);
                    currs.Add(iNum);
                }

                Console.WriteLine($"{vv},{i}");
                sw.WriteLine($"{vv},{i}");

                Send(w, "smua.source.output = 0");
                Thread.Sleep(coolMs);
            }
        }

        try
        {
            var plt = new ScottPlot.Plot(900, 600);
            plt.AddScatter(volts.ToArray(), currs.ToArray(), markerSize: 4);
            plt.XLabel("Voltage (V)");
            plt.YLabel("Current (A)");
            plt.Title($"Pulsed I–V ({Rohms} Ω), Vmax={vLimit:F2} V, pulse={pulseMs} ms");
            plt.Grid(true);
            plt.SaveFig(png);
            Console.WriteLine($"Saved plot: {png}");
        }
        catch (Exception ex) { Console.WriteLine($"Plot skipped: {ex.Message}"); }

        Console.WriteLine($"Saved CSV: {csv}");
    }

 
    // ===== 5: Δ-mode (current reversal) with plot =====
    public static void RunDeltaResistance(double Rohms = 9100, double Vcomp = 10.0,
                                          double Vtarget = 1.0, 
                                          // choose test current from Vtarget/R
                                          int cycles = 20, int avgPerPolarity = 3, 
                                          int settleMs = 50)
    {
        // choose a safe test current from desired DUT voltage
        // cap at 1 mA for safety
        double Itest = Math.Min(Vtarget / Rohms, 1e-3);
        // pick a sensible source current range
        double srcRangeI = (Itest <= 1e-3) ? 1e-3 : 1e-2; 

        string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string csv = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                                  $"delta_R_{Rohms}Ohm_{stamp}.csv");
        string png = Path.ChangeExtension(csv, ".png");

        using var tcp = new TcpClient(IP, PORT);
        using var s = tcp.GetStream();
        using var w = new StreamWriter(s) { AutoFlush = true };
        using var r = new StreamReader(s);

        // Configure for current source, voltage compliance
        Send(w, "errorqueue.clear()");
        Send(w, "smua.reset()");
        Send(w, "smua.source.func = smua.OUTPUT_DCAMPS");
        Send(w, $"smua.source.rangei = {Fmt(srcRangeI)}");
        // voltage compliance for current source
        Send(w, $"smua.source.limitv = {Fmt(Vcomp)}");     
        Send(w, "smua.measure.autorangev = smua.AUTORANGE_ON");
        Send(w, "smua.nplc = 1");
        Send(w, "smua.source.leveli = 0");
        Send(w, "smua.source.output = 1");

        var cycleList = new List<double>();
        var rList = new List<double>();

        double sumR = 0, sumR2 = 0; int N = 0;

        using var swCsv = new StreamWriter(csv, false, new UTF8Encoding(false));
        swCsv.WriteLine("cycle,Vplus(V),Vminus(V),R_delta(Ohm)");

        for (int c = 1; c <= cycles; c++)
        {
            // +I, average a few readings
            Send(w, $"smua.source.leveli = {Fmt(Itest)}");
            Thread.Sleep(settleMs);
            double Vp = 0;
            for (int k = 0; k < avgPerPolarity; k++)
                Vp += double.Parse(Query(w, r, "print(smua.measure.v())"), 
                    CultureInfo.InvariantCulture);
            Vp /= avgPerPolarity;

            // –I, average
            Send(w, $"smua.source.leveli = {Fmt(-Itest)}");
            Thread.Sleep(settleMs);
            double Vm = 0;
            for (int k = 0; k < avgPerPolarity; k++)
                Vm += double.Parse(Query(w, r, "print(smua.measure.v())"), 
                    CultureInfo.InvariantCulture);
            Vm /= avgPerPolarity;

            double Rdelta = (Vp - Vm) / (2 * Itest);

            swCsv.WriteLine($"{c},{Vp},{Vm},{Rdelta}");
            Console.WriteLine($"ΔR cycle {c}: {Rdelta:F3} Ω");

            cycleList.Add(c);
            rList.Add(Rdelta);

            sumR += Rdelta;
            sumR2 += Rdelta * Rdelta;
            N++;
        }

        // Safe shutdown
        Send(w, "smua.source.leveli = 0");
        Send(w, "smua.source.output = 0");
        swCsv.Flush();

        // Stats
        double mean = sumR / N;
        double sd = Math.Sqrt(Math.Max(0, (sumR2 / N) - mean * mean));
        Console.WriteLine($"Delta-mode result: R = {mean:F3} Ω  (σ ≈ {sd:F3} Ω, N={N})");
        Console.WriteLine($"Saved CSV: {Path.GetFullPath(csv)}");

        // Plot ΔR vs cycle (ScottPlot v4)
        try
        {
            var plt = new ScottPlot.Plot(900, 600);
            plt.AddScatter(cycleList.ToArray(), rList.ToArray(), markerSize: 4);
            plt.XLabel("Cycle #");
            plt.YLabel("Δ-mode resistance (Ω)");
            plt.Title($"Δ-Mode R vs Cycle  |  mean={mean:F3} Ω, σ={sd:F3} Ω");
            plt.Grid(true);
            plt.SaveFig(png);
            Console.WriteLine($"Saved plot: {Path.GetFullPath(png)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Delta-mode plot skipped: {ex.Message}");
        }
    }

    // 6: Drift at constant V (time stability) 
   
    public static void RunDrift(string csvPath, int points, int intervalMs)
    {
        RunDrift(csvPath, pngPath: "-", points: points, intervalMs: intervalMs);
    }
    public static void RunDrift(string csvPath, string pngPath, int points = 500, int intervalMs = 100)
    {
        // Measure I at a fixed 1 V, compute R = V/I over time
        var times = new List<double>();
        var resistances = new List<double>();
        var sw = System.Diagnostics.Stopwatch.StartNew();

        using var tcp = new TcpClient(IP, PORT);
        using var s = tcp.GetStream();
        using var w = new StreamWriter(s) { AutoFlush = true };
        using var r = new StreamReader(s);

        Send(w, "errorqueue.clear()");
        Send(w, "smua.reset()");
        Send(w, "smua.source.func = smua.OUTPUT_DCVOLTS");
        Send(w, "smua.source.rangev = 20");
        Send(w, "smua.source.levelv = 1.0");
        Send(w, "smua.source.limiti = 1e-3");
        Send(w, "smua.measure.autorangei = smua.AUTORANGE_ON");
        Send(w, "smua.source.output = 1");

        for (int i = 0; i < points; i++)
        {
            string iStr = Query(w, r, "print(smua.measure.i())");
            if (double.TryParse(iStr, NumberStyles.Float, 
                CultureInfo.InvariantCulture, out double I) && I != 0.0)
            {
                double R = 1.0 / I; // 1 V / I
                times.Add(sw.Elapsed.TotalSeconds);
                resistances.Add(R);
                Console.WriteLine($"{times[^1]:F2}s, R={R:F3} Ω");
            }
            Thread.Sleep(intervalMs);
        }

        Send(w, "smua.source.output = 0");

        using var file = new StreamWriter(csvPath, false, new UTF8Encoding(false));
        file.WriteLine("Time_s,Resistance_Ohm");
        for (int i = 0; i < times.Count; i++)
            file.WriteLine($"{times[i].ToString("G10", CultureInfo.InvariantCulture)}," +
                $"{resistances[i].ToString("G10", CultureInfo.InvariantCulture)}");

        Console.WriteLine($"Saved CSV: {Path.GetFullPath(csvPath)}");
    }

    // 7: Noise at 0 V (current noise floor) 
    public static void RunNoiseAtZeroV_Simple(int points = 300, double delay_s = 0.05)
    {
        string csv = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                                  $"noise_0V_{DateTime.Now:yyyyMMdd_HHmmss}.csv");

        using var tcp = new TcpClient(IP, PORT);
        using var s = tcp.GetStream();
        using var w = new StreamWriter(s) { AutoFlush = true };
        using var r = new StreamReader(s);

        Send(w, "errorqueue.clear()");
        Send(w, "smua.reset()");
        Send(w, "smua.source.func = smua.OUTPUT_DCVOLTS");
        Send(w, "smua.source.levelv = 0");
        Send(w, "smua.source.limiti = 1e-3");
        Send(w, "smua.measure.autorangei = smua.AUTORANGE_ON");
        Send(w, "smua.measure.autozero = smua.AUTOZERO_ONCE");
        Send(w, "smua.source.output = 1");

        var currents = new List<double>();
        for (int k = 0; k < points; k++)
        {
            string iStr = Query(w, r, "print(smua.measure.i())");
            if (double.TryParse(iStr, NumberStyles.Float, 
                CultureInfo.InvariantCulture, out double I))
            {
                currents.Add(I);
                Console.WriteLine(IStr(I));
            }
            Thread.Sleep((int)Math.Round(delay_s * 1000.0));
        }

        Send(w, "smua.source.output = 0");

        using var sw = new StreamWriter(csv, false, new UTF8Encoding(false));
        sw.WriteLine("Sample,Current(A)");
        for (int n = 0; n < currents.Count; n++)
            sw.WriteLine($"{n + 1},{currents[n].ToString("G10", 
                CultureInfo.InvariantCulture)}");

        Console.WriteLine($"Saved {currents.Count} rows to: {csv}");
    }

    private static string IStr(double i) => i.ToString("0.000000000E+00", 
        CultureInfo.InvariantCulture);

    //Routine 8: Voltage Log
    public static void RunVoltageLog(string csvPath, int durationSec = 5, 
        int sampleMs = 100)
    {
        string IP = "192.168.1.237";
        int PORT = 5025;

        int points = Math.Max(1, (int)Math.Round((durationSec * 1000.0) / sampleMs));
        Console.WriteLine($"[Voltage Log] duration={durationSec}s, " +
            $"dt={sampleMs} ms, points≈{points}");

        using var tcp = new TcpClient(IP, PORT);
        using var s = tcp.GetStream();

        void Send(string cmd)
        {
            var b = Encoding.ASCII.GetBytes(cmd + "\n");
            s.Write(b, 0, b.Length);
        }

        string Query(string cmd)
        {
            Send(cmd);
            var sb = new StringBuilder();
            int b;
            while ((b = s.ReadByte()) >= 0)
            {
                char c = (char)b;
                if (c == '\n') break;
                sb.Append(c);
            }
            return sb.ToString().Trim();
        }

        //  Configure to measure voltage only (0 A source => hi-Z) 
        Send("errorqueue.clear()");
        Send("smua.reset()");
        Send("smua.source.func = smua.OUTPUT_DCAMPS");
        Send("smua.source.leveli = 0");
        Send("smua.source.limitv = 20");
        Send("smua.measure.autorangev = smua.AUTORANGE_ON");
        Send("smua.source.output = smua.OUTPUT_ON");

        var times = new List<double>();
        var volts = new List<double>();
        var sw = System.Diagnostics.Stopwatch.StartNew();

        for (int n = 0; n < points; n++)
        {
            string vStr = Query("print(smua.measure.v())");
            if (double.TryParse(vStr, NumberStyles.Float, 
                CultureInfo.InvariantCulture, out double v))
            {
                double t = sw.Elapsed.TotalSeconds;
                times.Add(t);
                volts.Add(v);
                Console.WriteLine($"{t:F3}s, {v:G6} V");
            }
            Thread.Sleep(sampleMs);
        }

        Send("smua.source.output = smua.OUTPUT_OFF");

        //  Save CSV 
        using (var w = new StreamWriter(csvPath, false, new UTF8Encoding(false)))
        {
            w.WriteLine("Time_s,Voltage_V");
            for (int i = 0; i < times.Count; i++)
                w.WriteLine($"{times[i].ToString("G10", 
                    CultureInfo.InvariantCulture)},{volts[i].ToString("G10", 
                    CultureInfo.InvariantCulture)}");
        }
        Console.WriteLine($"Saved {times.Count} rows to: {Path.GetFullPath(csvPath)}");
        // Save PNG (ScottPlot v4) next to the CSV
        try
        {
            string pngPath = Path.ChangeExtension(csvPath, ".png");
            var plt = new ScottPlot.Plot(900, 600);
            plt.AddScatter(times.ToArray(), volts.ToArray(), markerSize: 3);
            plt.Title("Voltage vs Time (V-log)");
            plt.XLabel("Time (s)");
            plt.YLabel("Voltage (V)");
            plt.Grid(true);
            plt.SaveFig(pngPath);
            Console.WriteLine($"Saved plot: {Path.GetFullPath(pngPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Plotting skipped: {ex.Message}");
        }


    }
    // Routine 9
    public static void RunRvsPower(double Rohms = 9100, double IcompA = 1e-3, 
        double VmaxCap = 10.0, int steps = 12)
    {
        double Vmax = Math.Min(Rohms * IcompA, VmaxCap);
        if (Vmax < 0.5) Vmax = 0.5;

        string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string csv = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                                  $"R_vs_P_{Rohms}Ohm_{stamp}.csv");
        string png = Path.ChangeExtension(csv, ".png");

        using var tcp = new TcpClient(IP, PORT);
        using var s = tcp.GetStream();
        using var w = new StreamWriter(s) { AutoFlush = true };
        using var r = new StreamReader(s);

        Send(w, "errorqueue.clear()");
        Send(w, "smua.reset()");
        Send(w, "smua.source.func = smua.OUTPUT_DCVOLTS");
        Send(w, "smua.source.rangev = 20");
        Send(w, $"smua.source.limiti = {Fmt(IcompA)}");
        Send(w, "smua.measure.autorangei = smua.AUTORANGE_ON");
        Send(w, "smua.source.levelv = 0");
        Send(w, "smua.source.output = 1");

        var P = new List<double>();
        var R = new List<double>();
        var V = new List<double>();
        var I = new List<double>();

        using (var sw = new StreamWriter(csv, false, new UTF8Encoding(false)))
        {
            sw.WriteLine("V,V_meas,I_meas,P_W,R_Ohm");
            for (int k = 0; k <= steps; k++)
            {
                double vSet = Vmax * k / steps;
                Send(w, $"smua.source.levelv = {Fmt(vSet)}");
                Thread.Sleep(200);

                string iStr = Query(w, r, "print(smua.measure.i())");
                string vStr = Query(w, r, "print(smua.measure.v())");

                if (!double.TryParse(iStr, NumberStyles.Float, 
                    CultureInfo.InvariantCulture, out double i)) i = double.NaN;
                if (!double.TryParse(vStr, NumberStyles.Float, 
                    CultureInfo.InvariantCulture, out double v)) v = double.NaN;

                double p = v * i;
                double rr = (Math.Abs(i) > 1e-15) ? v / i : double.NaN;

                V.Add(v); I.Add(i); P.Add(p); R.Add(rr);
                sw.WriteLine($"{vSet},{v},{i},{p},{rr}");
                Console.WriteLine($"Vset={vSet:G3}  V={v:G5} " +
                    $" I={i:G5}  P={p:G5}  R={rr:G5}");
            }
        }
        Send(w, "smua.source.output = 0");
        Console.WriteLine($"Saved CSV: {csv}");

        // Linear fit R ≈ a + b·P (least squares)
        double sumP = 0, sumR = 0, sumPP = 0, sumPR = 0; int N = 0;
        for (int n = 0; n < P.Count; n++)
        {
            if (double.IsFinite(P[n]) && double.IsFinite(R[n]))
            {
                sumP += P[n]; sumR += R[n]; sumPP += P[n] * P[n]; sumPR += P[n] * R[n]; N++;
            }
        }
        // slope dR/dP
        double b = (N * sumPR - sumP * sumR) / Math.Max(1e-30, (N * sumPP - sumP * sumP)); 
        double a = (sumR - b * sumP) / Math.Max(1, N);
        Console.WriteLine($"Linear fit: R ≈ {a:F3} + ({b:F3})·P   =>  dR/dP ≈ {b:F3} Ω/W");

        // Plot R vs P
        try
        {
            var plt = new ScottPlot.Plot(900, 600);
            plt.AddScatter(P.ToArray(), R.ToArray(), markerSize: 4);
            // overlay fit
            if (N >= 2)
            {
                double p0 = Math.Min(0, Math.Min(P[0], P[^1]));
                double p1 = Math.Max(P[0], P[^1]);
                var pLine = new double[] { p0, p1 };
                var rLine = new double[] { a + b * p0, a + b * p1 };
                plt.AddScatter(pLine, rLine);
            }
            plt.Title($"R vs Power | dR/dP ≈ {b:F3} Ω/W");
            plt.XLabel("Power (W)");
            plt.YLabel("Resistance (Ω)");
            plt.Grid(true);
            plt.SaveFig(png);
            Console.WriteLine($"Saved plot: {png}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[RvsP] plotting skipped: {ex.Message}");
        }
    }
    //Routine 10 
    // ===== 10: Threshold finder (sweep V until I >= Ith) =====
    public static void RunThresholdFinder(double Ith_mA = 1.0, double Vmax = 5.0, 
        double Vstep = 0.05, double Icomp_mA = 10.0)
    {
        double IthA = Ith_mA / 1000.0;
        double IcompA = Icomp_mA / 1000.0;

        // Prepare CSV on Desktop
        string csv = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                                  $"IV_threshold_{DateTime.Now:yyyyMMdd_HHmmss}.csv");

        Console.WriteLine($"\n[Threshold finder] Ith={Ith_mA:F3} mA, Vmax={Vmax:F3} V, " +
            $"step={Vstep:F3} V, Icomp={Icomp_mA:F1} mA");
        Console.Write("Proceed? (y/n): ");
        if (!"y".Equals((Console.ReadLine() ?? "").Trim(), StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Cancelled.");
            return;
        }

        using var tcp = new TcpClient(IP, PORT);
        using var s = tcp.GetStream();
        using var w = new StreamWriter(s) { AutoFlush = true };
        using var r = new StreamReader(s);

        // Configure: source VOLT, measure CURR with compliance
        Send(w, "errorqueue.clear()");
        Send(w, "smua.reset()");
        Send(w, "smua.source.func = smua.OUTPUT_DCVOLTS");
        Send(w, "smua.source.rangev = 20");
        Send(w, $"smua.source.limiti = {Fmt(IcompA)}");
        Send(w, "smua.measure.autorangei = smua.AUTORANGE_ON");
        Send(w, "smua.source.levelv = 0");
        Send(w, "smua.source.output = 1");

        bool reached = false;
        double vHit = 0, iHit = 0;

        using (var sw = new StreamWriter(csv, false, new UTF8Encoding(false)))
        {
            sw.WriteLine("Voltage_V,Current_A");

            for (double v = 0.0; v <= Vmax + 1e-12; v += Vstep)
            {
                Send(w, $"smua.source.levelv = {Fmt(v)}");
                Thread.Sleep(80);  // brief settle

                string iStr = Query(w, r, "print(smua.measure.i())");
                string vStr = Query(w, r, "print(smua.measure.v())");

                // Log
                sw.WriteLine($"{vStr},{iStr}");
                Console.WriteLine($"{vStr},{iStr}");

                if (double.TryParse(iStr, NumberStyles.Float, 
                    CultureInfo.InvariantCulture, out double I) &&
                    I >= IthA)
                {
                    reached = true;
                    vHit = v;
                    iHit = I;
                    break; // stop early at threshold
                }
            }
        }

        Send(w, "smua.source.output = 0");
        Console.WriteLine($"Saved CSV: {Path.GetFullPath(csv)}");

        if (reached)
            Console.WriteLine($"Threshold reached: Vth ≈ {vHit:F3} " +
                $"V at I ≈ {iHit * 1e3:F2} mA");
        else
            Console.WriteLine("Threshold NOT reached within Vmax (safe). " +
                "Try increasing Vmax or lowering Ith.");
    }
}
