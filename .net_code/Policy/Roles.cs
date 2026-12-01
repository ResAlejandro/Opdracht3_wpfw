namespace Opdracht3_wpfw.Policy;

public class Roles
{
    public const string Gast = "Gast";
    public const string Editor = "Editor";
    public const string Admin = "Admin";

    // Eén lijst die gebruikt wordt voor het aanmaken van de rollen
    public static readonly string[] All = [Gast, Editor, Admin];
}

public static class AppPolicies
{
    public const string CanRead = "CanRead";           // elke aangemelde gebruiker
    public const string CanWrite = "CanWrite";         // Editor en Admin
    public const string ManageUsers = "ManageUsers";   // alleen Admin
}


