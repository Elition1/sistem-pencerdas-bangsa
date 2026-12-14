//"otak" ECO-CLASS 

public static class EcoClassAgent
{
    // Batasan Aturan Tetap
    public const int Co2Threshold = 1000;
    public const int TempThreshold = 29;

    // Validasi Ruang data Input 
    private static void ValidateRoomData(SensorReading r) {
        if (r.TempC is double temp &&
            (!double.IsFinite(temp) || temp < -10 || temp > 50))
        {
            throw new ArgumentOutOfRangeException(
                nameof(r), "Suhu harus berupa angka valid dalam rentang -10 sampai 50 °C");
        }

        if (r.Co2Ppm is double co2 &&
            (!double.IsFinite(co2) || co2 < 0))
        {
            throw new ArgumentOutOfRangeException(nameof(r), "Konsentrasi CO2 harus berupa angka valid dan tidak negatif");
        }

        if (r.People is < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(r), "Jumlah penghuni tidak boleh negatif");
        }

        if (r.SensorOk is not null and not 0 and not 1) {
            throw new ArgumentOutOfRangeException(nameof(r), "SensorOk hanya boleh bernilai 0 atau 1");
        }

        if (r.FanOk is not null and not 0 and not 1) {
            throw new ArgumentOutOfRangeException(nameof(r), "FanOk hanya boleh bernilai 0 atau 1");
        }
    }

    // Berurutan, Hasil keputusan berdasarkan aturan yang dilanggar pertama
    public static AgentResult Decide(SensorReading r)
    {
        ArgumentNullException.ThrowIfNull(r);
        ValidateRoomData(r);
        var status = new List<AgentState>
        {
            AgentState.MENERIMA_DATA,
            AgentState.VALIDASI_SENSOR
        };
        
        AgentResult Result(AgentAction action, string explanation) => new(action, explanation, status.ToArray(), action, FeedbackVerificationStatus.NotChecked); 

        // Rule 1: Validasi sensor
        if (r.TempC is null || r.Co2Ppm is null || r.SensorOk is null || r.SensorOk != 1)
        {
            return Result(AgentAction.VERIFY_SENSOR, "Sensor tidak valid atau data suhu/CO2 tidak tersedia");
        }

        status.Add(AgentState.VALIDASI_KIPAS);

        // Rule 2: Validasi kipas
        if (r.FanOk is null || r.FanOk != 1)
        {
            return Result(AgentAction.ESCALATE_TECH, "Status kipas tidak valid atau kipas bermasalah; teknisi perlu memeriksanya");
        }

        status.Add(AgentState.CEK_PENGHUNI);

        // Data penghuni tidak tersedia
        if (r.People is null)
        {
            return Result(AgentAction.VERIFY_SENSOR, "Data jumlah penghuni tidak tersedia. Verifikasi diperlukan.");
        }
        // Rule 3: Empty room
        if (r.People == 0)
        {
            return Result(AgentAction.ECO_IDLE, "Ruangan sedang kosong, mode hemat energi dijalankan");
        }
        status.Add(AgentState.EVALUASI_KONDISI);

        // Rule 4: OR-threshold check (>=, not >)
        if (r.Co2Ppm >= Co2Threshold || r.TempC >= TempThreshold)
        {
            return Result(AgentAction.VENTILATE, "Suhu atau konsentasi CO2 melewati ambang, perintah ventilasi perlu dijalankan");
        }

        // Rule 5: Default normal state
        return Result(AgentAction.MONITOR, "Suhu dan CO2 masih aman. Pantau ruangan");
    }

    // Step 4: Closed-loop feedback verifier (State S5)
    public static bool VerifyFeedback(FeedbackReading? feedback)
    {
        return feedback is not null &&
               feedback.Ack == "OK" &&
               feedback.FanRpm is > 0;
    }

    // Step 5: Runner combining decision and post-action verification
    public static AgentResult RunCycle(SensorReading reading, FeedbackReading? feedback = null)
    {
        var result = Decide(reading);

        // Output Keputusan diambil tanpa ada masalah
        if (result.Decision != AgentAction.VENTILATE)
        {
            return result;
        }
        var status = result.StateLog.ToList();
        status.Add(AgentState.VERIFIKASI_FEEDBACK);
        bool confirmed = VerifyFeedback(feedback);

        // Output Verifikasi Ventilasi
        return confirmed ? result with {
            StateLog = status,
            FinalAction = AgentAction.VENTILATE,
            FeedbackStatus = FeedbackVerificationStatus.Confirmed
        } : result with {
            StateLog = status,
            FinalAction = AgentAction.ESCALATE_TECH,
            FeedbackStatus = FeedbackVerificationStatus.NotConfirmed
        };
    }
}
