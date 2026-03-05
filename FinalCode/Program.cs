using System;
#nullable disable
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Select routine:");
        Console.WriteLine("1. Simple 1kΩ IV");
        Console.WriteLine("2. Auto resistor IV (9.1k etc)");
        Console.WriteLine("3. Bipolar IV sweep");
        Console.WriteLine("4. Pulsed IV sweep");
        Console.WriteLine("5. Δ-mode resistance (current reversal)");
        Console.WriteLine("6. Drift at constant V (time stability)");
        Console.WriteLine("7. Noise at 0 V (current noise floor)");
        Console.WriteLine("8. Voltage log (V vs time)");
        Console.WriteLine("9. R vs Power");
        Console.WriteLine("10. Threshold finder (V at I > Ith)");    

        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                // Fixed 1k, auto compliance
                ProgramAuto.RunAutoFixed(R: 1000, Ilimit: 0.002);
                break;
            case "2":
                // Interactive
                ProgramAuto.RunAuto(Array.Empty<string>());
                break;

            case "3":
                ProgramAuto.RunBipolarSweep(Rohms: 9100, 
                    IcompA: 1e-3, VmaxCap: 10.0, nStepsPerSide: 10);
                break;

            case "4":
                ProgramAuto.RunPulsedSweep(Rohms: 9100, 
                    IcompA: 1e-3, VmaxCap: 10.0, nSteps: 10, pulseMs: 50, coolMs: 150);
                break;

            case "5":
                ProgramAuto.RunDeltaResistance(
                    Rohms: 9100,        
                    // use 1000 for 1k, 9100 for 9.1k
                    Vcomp: 10.0,
                    Vtarget: 1.0,
                    cycles: 20,
                    avgPerPolarity: 3,
                    settleMs: 50);
                break;

            case "6":
                // short drift run + clear filename on Desktop
                ProgramAuto.RunDrift(
                    csvPath: System.IO.Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                        $"drift_{DateTime.Now:yyyyMMdd_HHmmss}.csv"),
                    points: 60,
                    intervalMs: 200);
                break;

            case "7":
                // points, sample interval (seconds)
                ProgramAuto.RunNoiseAtZeroV_Simple(points: 300, delay_s: 0.05);
                break;

            default:
                Console.WriteLine("Unknown selection.");
                break;

           
            case "8":
                ProgramAuto.RunVoltageLog(
                    csvPath: "vlog.csv",
                    durationSec: 5,
                    sampleMs: 100);
                break;

            case "9":
                ProgramAuto.RunRvsPower(Rohms: 9100, 
                    IcompA: 1e-3, VmaxCap: 10.0, steps: 12);
                break;

            case "10":
                // Ask user for simple params
                Console.Write("Target current Ith in mA (e.g., 1): ");
                double ith_mA = double.TryParse(Console.ReadLine(), 
                    out var tmp1) ? tmp1 : 1.0;

                Console.Write("Max voltage Vmax (V, e.g., 5): ");
                double vmax = double.TryParse(Console.ReadLine(), 
                    out var tmp2) ? tmp2 : 5.0;

                Console.Write("Voltage step (V, e.g., 0.05): ");
                double vstep = double.TryParse(Console.ReadLine(), 
                    out var tmp3) ? tmp3 : 0.05;

                Console.Write("Compliance current (mA, e.g., 10): ");
                double icomp_mA = double.TryParse(Console.ReadLine(), 
                    out var tmp4) ? tmp4 : 10.0;

                ProgramAuto.RunThresholdFinder(
                    Ith_mA: ith_mA,
                    Vmax: vmax,
                    Vstep: vstep,
                    Icomp_mA: icomp_mA
                );
                break;

        }
    
    }
    
}