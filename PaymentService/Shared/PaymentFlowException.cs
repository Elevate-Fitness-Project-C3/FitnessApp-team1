namespace PaymentService.Shared
{
    public class PaymentFlowException : Exception
    {
        public int StatusCode { get; }
        public PaymentFlowException(string message, int statusCode) : base(message)
            => StatusCode = statusCode;
    }
}
