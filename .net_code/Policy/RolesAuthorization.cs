namespace Opdracht3_wpfw.Policy
{
    public static class RolesAuthorization
    {
        public static IServiceCollection AddAppAuthorization(this IServiceCollection services)
        {
            services.AddAuthorizationBuilder()
                .AddPolicy(AppPolicies.CanRead, p => p.RequireAuthenticatedUser())
                .AddPolicy(AppPolicies.CanWrite, p => p.RequireRole(Roles.Editor, Roles.Admin))
                .AddPolicy(AppPolicies.ManageUsers, p => p.RequireRole(Roles.Admin));

            return services;
        }
    }
}
