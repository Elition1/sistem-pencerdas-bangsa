using System.Globalization;
//interface konsol ECO-CLASS : menampikkan menu, membaca input, dan mencetak hasil.
// keputtusannya akan dobuat oleh class EcoClassAgent.
internal sealed class ConsoleApp
{
    //menu utama
    public void Run()
    {
        while(true) {
            Console.WriteLine("================================");
            Console.WriteLine("          MENU ECO-CLASS");
            Console.WriteLine("================================");
            Console.WriteLine("1. Simulasi keputusan ruangan");
            Console.WriteLine("2. Jalankan seluruh pengujian");
            Console.WriteLine("3. Proses dataset awal");
            Console.WriteLine("4. Keluar");
            Console.Write("Pilih menu (1-4): ");

            //baca input
            int choice;
            bool isValid;
            do
            {
                isValid = int.TryParse(Console.ReadLine(), out choice);
                if (!isValid || choice < 1 || choice > 4)
                {
                    Console.WriteLine("Input tidak valid! \nMasukkan angka antara 1 sampai 3: ");
                }
            } while(!isValid || choice < 1 || choice > 4);
            switch (choice)
            {
                    //menu 1 : simulasi manual
                    //Input yang mustahil ditolak oleh validasi agen dan pesannya ditampilkan.
                case 1:
                    try
                    {
                        RunInteractive();
                    } catch (ArgumentOutOfRangeException error)
                    {
                        Console.WriteLine($"\nInput tidak valid: {error.Message}\n");
                    }
                    break;
                case 2: //menjalankan seluruh scenario program
                    RunTests();
                    break;
                case 3: //proses dataset awal K01_ECO_CLASS.csv
                    RunDataSet();
                    break;
                case 4://keluar
                    Console.WriteLine("Terima kasih sudah menggunakan program ECO-CLASS");
                    return;
                default://tidak valid
                    Console.WriteLine("Pilihan tidak tersedia");
                    break;
            } 
        }
    }

