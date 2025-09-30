using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobPortal.Application.DTOs.Dashboard
{
    public class DashboardDto
    {
        public List<DashboardModuleDto> Modules { get; set; } = new List<DashboardModuleDto>();
    }
}
