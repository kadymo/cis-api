using cis.DTOs;
using cis.Services;

namespace Endpoints;

public static class VoteEndpoints
{
    public static void MapVoteEndpoints(this WebApplication app)
    {
        var route = app.MapGroup("votes").RequireAuthorization();
        
        route.MapGet("/{id}", async (string id, VoteService service) =>
        {
            try
            {
                var vote = await service.GetVoteById(id);
                return Results.Ok(new
                {
                    success = true,
                    status = 200,
                    message = "Vote retrieved successfully.",
                    data = vote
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
                        message = "An error occurred while retrieving the vote.",
                        error = e.Message
                    },
                    statusCode: 500
                );
            }
        });
        
        route.MapGet("/users/{userId}", async (string userId, VoteService service) =>
        {
            try
            {
                var votes = await service.GetVotesByUser(userId);
                return Results.Ok(new
                {
                    success = true,
                    status = 200,
                    message = "Votes retrieved successfully.",
                    data = votes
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
        });
        
        route.MapGet("/ideas/{ideaId}", async (string ideaId, VoteService service) =>
        {
            try
            {
                var votes = await service.GetVotesByIdea(ideaId);
                return Results.Ok(new
                {
                    success = true,
                    status = 200,
                    message = "Votes retrieved successfully.",
                    data = votes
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
        });

        route.MapPost("/", async (VoteDto dto, VoteService service) =>
        {
            try
            {
                var vote = await service.CreateVote(dto);
                return Results.Ok(new
                {
                    success = true,
                    status = 201,
                    message = "Vote created successfully.",
                    data = vote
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
                        message = "An error occurred while creating the vote.",
                        error = e.Message
                    },
                    statusCode: 500
                );
            }
        });

        route.MapPatch("/{id}", async (string id, UpdateVoteDto dto, VoteService service) =>
        {
            try
            {
                var vote = await service.UpdateVote(id, dto);
                return Results.Ok(new
                {
                    success = true,
                    status = 201,
                    message = "Vote updated successfully.",
                    data = vote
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
                        message = "An error occurred while updating the vote.",
                        error = e.Message
                    },
                    statusCode: 500
                );
            }
        });

        route.MapDelete("/{id}", async (string id, VoteService service) =>
        {
            try
            {
                var result = await service.DeleteVote(id);
                return Results.Ok(new
                {
                    success = true,
                    status = 200,
                    message = "Vote deleted successfully.",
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
                        message = "An error occurred while deleting the vote.",
                        error = e.Message
                    },
                    statusCode: 500
                );
            }
        });
    }
    
}