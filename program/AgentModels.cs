using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipelines;
using System.Net;
using System.Runtime.CompilerServices;

public enum AgentAction
{
    VERIFY_SENSOR,
    ESCALATE_TECH,
    ECO_IDLE,
    VENTILATE,
    MONITOR
}

public enum AgentState
{
    MENERIMA_DATA,
    VALIDASI_SENSOR,
    VALIDASI_KIPAS,
    CEK_PENGHUNI,
    EVALUASI_KONDISI,
    VERIFIKASI_FEEDBACK
}

public record SensorReading(
    string Id,
    double? TempC,
    double? Co2Ppm,
    int? People,
    int? SensorOk,
    int? FanOk
);

public record FeedbackReading(string? Ack, int? FanRpm);

public record AgentResult(
    AgentAction Decision,
    string Explanation,
    IReadOnlyList<AgentState> StateLog,
    AgentAction FinalAction,
    FeedbackVerificationStatus FeedbackStatus
);

public enum FeedbackVerificationStatus
{
    NotChecked,
    Confirmed,
    NotConfirmed
}