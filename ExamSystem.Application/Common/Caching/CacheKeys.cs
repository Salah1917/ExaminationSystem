using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem.Application.Common.Caching
{
    public static class CacheKeys
    {
        public const string DiplomasAll = "diplomas:all";
        public static string DiplomaById(Guid id) => $"diplomas:{id}";
    }
}
