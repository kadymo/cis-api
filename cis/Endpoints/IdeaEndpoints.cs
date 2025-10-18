using cis.DTOs;
using cis.Services;

namespace Endpoints;

public static class IdeaEndpoints
{
    public static void MapIdeaEndpoints(this WebApplication app)
    {
        var route = app.MapGroup("ideas").RequireAuthorization();

        // READ - Get all ideas
        route.MapGet("/", async (string? orderBy, IdeaService service) =>
        {
            try
            {
                var ideas = await service.GetAllIdeas();
                var data = ideas;
                
                switch (orderBy)
                {
                    case "title":
                        data = ideas.OrderBy(i => i.Title);
                        break;
                    case "voteCount":
                        data = ideas.OrderByDescending(i => i.VoteCount);
                        break;
                }
                
                return Results.Ok(new
                {
                    success = true,
                    status = 200,
                    message = "Ideas retrieved successfully.",
                    data
                });
            }
            catch (Exception e)
            {
                return Results.Json(
                    new
                    {
                        success = false,
                        status = 500,
                        message = "An error occurred while retrieving ideas.",
                        error = e.Message
                    },
                    statusCode: 500
                );
            }
        });

        // READ - Get ideas by user
        route.MapGet("/users/{userId}", async (string userId, string? orderBy, IdeaService service) =>
        {
            try
            {
                var ideas = await service.GetIdeasByUser(userId);
                var data = ideas;
                
                switch (orderBy)
                {
                    case "title":
                        data = ideas.OrderBy(i => i.Title);
                        break;
                    case "voteCount":
                        data = ideas.OrderByDescending(i => i.VoteCount);
                        break;
                }
                
                return Results.Ok(new
                {
                    success = true,
                    status = 200,
                    message = "User ideas retrieved successfully.",
                    data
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
            catch (Exception e)
            {
                return Results.Json(
                    new
                    {
                        success = false,
                        status = 500,
                        message = "An error occurred while retrieving user ideas.",
                        error = e.Message
                    },
                    statusCode: 500
                );
            }
        });

        // READ - Get ideas by topic
        route.MapGet("/topics/{topicId}", async (string topicId, string? orderBy, IdeaService service) =>
        {
            try
            {
                var ideas = await service.GetIdeasByTopic(topicId);
                var data = ideas;
                
                switch (orderBy)
                {
                    case "title":
                        data = ideas.OrderBy(i => i.Title);
                        break;
                    case "voteCount":
                        data = ideas.OrderByDescending(i => i.VoteCount);
                        break;
                }
                
                return Results.Ok(new
                {
                    success = true,
                    status = 200,
                    message = "Topic ideas retrieved successfully.",
                    data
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
                        message = "An error occurred while retrieving topic ideas.",
                        error = e.Message
                    },
                    statusCode: 500
                );
            }
        });
        
        route.MapGet("/voted", async (IdeaService service) =>
        {
            try
            {
                var ideas = service.GetIdeasVotedByCurrentUser();
                return Results.Ok(new
                {
                    success = true,
                    status = 200,
                    message = "Topic ideas retrieved successfully.",
                    ideas
                });
            }
            catch (UnauthorizedAccessException e)
            {
                return Results.Json(new { success = false, status = 401, message = e.Message }, statusCode: 401);
            }
            catch (Exception e)
            {
                return Results.Json(
                    new
                    {
                        success = false,
                        status = 500,
                        message = "An error occurred while retrieving topic ideas.",
                        error = e.Message
                    },
                    statusCode: 500
                );
            }
        });

        // CREATE - Create new idea
        route.MapPost("/", async (IdeaDto dto, IdeaService service) =>
        {
            try
            {
                var idea = await service.CreateIdea(dto);
                return Results.Created($"/ideas/{idea.Id}", new
                {
                    success = true,
                    status = 201,
                    message = "Idea created successfully.",
                    data = idea
                });
            }
            catch (ArgumentException e)
            {
                return Results.BadRequest(new { success = false, status = 400, message = e.Message });
            }
            catch (KeyNotFoundException e)
            {
                return Results.NotFound(new { success = false, status = 404, message = e.Message });
            }
            catch (UnauthorizedAccessException e)
            {
                return Results.Json(new { success = false, status = 401, message = e.Message }, statusCode: 401);
            }
            catch (Exception e)
            {
                return Results.Json(new { success = false, status = 500, message = "An error occurred while creating the idea.", error = e.Message }, statusCode: 500);
            }
        });
        
        route.MapPut("/{id}", async (string id, UpdateIdeaDto dto, IdeaService service) =>
        {
            try
            {
                var idea = await service.UpdateIdea(id, dto);
                return Results.Ok(new
                {
                    success = true,
                    status = 200,
                    message = "Idea updated successfully.",
                    data = idea
                });
            }
            catch (ArgumentException e)
            {
                return Results.BadRequest(new { success = false, status = 400, message = e.Message });
            }
            catch (KeyNotFoundException e)
            {
                return Results.NotFound(new { success = false, status = 404, message = e.Message });
            }
            catch (UnauthorizedAccessException e)
            {
                return Results.Json(new { success = false, status = 401, message = e.Message }, statusCode: 401);
            }
            catch (Exception e)
            {
                return Results.Json(new { success = false, status = 500, message = "An error occurred.", error = e.Message }, statusCode: 500);
            }
        });

        // DELETE - Delete an idea
        route.MapDelete("/{id}", async (string id, IdeaService service) =>
        {
            try
            {
                var result = await service.DeleteIdea(id);
                if (!result)
                {
                    return Results.NotFound(new { success = false, status = 404, message = "Idea not found." });
                }
                return Results.Ok(new { success = true, status = 200, message = "Idea deleted successfully." });
            }
            catch (ArgumentException e)
            {
                return Results.BadRequest(new { success = false, status = 400, message = e.Message });
            }
            catch (KeyNotFoundException e)
            {
                 return Results.NotFound(new { success = false, status = 404, message = e.Message });
            }
            catch (UnauthorizedAccessException e)
            {
                return Results.Json(new { success = false, status = 401, message = e.Message }, statusCode: 401);
            }
            catch (Exception e)
            {
                return Results.Json(new { success = false, status = 500, message = "An error occurred.", error = e.Message }, statusCode: 500);
            }
        });
        
        route.MapPatch("/{id}/approve", async (string id, IdeaService service) =>
        {
            try
            {
                var idea = await service.ApproveIdea(id);
                return Results.Ok(new
                {
                    success = true,
                    status = 200,
                    message = "Idea approved successfully.",
                    data = idea
                });
            }
            catch (ArgumentException e)
            {
                return Results.BadRequest(new { success = false, status = 400, message = e.Message });
            }
            catch (KeyNotFoundException e)
            {
                return Results.NotFound(new { success = false, status = 404, message = e.Message });
            }
            catch (Exception e)
            {
                return Results.Json(new { success = false, status = 500, message = "An error occurred.", error = e.Message }, statusCode: 500);
            }
        }).RequireAuthorization("Admin");

        route.MapPatch("/{id}/reject", async (string id, IdeaService service) =>
        {
            try
            {
                var idea = await service.RejectIdea(id);
                return Results.Ok(new
                {
                    success = true,
                    status = 200,
                    message = "Idea rejected successfully.",
                    data = idea
                });
            }
            catch (ArgumentException e)
            {
                return Results.BadRequest(new { success = false, status = 400, message = e.Message });
            }
            catch (KeyNotFoundException e)
            {
                return Results.NotFound(new { success = false, status = 404, message = e.Message });
            }
            catch (Exception e)
            {
                return Results.Json(new { success = false, status = 500, message = "An error occurred.", error = e.Message }, statusCode: 500);
            }
        }).RequireAuthorization("Admin");
    }
}