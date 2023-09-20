using EFCoreClassAugust2023.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreClassAugust2023.Services.Students
{
    internal interface IStudentService : ICrudService<Student, int>
    {
        Student GetByName(string name);
    }
}
