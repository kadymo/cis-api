using cis.DTOs;
using cis.Services;

namespace Endpoints;

public static class TopicEndpoints
{
    public static void MapTopicEndpoints(this WebApplication app)
    {
        var route = app.MapGroup("topics").RequireAuthorization();
            
        route.MapGet("/{id}", async (string id, TopicService service) =>
        {
            try
            {
                var topic = await service.GetTopicById(id);
                return Results.Ok(new
                {
                    success = true,
                    status = 200,
                    message = "Topic retrieved successfully.",
                    data = topic
                });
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
            catch (KeyNotFoundException e)
            {
                return Results.NotFound(new
                {
                    success = false,
                    status = 404,
                    message = e.Message
                });
            }
            catch (Exception e)
            {
                return Results.Json(
                    new
                    {
                        success = false,
                        status = 500,
                        message = "An error occurred while retrieving the topic.",
                        error = e.Message
                    },
                    statusCode: 500
                );
            }
        });

        // GET /topics/
        route.MapGet("/", async (TopicService service) =>
        {
            try
            {
                var topics = await service.GetAllTopics();
                return Results.Ok(new
                {
                    success = true,
                    status = 200,
                    message = "Topics retrieved successfully.",
                    data = topics
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Results.Unauthorized();
            }
            catch (Exception e)
            {
                return Results.Json(
                    new
                    {
                        success = false,
                        status = 500,
                        message = "An error occurred while retrieving topics.",
                        error = e.Message
                    },
                    statusCode: 500
                );
            }
        });

        route.MapPost("/", async (TopicDto dto, TopicService service) =>
        {
            try
            {
                var topic = await service.CreateTopic(dto);
                return Results.Ok(new
                {
                    success = true,
                    status = 201,
                    message = "Topic created successfully.",
                    data = topic
                });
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
            catch (UnauthorizedAccessException)
            {
                return Results.Unauthorized();
            }
            catch (Exception e)
            {
                return Results.Json(
                    new
                    {
                        success = false,
                        status = 500,
                        message = "An error occurred while creating the topic.",
                        error = e.Message
                    },
                    statusCode: 500
                );
            }
        }).RequireAuthorization("Admin");

        route.MapPut("/{id}", async (string id, TopicUpdateDto dto, TopicService service) =>
        {
            try
            {
                var topic = await service.UpdateTopic(id, dto);
                return Results.Ok(new
                {
                    success = true,
                    status = 200,
                    message = "Topic updated successfully.",
                    data = topic
                });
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
            catch (KeyNotFoundException e)
            {
                return Results.NotFound(new
                {
                    success = false,
                    status = 404,
                    message = e.Message
                });
            }
            catch (UnauthorizedAccessException e)
            {
                return Results.Json(
                    new
                    {
                        success = false,
                        status = 401,
                        message = e.Message
                    },
                    statusCode: 401
                );
            }
            catch (Exception e)
            {
                return Results.Json(
                    new
                    {
                        success = false,
                        status = 500,
                        message = "An error occurred while updating the topic.",
                        error = e.Message
                    },
                    statusCode: 500
                );
            }
        });

        route.MapDelete("/{id}", async (string id, TopicService service) =>
        {
            try
            {
                var result = await service.DeleteTopic(id);
                return Results.Ok(new
                {
                    success = true,
                    status = 200,
                    message = "Topic deleted successfully.",
                    data = new { deleted = result }
                });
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
            catch (KeyNotFoundException e)
            {
                return Results.NotFound(new
                {
                    success = false,
                    status = 404,
                    message = e.Message
                });
            }
            catch (UnauthorizedAccessException e)
            {
                return Results.Json(
                    new
                    {
                        success = false,
                        status = 401,
                        message = e.Message
                    },
                    statusCode: 401
                );
            }
            catch (Exception e)
            {
                return Results.Json(
                    new
                    {
                        success = false,
                        status = 500,
                        message = "An error occurred while deleting the topic.",
                        error = e.Message
                    },
                    statusCode: 500
                );
            }
        });
    }
}