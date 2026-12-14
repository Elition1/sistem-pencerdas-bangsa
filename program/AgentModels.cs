using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipelines;
using System.Net;
using System.Runtime.CompilerServices;

// Definisikan Agent Action dilakukan
public enum AgentAction
{
    VERIFY_SENSOR,
    ESCALATE_TECH,
    ECO_IDLE,
    VENTILATE,
    MONITOR
}

// Definisikan State Agent yang dilakukan
public enum AgentState
{
    MENERIMA_DATA,
    VALIDASI_SENSOR,
    VALIDASI_KIPAS,
    CEK_PENGHUNI,
    EVALUASI_KONDISI,
    VERIFIKASI_FEEDBACK
}

// Definisikan Sensor Agent untuk Pembacaan Data
public record SensorReading(
    string Id,
    double? TempC,
    double? Co2Ppm,
    int? People,
    int? SensorOk,
    int? FanOk
);

// Definisikan Kondisi Kipas dan Kecepatannya 
public record FeedbackReading(string? Ack, int? FanRpm);

// Membuat hasil Keputusan Agen yang dilakukan
public record AgentResult(
    AgentAction Decision,
    string Explanation,
    IReadOnlyList<AgentState> StateLog,
    AgentAction FinalAction,
    FeedbackVerificationStatus FeedbackStatus
);

// Mendefinisikan hasil statis verifikasi feedback
public enum FeedbackVerificationStatus
{
    NotChecked,
    Confirmed,
    NotConfirmed
}