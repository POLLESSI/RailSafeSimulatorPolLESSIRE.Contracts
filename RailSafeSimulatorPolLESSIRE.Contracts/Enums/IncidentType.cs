namespace RailSafeSimulatorPolLESSIRE.Contracts.Enums;

public enum IncidentType
{
    Unknown = 0,

    SensorFailure = 1,
    SensorDisconnected = 2,
    InvalidReading = 3,
    ReadingOutOfRange = 4,

    CommunicationLost = 10,
    CommunicationTimeout = 11,

    DataInconsistency = 20,
    DuplicateReading = 21,

    SimulationFailure = 30,
    InfrastructureFailure = 31
}