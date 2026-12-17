using System;
using LibraryManagement.Api.Endpoints;
using LibraryManagement.Api.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
namespace LibraryManagement.Api.Endpoints;

public static class OrdersEndpoints
{
  // in-memory storage List
  private static List<Order> _orders = [
    new Order {Id = 1, Name = "Pizza Ingredients", Total = 25},
    new Order {Id = 2, Name = "Disposable Gloves", Total = 15}
  ];

  // Route group
  public static void MapOrderEndpoints(this IEndpointRouteBuilder app)
  {
    var group = app
    .MapGroup("/api/orders")
    .WithTags("Orders");

    // Registered endpoints

    group.MapGet("/", GetAllOrders)
    .Produces(StatusCodes.Status200OK);

    group.MapGet("/{id:int}", GetOrderById)
    .ProducesProblem(StatusCodes.Status400BadRequest)
    .ProducesProblem(StatusCodes.Status404NotFound)
    .WithName("GetOrderById");

    group.MapPost("/", CreateNewOrder)
    .ProducesProblem(StatusCodes.Status400BadRequest)
    .ProducesProblem(StatusCodes.Status409Conflict);

    group.MapPut("/{id:int}", UpdateOrder)
     .ProducesProblem(StatusCodes.Status400BadRequest)
    .ProducesProblem(StatusCodes.Status404NotFound)
     .ProducesProblem(StatusCodes.Status409Conflict);

    group.MapDelete("/{id:int}", DeleteOrder)
    .Produces(StatusCodes.Status204NoContent);
  }
  // Handler methods
  private static async Task<Ok<List<Order>>> GetAllOrders()
  {
    return TypedResults.Ok(_orders);
  }
  private static async Task<Results<Ok<Order>, ProblemHttpResult>>
  GetOrderById(int id)
  {
    if (id == 0)
    {
      return TypedResults.Problem(
        title: "Invalid Request",
        detail: $"Id cannot be {id}.",
        statusCode: StatusCodes.Status400BadRequest
      );
    }
    var order = _orders.FirstOrDefault(q => q.Id == id);
    if (order == null)
    {
      return TypedResults.Problem(
       title: "Not Found",
       detail: $"Id {id} does not exist.",
       statusCode: StatusCodes.Status404NotFound
     );
    }

    return TypedResults.Ok(order);
  }

  private static async Task<Results<CreatedAtRoute<Order>, ProblemHttpResult>>
  CreateNewOrder(Order order)
  {
    if (order.Id == 0)
    {
      return TypedResults.Problem(
        title: "Invalid Request",
        detail: $"Id cannot be {order.Id}.",
        statusCode: StatusCodes.Status400BadRequest
      );
    }
    if (_orders.Any(q => q.Id == order.Id))
    {
      return TypedResults.Problem(
        title: "Order Id conflict error.",
        detail: $"Order ID {order.Id} already exists.",
        statusCode: StatusCodes.Status409Conflict
      );
    }
    if (string.IsNullOrWhiteSpace(order.Name))
    {
      return TypedResults.Problem(
       title: "Invalid Request",
       detail: $"Name cannot be empty.",
       statusCode: StatusCodes.Status400BadRequest
     );
    }
    if (_orders.Any(q => q.Name == order.Name))
    {
      return TypedResults.Problem(
        title: "Order name conflict error.",
        detail: $"Order name {order.Name} already exists.",
        statusCode: StatusCodes.Status409Conflict
      );
    }
    if (order.Total == 0)
    {
      return TypedResults.Problem(
        title: "Invalid Request",
        detail: $"Order Total should be greater than {order.Total}.",
        statusCode: StatusCodes.Status400BadRequest
      );
    }
    _orders.Add(order);

    return TypedResults.CreatedAtRoute(
      order,
      "GetOrderById",
      new { id = order.Id }
    );
  }

  private static async Task<Results<Ok<Order>, ProblemHttpResult>>
  UpdateOrder(int id, Order updatedOrder)
  {
    if (string.IsNullOrWhiteSpace(updatedOrder.Name))
    {
      return TypedResults.Problem(
        title: "Bad Request",
        detail: $"Order name cannot be empty.",
        statusCode: StatusCodes.Status400BadRequest
      );
    }
    var existingOrder = _orders
    .FirstOrDefault(q => q.Id == updatedOrder.Id);

    if (existingOrder is null)
    {
      return TypedResults.Problem(
       title: "Bad Request",
       detail: $"An order with Id: {id} does not exist.",
       statusCode: StatusCodes.Status400BadRequest
     );
    }
    if (existingOrder.Id != id)
    {
      return TypedResults.Problem(
       title: "Not Found",
       detail: $"Order with Id {id} was not found",
       statusCode: StatusCodes.Status404NotFound
     );
    }
    if (_orders.Any(q => q.Id != id && q.Name == existingOrder.Name))
    {
      return TypedResults.Problem(
       title: "Item name Conflict",
       detail: $"Order name: {updatedOrder.Name} already exists.",
       statusCode: StatusCodes.Status409Conflict
     );
    }
    if (updatedOrder.Total == 0)
    {
      return TypedResults.Problem(
       title: "Bad Request",
       detail: $"Total should be greater than {updatedOrder.Total}.",
       statusCode: StatusCodes.Status400BadRequest
     );
    }
    existingOrder.Name = updatedOrder.Name;
    existingOrder.Total = updatedOrder.Total;
    return TypedResults.Ok(updatedOrder);
  }
  private static async Task<Results<NoContent, ProblemHttpResult>> DeleteOrder(int id)
  {
    var order = _orders.FirstOrDefault(q => q.Id == id);

    if (order == null)
    {
      return TypedResults.Problem(
      title: "Not Found",
      detail: $"Order with Id {id} was not found",
      statusCode: StatusCodes.Status404NotFound
      );
    }
    _orders.Remove(order);

    return TypedResults.NoContent();
  }
}
