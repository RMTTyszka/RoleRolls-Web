namespace RoleRollsPocketEdition.Attacks.Services;

/// <summary>An unarmed attack without a valid grip choice.</summary>
public class UnarmedGripException() : Exception("An unarmed attack needs a light, medium or heavy grip.");
