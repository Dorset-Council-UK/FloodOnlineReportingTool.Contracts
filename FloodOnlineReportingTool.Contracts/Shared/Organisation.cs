using System;
using System.Collections.Generic;
using System.Text;

namespace FloodOnlineReportingTool.Contracts.Shared;

[Flags]
public enum Organisation
{
    EnvironmentAgency = 1 << 0,
    DorsetCouncil = 1 << 1,
    BournemouthPooleAndChristchurchCouncil = 1 << 2,
    GloucestershireCountyCouncil = 1 << 3,
    SouthGloucestershireCouncil = 1 << 4
}
