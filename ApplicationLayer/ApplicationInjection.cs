using ApplicationLayer.Common.Interfaces;
using ApplicationLayer.Features.Auth;
using ApplicationLayer.Features.CardItem;
using ApplicationLayer.Features.Group;
using ApplicationLayer.Features.Label;
using ApplicationLayer.Features.TaskItem;
using ApplicationLayer.Features.User;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ApplicationLayer;

public static class ApplicationInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddTransient<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IGroupService, GroupService>();
        services.AddScoped<ICardItemService, CardItemService>();
        services.AddScoped<ITaskItemService, TaskItemService>();
        services.AddScoped<ILabelService, LabelService>();

        return services;
    }
}