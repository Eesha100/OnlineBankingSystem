namespace OnlineBankingSystem.Models
{
    public class Enum
    {
        public enum TransactionStatus
        {
            Success,
            Failed
        }

        public enum ServiceRequestType
        {
            ChequeBook,
            ChangeAddress,
            StopPayment
        }

        public enum ServiceRequestStatus
        {
            Pending,
            Completed
        }
    }
}
