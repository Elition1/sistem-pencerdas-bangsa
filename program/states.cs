using System;
using System.Collections.Generic;
using System.IO;

public enum AgentAction
{
    VERIFY_SENSOR,
    ESCALATE_TECH,
    ECO_IDLE,
    VENTILATE,
    MONITOR
}

public record SensorReading(
    string Id,
    int? TempC,
    int? Co2Ppm,
    int? People,
    int? SensorOk,
    int? FanOk
);

public record FeedbackReading(string? Ack, int? FanRpm);

public static class EcoClassAgent
{
    // Named thresholds ("ketentuan simulasi")
    public const int Co2Threshold = 1000;
    public const int TempThreshold = 29;

    // Step 3: Ordered, first-match-wins decision function (States S1–S4)
    public static AgentAction Decide(SensorReading r)
    {
        // Rule 1: Missing required input or invalid sensor (covers T5)
        if (r.TempC is null || r.Co2Ppm is null || r.People is null ||
            r.SensorOk is null || r.FanOk is null || r.SensorOk != 1)
        {
            return AgentAction.VERIFY_SENSOR;
        }

        // Rule 2: Invalid fan status
        if (r.FanOk != 1)
        {
            return AgentAction.ESCALATE_TECH;
        }

        // Rule 3: Empty room
        if (r.People == 0)
        {
            return AgentAction.ECO_IDLE;
        }

        // Rule 4: OR-threshold check (>=, not >)
        if (r.Co2Ppm >= Co2Threshold || r.TempC >= TempThreshold)
        {
            return AgentAction.VENTILATE;
        }

        // Rule 5: Default normal state
        return AgentAction.MONITOR;
    }

    // Step 4: Closed-loop feedback verifier (State S5)
    public static bool VerifyFeedback(FeedbackReading? feedback)
    {
        return feedback is not null &&
               feedback.Ack == "OK" &&
               feedback.FanRpm is > 0;
    }

    // Step 5: Runner combining decision and post-action verification
    public static (AgentAction Decision, string FeedbackStatus, AgentAction FinalAction) RunCycle(
        SensorReading reading,
        FeedbackReading? feedback = null)
    {
        var decision = Decide(reading);

        // Output Keputusan diambil tanpa ada masalah
        if (decision != AgentAction.VENTILATE || feedback is null)
        {
            return (decision, "not checked", decision);
        }

        bool confirmed = VerifyFeedback(feedback);

        // Output Verifikasi Ventilasi
        return confirmed
            ? (decision, "confirmed", AgentAction.VENTILATE)
            : (decision, "not confirmed", AgentAction.ESCALATE_TECH);
    }
}