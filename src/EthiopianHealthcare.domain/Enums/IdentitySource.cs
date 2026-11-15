namespace EthiopianHealthcare.Domain.Enums
{
    /// <summary>
    /// How the person's identity was established at registration.
    /// Used for dedup and audit, not for lookup.
    /// </summary>
    public enum IdentitySource
    {
        Fayda,
        Passport,
        KebeleId,
        RefugeeId,
        Other
    }
}
