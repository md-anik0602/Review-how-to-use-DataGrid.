using System;
using System.Collections.Generic;

namespace p3_ProgramReview2.Models;

public partial class Book
{
    public string BookCode { get; set; } = null!;

    public string? BookName { get; set; }

    public int? BookPrice { get; set; }
}
