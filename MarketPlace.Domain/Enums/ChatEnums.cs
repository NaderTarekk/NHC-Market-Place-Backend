namespace MarketPlace.Domain.Enums
{
    public enum ChatType
    {
        Bot = 0,
        LiveSupport = 1
    }

    public enum ChatStatus
    {
        Active = 0,
        Waiting = 1,
        Closed = 2
    }

    public enum MessageSenderType
    {
        Customer = 0,
        Bot = 1,
        Agent = 2
    }

}
