using System.Globalization;
internal sealed class ConsoleApp
{
    public void Run()
    {
        while(true) {
            Console.WriteLine("================================");
            Console.WriteLine("          MENU ECO-CLASS");
            Console.WriteLine("================================");
            Console.WriteLine("1. Simulasi keputusan ruangan");
            Console.WriteLine("2. Jalankan seluruh pengujian");
            Console.WriteLine("3. Keluar");
            Console.Write("Pilih menu (1-3): ");
            int choice;
            bool isValid;
            do
            {
                isValid = int.TryParse(Console.ReadLine(), out choice);
                if (!isValid || choice < 1 || choice > 3)
                {
                    Console.WriteLine("Input tidak valid! \nMasukkan angka antara 1 sampai 3: ");
                }
            } while(!isValid || choice < 1 || choice > 3);
            switch (choice)
            {
                case 1:
                    try
                    {
                        RunInteractive();
                    } catch (ArgumentOutOfRangeException error)
                    {
                        Console.WriteLine($"\nInput tidak valid: {error.Message}\n");
                    }
                    break;
                case 2:
                    RunTests();
                    break;
                case 3:
                    Console.WriteLine("Terima kasih sudah menggunakan program ECO-CLASS");
                    return;
                default:
                    Console.WriteLine("Pilihan tidak tersedia");
                    break;
            } 
        }
    }

    private static int GetInt(string promt) 
    {
        while(true)
        {
            Console.Write(promt);
            string bilangan =  Console.ReadLine()?.Trim() ?? "";

            if (int.TryParse(bilangan, out int value))
            {
                return value;
            }
            Console.WriteLine("Masukan bilangan bulat yang valid");
        }        
    }

    private static double GetDouble(string promt)
    {
        while (true)
        {
            Console.Write(promt);
            string raw = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
            if (double.TryParse(raw, NumberStyles.Float, 
            CultureInfo.InvariantCulture, out double value) && 
            double.IsFinite(value))
            {
                return value;
            } 
            Console.WriteLine("Masukkan angka yang valid (mis. 27.5)");
        }
    }

    private static int? GetOptionalInt(string promt)
    {
        while (true)
        {
            Console.WriteLine(promt);
            string raw = Console.ReadLine()?.Trim() ?? "";
            if (raw.Length == 0)
            {
                return null;
            } 
            if (int.TryParse(raw, out int value) && value is 0 or 1)
            {
                return value;
            }
            Console.WriteLine("Masukkan 1, 0, , atau kosongkan jika tidak tersedia");
        }
    }

    private static void PrintResult(SensorReading reading, AgentResult result, FeedbackReading? feedback)
    {
        Console.WriteLine("\n========== HASIL ECO-CLASS ==========");
        Console.WriteLine("DATA RUANGAN");
        Console.WriteLine($"Suhu                 : {reading.TempC} °C");
        Console.WriteLine($"Konsentrasi CO2      : {reading.Co2Ppm} ppm");
        Console.WriteLine($"Jumlah penghuni      : {reading.People?.ToString() ?? "Tidak tersedia"}");
        Console.WriteLine($"Sensor valid         : {reading.SensorOk}");
        Console.WriteLine($"Kipas valid          : {reading.FanOk}");

        Console.WriteLine("\nPROSES STATE");
        foreach (AgentState state in result.StateLog)
        {
            Console.WriteLine($"- {state}");
        } 

        string explanation = result.FeedbackStatus switch
        {
            FeedbackVerificationStatus.Confirmed =>
                $"Ventilasi terkonfirmasi. ACK = {feedback?.Ack} dan " +
                $"fan_rpm = {feedback?.FanRpm} (> 0).",

            FeedbackVerificationStatus.NotConfirmed =>
                "Ventilasi tidak terkonfirmasi. ACK harus OK dan fan_rpm harus lebih dari 0. " +
                "Teknisi perlu memeriksa kipas.",

            _ => result.Explanation
        };

        Console.WriteLine("\nKEPUTUSAN AKHIR");
        Console.WriteLine($">>> {result.FinalAction}");
        Console.WriteLine(explanation);
        Console.WriteLine("=====================================\n");
    }
    private static void RunInteractive()
    {
        Console.WriteLine("\n========== ECO-CLASS ==========");
        Console.WriteLine("Simulasi agen pendukung keputusan ventilasi ruang kelas");
        Console.WriteLine("Masukkan data kondisi ruangan!\n");

        double tempC = GetDouble("Suhu ruangan (°C): ");
        double co2Ppm = GetDouble("Konsentrasi  CO2 (ppm): ");
        int? people = GetOptionalInt("Jumlah penghuni (kosongkan jika data tidak tersedia): ");
        int sensorOk;
        while(true)
        {
            sensorOk = GetInt("Validitas sensor (1 = valid, 0 = tidak valid): ");
            if (sensorOk is 1 or 0)
            {
                break;
            }
            Console.WriteLine("Input tidak valid! coba lagi");
        }

        int fanOk;
        while(true)
        {
            fanOk = GetInt("Validitas kipas (1 = valid, 0 = tidak valid): ");
            if (fanOk is 1 or 0)
            {
                break;
            }
            Console.WriteLine("Input tidak valid! coba lagi");
        }

        var reading = new SensorReading("Manual", tempC, co2Ppm, people, sensorOk, fanOk);

        AgentResult result = EcoClassAgent.Decide(reading);
        FeedbackReading? feedback = null;

        if (result.Decision == AgentAction.VENTILATE)
        {
            Console.WriteLine("\nPerintah VENTILATE dikirim");
            Console.Write("Masukkan feedback ACK (OK / selain OK): ");
            string ack = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();
            int fanRpm = GetInt("Masukkan fan_rpm (putaran kipas/menit): ");

            feedback = new FeedbackReading(ack, fanRpm);
            result = EcoClassAgent.RunCycle(reading, feedback);
        }

        PrintResult(reading, result, feedback);
    }
    
