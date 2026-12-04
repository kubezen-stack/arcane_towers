using System;

public enum Team { Player, Enemy }

[Flags]
public enum TargetType
{
    None     = 0,
    Ground   = 1,
    Air      = 2,
    Building = 4
}