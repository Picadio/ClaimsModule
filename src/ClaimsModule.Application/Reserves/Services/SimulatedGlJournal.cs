namespace ClaimsModule.Application.Reserves.Services;

public sealed record SimulatedGlJournal(string DebitAccount, string CreditAccount, decimal Amount,
    string PostingKey, string PostingJobId)
{
    public static SimulatedGlJournal For(decimal amount, string postingKey, string jobId)
    {
        const string change = "Change in Outstanding Reserves";
        const string outstanding = "Outstanding Loss Reserves";
        return amount > 0 ? new(change, outstanding, amount, postingKey, jobId)
            : new(outstanding, change, -amount, postingKey, jobId);
    }
}
