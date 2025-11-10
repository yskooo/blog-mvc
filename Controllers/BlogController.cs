using Microsoft.AspNetCore.Mvc;
using BlogMvc.Models;
using System.Collections.Generic;
using System.Linq;

namespace BlogMvc.Controllers
{
    public class BlogController : Controller
    {
        // Mock data
        private static readonly List<Post> Posts = new()
        {
            new Post { Id = 1, Title = "First Post", Author = "Alice", Content = "This is the first sample post." },
            new Post { Id = 2, Title = "Second Post", Author = "Bob", Content = "Here is some more content for the second post." },
            new Post { Id = 3, Title = "Third Post", Author = "Carol", Content = "Yet another interesting post." }
        };

        // GET: /Blog
        public IActionResult Index()
        {
            return View(Posts);
        }

        // GET: /Blog/Details/{id}
        public IActionResult Details(int id)
        {
            var post = Posts.FirstOrDefault(p => p.Id == id);
            if (post == null)
            {
                return NotFound();
            }
            return View(post);
        }
    }
}
