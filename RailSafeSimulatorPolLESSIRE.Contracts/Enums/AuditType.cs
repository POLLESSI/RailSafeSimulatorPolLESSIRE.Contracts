namespace RailSafeSimulatorPolLESSIRE.Contracts.Enums;

public enum AuditType
{
    None = 0,

    LoginSucceeded = 1,
    LoginFailed = 2,
    Logout = 3,
    AccessDenied = 4,

    SimulationStarted = 10,
    SimulationStopped = 11,
    SimulationPaused = 12,
    SimulationReset = 13,

    ConfigurationChanged = 20,
    SensorConfigured = 21,

    IncidentCreated = 30,
    IncidentAcknowledged = 31,
    IncidentResolved = 32,

    DataExported = 40,
    SystemError = 50
}