using System;

namespace DIPLOM.Models;

public class Pvz
{
    public int Id { get; set; }
    public string Address { get; set; }
    public string WorkingHours { get; set; }
    public bool IsActive { get; set; } = true;
}