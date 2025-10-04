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
            try
            {
                var topic = await service.GetTopicById(id);
                return Results.Ok(topic);
            }
            catch (ArgumentException e)
            {
                return Results.BadRequest(new
                {
                    success = false,
                    status = 400,
                    message = e.Message
                });
            }
        });

        route.MapGet("/", async (TopicService service) =>
        {
            try
            {
                var topics = await service.GetAllTopics();
                return Results.Ok(topics);
            }
            catch (UnauthorizedAccessException e)
            {
                return Results.Unauthorized();
            }
        });

        route.MapPost("/", async (TopicDto dto, TopicService service) =>
        {
            try
            {
                var topic = await service.CreateTopic(dto);
                return Results.Ok(topic);
            }
            catch (ArgumentException e)
            {
                return Results.BadRequest(new
                {
                    success = false,
                    status = 400,
                    message = e.Message
                });
            }
            catch (UnauthorizedAccessException e)
            {
                return Results.Unauthorized();
            }
        }).RequireAuthorization("Admin");
    }

}