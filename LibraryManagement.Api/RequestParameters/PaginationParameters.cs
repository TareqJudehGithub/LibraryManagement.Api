using System;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Api.RequestParameters;

public class PaginationParameters
{
  private const int MinimalPageNumber = 1;
  private const int DefaultPageNumber = 1;
  private const int DefaultPageSize = 3;
  private const int MinimalPageSize = 1;
  private const int MaximalPageSize = 10;

  private int _pageNumber = DefaultPageNumber;
  private int _pageSize = DefaultPageSize;
  [FromQuery(Name = "PageNumber")]
  public int PageNumber
  {
    get
    {
      return _pageNumber;
    }
    set
    {
      if (value < MinimalPageNumber)
      {
        _pageNumber = DefaultPageNumber;
      }
      else
      {
        _pageNumber = value;
      }
    }
  }
  [FromQuery(Name = "PageSize")]
  public int PageSize
  {
    get
    {
      return _pageSize;
    }
    set
    {
      if (value < MinimalPageSize)
      {
        _pageSize = DefaultPageSize;
      }
      else if (value > MaximalPageSize)
      {
        _pageSize = MaximalPageSize;
      }
      else
      {
        _pageSize = value;
      }
    }
  }
}
