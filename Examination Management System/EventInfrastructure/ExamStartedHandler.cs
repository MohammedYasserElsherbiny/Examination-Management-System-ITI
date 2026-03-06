using System;
using System.Collections.Generic;
using System.Text;

namespace Examination_Management_System.EventInfrastructure
{
    internal delegate void ExamStartedHandler(object sender, ExamEventArgs e);
}