    private static void RunTests()
    {
        var tests = new (string Id, SensorReading Reading, FeedbackReading? Feedback,
            AgentAction Expected, string Description)[]
        {
            ("C1", new("C1", 26, 800, 12, 1, 1), null,
                AgentAction.MONITOR, "Kondisi normal"),
            ("C2", new("C2", 30, 1600, 24, 1, 1), new("OK", 1200),
                AgentAction.VENTILATE, "Suhu dan CO2 melewati ambang"),
            ("C3", new("C3", 27, 1100, 20, 1, 1), new("OK", 1200),
                AgentAction.VENTILATE, "CO2 melewati ambang"),
            ("C4", new("C4", 24, 650, 0, 1, 1), null,
                AgentAction.ECO_IDLE, "Ruangan kosong"),
            ("C5", new("C5", 30, 1600, 24, 0, 1), null,
                AgentAction.VERIFY_SENSOR, "Sensor tidak valid"),
            ("C6", new("C6", 30, 1600, 24, 1, 0), null,
                AgentAction.ESCALATE_TECH, "Kipas bermasalah"),
            ("T1", new("T1", 26, 800, 12, 1, 1), null,
                AgentAction.MONITOR, "Kondisi normal"),
            ("T2", new("T2", 29, 800, 12, 1, 1), new("OK", 1200),
                AgentAction.VENTILATE, "Batas suhu"),
            ("T3", new("T3", 27, 1000, 12, 1, 1), new("OK", 1200),
                AgentAction.VENTILATE, "Batas CO2"),
            ("T4", new("T4", 30, 1600, 24, 0, 1), null,
                AgentAction.VERIFY_SENSOR, "Sensor tidak valid meskipun suhu dan CO2 tinggi"),
            ("T5", new("T5", 27, 800, null, 1, 1), null,
                AgentAction.VERIFY_SENSOR, "Data jumlah penghuni tidak tersedia"),
            ("T6", new("T6", 30, 1600, 24, 0, 0), null,
                AgentAction.VERIFY_SENSOR, "Sensor dan kipas bermasalah; sensor diprioritaskan"),
            ("T7", new("T7", 30, 1600, 24, 1, 1), new("OK", 0),
                AgentAction.ESCALATE_TECH, "ACK OK tetapi kipas tidak berputar"),
            ("T8", new("T8", 30, 1600, 24, 1, 1), new("OK", 0),
                AgentAction.ESCALATE_TECH, "Kipas tidak terdeteksi berputar")
        };

        Console.WriteLine("\n================ HASIL PENGUJIAN ECO-CLASS ================");
        Console.WriteLine($"{"ID",-5} {"EXPECTED",-18} {"ACTUAL",-18} {"STATUS",-8} KETERANGAN");
        Console.WriteLine(new string('-', 100));

        int passed = 0;

        foreach (var test in tests)
        {
            AgentResult result = EcoClassAgent.RunCycle(test.Reading, test.Feedback);
            bool stateLogCorrect = test.Id != "T5" ||
                result.StateLog.SequenceEqual(new[]
                {
                    AgentState.MENERIMA_DATA,
                    AgentState.VALIDASI_SENSOR,
                    AgentState.VALIDASI_KIPAS,
                    AgentState.CEK_PENGHUNI
                });

            bool success = result.FinalAction == test.Expected && stateLogCorrect;
            if (success)
            {
                passed++;
            }           

            Console.WriteLine(
                $"{test.Id,-5} {test.Expected,-18} {result.FinalAction,-18} " +
                $"{(success ? "LULUS" : "GAGAL"),-8} {test.Description}");
        }
        Console.WriteLine(new string('-', 100));
        Console.WriteLine($"Total pengujian: {tests.Length}");
        Console.WriteLine($"Lulus          : {passed}");
        Console.WriteLine($"Gagal          : {tests.Length - passed}");
        Console.WriteLine("============================================================\n");
    }
}

