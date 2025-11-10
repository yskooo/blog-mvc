# Blog MVC — Simple Blog Post Application

This minimal ASP.NET Core MVC project implements a simple blog with a `Post` model, a `BlogController`, and two views: `Index` and `Details`.

This README contains:
- Quick run instructions for Windows (Command Prompt)
- Where to find the important files
- How the project practices SOLID principles (explanations & examples)
- A small refactor recipe (code snippets) to better follow SOLID in practice

---

## Quick run (Windows cmd)

1. Open Command Prompt and change to the project directory:

```cmd
cd C:\Users\User\Downloads\blog-mvc
```

2. Restore NuGet packages and build:

```cmd
dotnet restore "C:\Users\User\Downloads\blog-mvc\blog-mvc.csproj"
dotnet build "C:\Users\User\Downloads\blog-mvc\blog-mvc.csproj"
```

3. Run the app (binds to http://localhost:5000 in the example):

```cmd
dotnet run --project "C:\Users\User\Downloads\blog-mvc\blog-mvc.csproj" --urls "http://localhost:5000"
```

4. Open a browser to test routes:

- http://localhost:5000/Blog  — Index (list of posts)
- http://localhost:5000/Blog/Details/1  — Details (post with Id = 1)

If `dotnet run` fails with a message about installing .NET, install the appropriate SDK (the project currently targets `net7.0`) or change `TargetFramework` in `blog-mvc.csproj` to match an installed SDK.

---

## Important files

- `Program.cs` — configures MVC and routing
- `Models/Post.cs` — `Post` model (Id, Title, Content, Author)
- `Controllers/BlogController.cs` — `Index` and `Details` actions using a mock list
- `Views/Blog/Index.cshtml` — list view, links to Details
- `Views/Blog/Details.cshtml` — single post view

---

## How this project maps to SOLID

Below is a short, practical explanation of how each SOLID principle is applied or can be applied to this codebase.

S — Single Responsibility Principle (SRP)
- The `Post` class (in `Models/Post.cs`) is a pure data model: it only holds post data (Id, Title, Content, Author). This keeps data and logic separated.
- The `BlogController`'s responsibility is handling HTTP requests for blog pages and returning views. It doesn't mix rendering and storage concerns (storage is currently an in-controller mock list). To improve SRP further, move data retrieval to a repository/service.

O — Open/Closed Principle (OCP)
- `BlogController` is open to extension (you can add new actions or accept injected services) but closed for modification if you use abstractions (e.g., an `IPostRepository` interface). See the refactor recipe below for a non-breaking extension approach.

L — Liskov Substitution Principle (LSP)
- The controller returns `IActionResult` for actions; any action result implementing `IActionResult` (e.g., `ViewResult`, `NotFoundResult`) can be returned without breaking callers. If we introduce repository implementations, ensure substitutable behavior (all repositories return valid posts or null for missing ids).

I — Interface Segregation Principle (ISP)
- Right now there are no service interfaces. Introducing small focused interfaces (e.g., `IPostRepository` with only methods the controller needs) avoids forcing classes to implement unrelated members.

D — Dependency Inversion Principle (DIP)
- Currently the controller uses a static mock list (concrete). To follow DIP, depend on an abstraction (interface) and inject it into the controller through the constructor (use `AddScoped`/`AddSingleton` in `Program.cs`). That removes the controller's dependency on concrete data sources.

---

## Suggested minimal refactor to better follow SOLID (recipes)

Below are small steps you can apply to move to a cleaner SOLID-compliant design. These are low-risk and straightforward.

1) Add an interface for the repository

Create `Interfaces/IPostRepository.cs`:

```csharp
namespace BlogMvc.Interfaces
{
    public interface IPostRepository
    {
        IEnumerable<BlogMvc.Models.Post> GetAll();
        BlogMvc.Models.Post? GetById(int id);
    }
}
```

2) Add a concrete in-memory repository

Create `Data/InMemoryPostRepository.cs`:

```csharp
using BlogMvc.Interfaces;
using BlogMvc.Models;
using System.Collections.Generic;
using System.Linq;

namespace BlogMvc.Data
{
    public class InMemoryPostRepository : IPostRepository
    {
        private readonly List<Post> _posts = new()
        {
            new Post { Id = 1, Title = "First Post", Author = "Alice", Content = "This is the first sample post." },
            new Post { Id = 2, Title = "Second Post", Author = "Bob", Content = "Here is some more content for the second post." }
        };

        public IEnumerable<Post> GetAll() => _posts;

        public Post? GetById(int id) => _posts.FirstOrDefault(p => p.Id == id);
    }
}
```

3) Inject the repository into `BlogController`

Modify `BlogController` to accept `IPostRepository` in the constructor and use it in `Index` and `Details`.

```csharp
public class BlogController : Controller
{
    private readonly IPostRepository _repo;

    public BlogController(IPostRepository repo)
    {
        _repo = repo;
    }

    public IActionResult Index() => View(_repo.GetAll());

    public IActionResult Details(int id)
    {
        var post = _repo.GetById(id);
        if (post == null) return NotFound();
        return View(post);
    }
}
```

4) Register the repository in `Program.cs`

```csharp
builder.Services.AddScoped<BlogMvc.Interfaces.IPostRepository, BlogMvc.Data.InMemoryPostRepository>();
```

This refactor demonstrates SRP (repository handles data), DIP (controller depends on abstraction), and ISP/OCP (small focused interface, implementation can be swapped without modifying the controller).

---

## Deliverable screenshots checklist

When you run the app locally, capture the following screenshots for your assignment submission:

1. Index page showing the list of posts — open `http://localhost:5000/Blog`.
2. Details page for a single post — open `http://localhost:5000/Blog/Details/1`.
3. `Controllers/BlogController.cs` open in your editor.
4. `Models/Post.cs` open in your editor.
5. `Program.cs` open in your editor showing routing configuration.

---

If you'd like, I can apply the refactor above now (create the interface and repository, modify the controller and `Program.cs`) and run the build attempt here. If so, tell me which .NET SDK is installed locally (run `dotnet --info`) or I can update the project to `net6.0` if you'd prefer that target.

---

Thank you — if you want I can also add a tiny unit test for the repository and a short `README` section showing how to add screenshots to a ZIP for submission.
