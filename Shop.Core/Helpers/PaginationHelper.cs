using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Core.Helpers
{
  static class PaginationHelper
    {

        public static (int page, int pageSize) Verify(int page, int pageSize)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 50);
            return (page, pageSize);
        }
    }
}