    //membaca bilangan bulat (boleh bernilai berapa pun). Dikosongkan = null (data tidak tersedia).
    //dipakai untuk jumlah penghuni dan fan_rpm.
    private static int? GetOptionalInt(string promt) 
    {
        while(true)
        {
            Console.Write(promt);
            string bilangan =  Console.ReadLine()?.Trim() ?? "";
            if (bilangan.Length == 0)
            {
                return null;
            } 

            if (int.TryParse(bilangan, out int value))
            {
                return value;
            }
            Console.WriteLine("Masukan bilangan bulat yang valid");
        }        
    }
    //membaca angka desimal yang wajib diisi (koma diterima sebagai titik). diulang sampai input valid.
    private static double? GetOptionalDouble(string promt)
    {
        while (true)
        {
            Console.Write(promt);
            string raw = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
            if (raw.Length == 0)
            {
                return null;
            } 
            if (double.TryParse(raw, NumberStyles.Float, 
            CultureInfo.InvariantCulture, out double value) && 
            double.IsFinite(value))
            {
                return value;
            } 
            Console.WriteLine("Masukkan angka yang valid (mis. 27.5)");
        }
    }
    //membaca status biner, yaitu hanya 1, 0, atau kosong (= tidak diketahui). dipakai untuk status sensor dan kipas
    private static int? GetOptionalBinary(string promt)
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
            Console.WriteLine("Masukkan 1, 0, atau kosongkan jika status tidak diketahui.");
        }
    }
    //mencetak data ruangan. jejak state, keputusan akhir, dan penjelasannya
    private static void PrintResult(SensorReading reading, AgentResult result, FeedbackReading? feedback)
    {
        Console.WriteLine("\n========== HASIL ECO-CLASS ==========");
        Console.WriteLine("DATA RUANGAN");
        string tempText = reading.TempC is double temp
            ? $"{temp} °C"
            : "Tidak tersedia";
        string co2Text = reading.Co2Ppm is double co2
            ? $"{co2} ppm"
            : "Tidak tersedia";
        Console.WriteLine($"Suhu                 : {tempText}");
        Console.WriteLine($"Konsentrasi CO2      : {co2Text}");
        Console.WriteLine($"Jumlah penghuni      : {reading.People?.ToString() ?? "Tidak tersedia"}");
        Console.WriteLine($"Sensor valid         : {reading.SensorOk}");
        Console.WriteLine($"Kipas valid          : {reading.FanOk}");

        Console.WriteLine("\nPROSES STATE");
        foreach (AgentState state in result.StateLog)
        {
            Console.WriteLine($"- {state}");
        } 
        //penjelasannya sesuai dengan hasil pemeriksaan feedback kipas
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

    //menu 1 : pengguna mengisi data, agent memutuskan, lalu jika perlu ventilasi diminta feedback kipas
    private static void RunInteractive()
    {
        Console.WriteLine("\n========== ECO-CLASS ==========");
        Console.WriteLine("Simulasi agen pendukung keputusan ventilasi ruang kelas");
        Console.WriteLine("Masukkan data kondisi ruangan!\n");

        double? tempC = GetOptionalDouble("Suhu ruangan (°C): ");
        double? co2Ppm = GetOptionalDouble("Konsentrasi  CO2 (ppm): ");
        int? people = GetOptionalInt("Jumlah penghuni (kosongkan jika data tidak tersedia): ");
        int? sensorOk = GetOptionalBinary(
            "Validitas sensor (1 = valid, 0 = tidak valid, kosong = tidak diketahui): ");
        int? fanOk = GetOptionalBinary(
            "Kondisi kipas (1 = berfungsi, 0 = bermasalah, kosong = tidak diketahui): ");

        var reading = new SensorReading("Manual", tempC, co2Ppm, people, sensorOk, fanOk);

        //keputusan awal dari agent
        AgentResult result = EcoClassAgent.Decide(reading);
        FeedbackReading? feedback = null;

        //hanya keputusan VENTILATE yg butuh feedback kipas
        if (result.Decision == AgentAction.VENTILATE)
        {
            Console.WriteLine("\nPerintah VENTILATE dikirim");
            Console.Write("Masukkan feedback ACK (OK / selain OK): ");
            string ack = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();
            int? fanRpm = GetOptionalInt("Masukkan fan_rpm (putaran kipas/menit): ");

            feedback = new FeedbackReading(ack, fanRpm);
            result = EcoClassAgent.RunCycle(reading, feedback);
        }

        PrintResult(reading, result, feedback);
    }

    //RUNTEST (bawaan)
    //Tiap skenario punya data, feedback, hasil yg expected dan keterangan
    //expected ditetapkan lebih dulu dr hitungan manual, bukan dari output program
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
            ("T8", new("T8", 30, 1600, 24, 1, 1), new("ERROR", 1200),
                AgentAction.ESCALATE_TECH, "ACK gagal meskipun kipas berputar")
        };

        Console.WriteLine("\n================ HASIL PENGUJIAN ECO-CLASS ================");
        Console.WriteLine($"{"ID",-5} {"EXPECTED",-18} {"ACTUAL",-18} {"STATUS",-8} KETERANGAN");
        Console.WriteLine(new string('-', 100));

        int passed = 0;

        foreach (var test in tests)
        {    
            //jalankan 1 siklus full 
            AgentResult result = EcoClassAgent.RunCycle(test.Reading, test.Feedback);
            //khusus T5 (penghuni kosong), jejak state jg harus berhenti di CEK_PENGHUNI
            bool stateLogCorrect = test.Id != "T5" ||
                result.StateLog.SequenceEqual(new[]
                {
                    AgentState.MENERIMA_DATA,
                    AgentState.VALIDASI_SENSOR,
                    AgentState.VALIDASI_KIPAS,
                    AgentState.CEK_PENGHUNI
                });

            //lulus jika tindakan akhir sama dengan expeted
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
    /**
    Menu 3: membaca K01_ECO_CLASS.csv, menjalankan keputusan awal untuk setiap barus
    lalu membandingkannya dengan expected hasil hitungan manual
    */
    private static void RunDataSet()
    {
        const string path = "K01_ECO_CLASS.csv";//folder csv

        if (!File.Exists(path))
        {
            Console.WriteLine($"Dataset tidak ditemukan: {Path.GetFullPath(path)}");
            return;
        }

        var expected = new Dictionary<string, AgentAction>//expected per ID dr hitungan manual
        {
            ["C1"] = AgentAction.MONITOR,
            ["C2"] = AgentAction.VENTILATE,
            ["C3"] = AgentAction.VENTILATE,
            ["C4"] = AgentAction.ECO_IDLE,
            ["C5"] = AgentAction.VERIFY_SENSOR,
            ["C6"] = AgentAction.ESCALATE_TECH
        };

        int passed = 0;
        int failed = 0;

        Console.WriteLine("\nID    EXPECTED           ACTUAL             STATUS");
        Console.WriteLine(new string('-', 60));

        //lewati baris judul, lalu proses tiap baris data
        foreach (string line in File.ReadLines(path).Skip(1)) 
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            //kolom : id, temp_c,co2_ppm, people, sensor_ok, fan_ok
            string[] columns = line.Split(',');

            var reading = new SensorReading(
                columns[0],
                double.Parse(columns[1], CultureInfo.InvariantCulture),
                double.Parse(columns[2], CultureInfo.InvariantCulture),
                int.Parse(columns[3], CultureInfo.InvariantCulture),
                int.Parse(columns[4], CultureInfo.InvariantCulture),
                int.Parse(columns[5], CultureInfo.InvariantCulture)
            );

            AgentAction expectedAction = expected[reading.Id];
            //hanya keputusan awal yang dibandingkan
            AgentResult result = EcoClassAgent.Decide(reading);
            bool isPassed = result.Decision == expectedAction;

            if (isPassed)
                passed++;
            else
                failed++;

            Console.WriteLine(
                $"{reading.Id,-5} {expectedAction,-18} {result.Decision,-18} " +
                $"{(isPassed ? "PASS" : "FAIL")}");
        }

        Console.WriteLine(new string('-', 60));
        Console.WriteLine($"Total: {passed + failed} | PASS: {passed} | FAIL: {failed}");
    }
}

