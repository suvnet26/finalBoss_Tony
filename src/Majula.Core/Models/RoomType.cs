using System;

namespace Majula.Core.Models;

public class RoomType
{
    public int Id { get; private set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int Beds { get; set; }
}
