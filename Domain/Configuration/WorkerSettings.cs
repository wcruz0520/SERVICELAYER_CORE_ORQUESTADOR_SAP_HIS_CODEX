namespace Domain.Configuration
{
    public class WorkerSettings
    {
        public WorkerConfig? Worker { get; set; }
        public DocumentConfig? DocumentStockTransfer { get; set; }
        public DocumentConfig? DocumentDeliveryNotes { get; set; }
        public RetentionDaysConfig? RetentionDaysConfig { get; set; }
        public FileLoggerConfig? FileLoggerConfig { get; set; }
    }

    public class WorkerConfig
    {
        public int IsEnableFlag { get; set; }
        public int LoopInterval { get; set; } // Milisegundos
    }

    public class DocumentConfig
    {
        public int IsEnableFlag { get; set; }
        public string? FromDateToTake { get; set; }
    }

    public class RetentionDaysConfig
    {
        public int RetentionDays { get; set; }
    }

    public class FileLoggerConfig
    {
        public string LogLevel { get; set; } = "Information";
    }
}






