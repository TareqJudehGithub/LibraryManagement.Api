using System;

namespace LibraryManagement.Api.Entities;

public class Order
{
  public int Id { get; set; }
  public required string Name { get; set; }
  public int Total { get; set; }
}
