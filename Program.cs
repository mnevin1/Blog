﻿using Microsoft.EntityFrameworkCore;

Console.WriteLine("Starting Blog Application...");

var db = new DataContext();
db.Database.EnsureCreated();

while (true)
{
    Console.WriteLine("\n--- Blog Application ---");
    Console.WriteLine("1. Display all blogs");
    Console.WriteLine("2. Add Blog");
    Console.WriteLine("3. Create Post");
    Console.WriteLine("4. Display Posts");
    Console.WriteLine("Enter q to quit");
    Console.Write("Select an option: ");

    string? choice = Console.ReadLine();

    if (choice == "1")
    {
        DisplayAllBlogs(db);
    }
    else if (choice == "2")
    {
        AddBlog(db);
    }
    else if (choice == "3")
    {
        CreatePost(db);
    }
    else if (choice == "4")
    {
        DisplayPosts(db);
    }
    else if (choice == "q" || choice == "Q")
    {
        Console.WriteLine("Goodbye!");
        break;
    }
    else
    {
        Console.WriteLine("Invalid option. Please try again.");
    }
}

static void DisplayAllBlogs(DataContext db)
{
    var blogs = db.Blogs.ToList();
    
    if (blogs.Count > 0)
    {
        Console.WriteLine("\nAll blogs in the database:");
        foreach (var blog in blogs)
        {
            Console.WriteLine($"ID: {blog.BlogId}, Name: {blog.Name}");
        }
    }
    else
    {
        Console.WriteLine("No blogs found.");
    }
}

static void AddBlog(DataContext db)
{
    Console.Write("Enter a name for a new Blog: ");
    string? name = Console.ReadLine();
    
    if (string.IsNullOrEmpty(name))
    {
        Console.WriteLine("Blog name cannot be empty.");
        return;
    }

    var blog = new Blog { Name = name };
    db.Blogs.Add(blog);
    db.SaveChanges();
    Console.WriteLine($"Blog '{name}' added successfully!");
}

static void CreatePost(DataContext db)
{
    var blogs = db.Blogs.ToList();
    
    if (blogs.Count == 0)
    {
        Console.WriteLine("No blogs available. Please create a blog first.");
        return;
    }
    
    Console.WriteLine("\nAvailable blogs:");
    foreach (var blog in blogs)
    {
        Console.WriteLine($"{blog.BlogId}. {blog.Name}");
    }
    
    Console.Write("Enter the Blog ID: ");
    string? input = Console.ReadLine();
    
    if (!int.TryParse(input, out int blogId))
    {
        Console.WriteLine("Please enter a valid number.");
        return;
    }
    
    Blog? selectedBlog = null;
    foreach (var blog in blogs)
    {
        if (blog.BlogId == blogId)
        {
            selectedBlog = blog;
            break;
        }
    }
    
    if (selectedBlog == null)
    {
        Console.WriteLine("Blog not found.");
        return;
    }
    
    Console.Write("Enter post title: ");
    string? title = Console.ReadLine();
    
    Console.Write("Enter post content: ");
    string? content = Console.ReadLine();
    
    if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(content))
    {
        Console.WriteLine("Title and content cannot be empty.");
        return;
    }
    
    var post = new Post
    {
        Title = title,
        Content = content,
        BlogId = blogId
    };
    
    db.Posts.Add(post);
    db.SaveChanges();
    Console.WriteLine($"Post '{title}' added to '{selectedBlog.Name}' successfully!");
}

static void DisplayPosts(DataContext db)
{
    var blogs = db.Blogs.ToList();
    
    if (blogs.Count == 0)
    {
        Console.WriteLine("No blogs available.");
        return;
    }
    
    Console.WriteLine("\nAvailable blogs:");
    foreach (var blog in blogs)
    {
        Console.WriteLine($"{blog.BlogId}. {blog.Name}");
    }
    
    Console.Write("Enter the Blog ID: ");
    string? input = Console.ReadLine();
    
    if (!int.TryParse(input, out int blogId))
    {
        Console.WriteLine("Please enter a valid number.");
        return;
    }
    
    Blog? selectedBlog = null;
    foreach (var blog in blogs)
    {
        if (blog.BlogId == blogId)
        {
            selectedBlog = blog;
            break;
        }
    }
    
    if (selectedBlog == null)
    {
        Console.WriteLine("Blog not found.");
        return;
    }


    var posts = new List<Post>();
    var allPosts = db.Posts.ToList();
    
    foreach (var post in allPosts)
    {
        if (post.BlogId == blogId)
        {
            posts.Add(post);
        }
    }
    
    Console.WriteLine($"\nPosts for Blog: {selectedBlog.Name}");
    Console.WriteLine($"Number of Posts: {posts.Count}");
    
    if (posts.Count > 0)
    {
        Console.WriteLine();
        foreach (var post in posts)
        {
            Console.WriteLine($"Title: {post.Title}");
            Console.WriteLine($"Content: {post.Content}");
            Console.WriteLine("-------------------");
        }
    }
    else
    {
        Console.WriteLine("No posts found for this blog.");
    }
}