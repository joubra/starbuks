using System;
using System.Security.Principal;

namespace starbucks.Domain;

public class BaseEnity
{
    public Guid Id { get; set; } = Guid.NewGuid();
}
