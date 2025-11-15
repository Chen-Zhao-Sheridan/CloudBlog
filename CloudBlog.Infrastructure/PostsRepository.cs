using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CloudBlog.Infrastructure
{
    public class PostsRepository
    {
        private readonly CloudBlogDbContext _context;
        public PostsRepository(CloudBlogDbContext context)
        {
            _context = context;
        }
    }
}
