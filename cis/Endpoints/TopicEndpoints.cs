using cis.DTOs;
using cis.Services;

namespace Endpoints;

public static class TopicEndpoints
{
    public static void MapTopicEndpoints(this WebApplication app)
    {
        var route = app.MapGroup("topics").RequireAuthorization();
            
        route.MapGet("/{id}", async (String id, TopicService service) =>
        {
            var topic = await service.GetTopicById(id);
            return Results.Ok(topic);
        });

        route.MapPost("/", async (TopicDto dto, TopicService service) =>
        {
            var topic = await service.CreateTopic(dto);
            return Results.Ok(topic);
        });
    }

}