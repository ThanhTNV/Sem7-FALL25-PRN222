namespace Domain.Enum;

public enum UserStatus { Active = 0, Suspended = 1 }
public enum KycStatus { None = 0, Pending = 1, Verified = 2, Rejected = 3 }


public enum ListingType { EV = 0, Battery = 1 }
public enum ListingStatus { Draft = 0, PendingReview = 1, Published = 2, Sold = 3, Archived = 4 }


public enum AuctionStatus { Draft = 0, Active = 1, Ended = 2, Cancelled = 3 }


public enum OrderType { BuyNow = 0, Auction = 1 }
public enum OrderStatus { PendingPayment = 0, EscrowFunded = 1, AwaitingHandover = 2, Completed = 3, Disputed = 4, Cancelled = 5 }


public enum EscrowState { Created = 0, Funded = 1, Released = 2, Refunded = 3, OnHold = 4 }


public enum PaymentMethod { Wallet = 0, Banking = 1, Card = 2, CashOnDelivery = 3 }
public enum PaymentStatus { Pending = 0, Succeeded = 1, Failed = 2, Refunded = 3 }


public enum DisputeState { Open = 0, UnderReview = 1, ResolvedBuyer = 2, ResolvedSeller = 3, Cancelled = 4 }