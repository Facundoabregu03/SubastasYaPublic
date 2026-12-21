namespace Domain.Constants
{
    public static class ActionLog
    {
        public const string FinishedAuction = "FINISHED_AUCTION";
        public const string ScheduledAuction = "SCHEDULED_AUCTION";
        public const string ActiveAuction = "ACTIVE_AUCTION";
        public const string BidPlaced = "BID_PLACED";
        public const string BidRejectedInsufficientAmount = "BID_REJECTED_INSUFFICIENT_AMOUNT";
        public const string BidRejectedForConcurrency = "BID_REJECTED_CONCURRENCY";
        public const string BalanceCreditBySale = "BALANCE_CREDITED_SALE";
        public const string BalanceCreditedByDeposit = "BALANCE_CREDITED_DEPOSIT";
        public const string BalanceHeldForBid = "BALANCE_HELD_BID";
        public const string SnipingDetected = "SNIPING_DETECTED";
        public const string BidRejectedForAuctionNotActive = "BID_REJECTED_AUCTION_NOT_ACTIVE";
        public const string BidRejectedForInsufficientBalance = "BID_REJECTED_INSUFFICIENT_BALANCE";
        public const string AuctionDesert = "NO_BIDS_AUCTION";

    }
}
