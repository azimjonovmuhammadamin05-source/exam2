// namespace MyProject
// {
//     class Program
//     {
//         static void Main()
//         {
//             Math math = new Math(0, 0, 0, 0, 0);

//             Console.WriteLine(math.Abs(-5));
//             Console.WriteLine(math.Abs(-3.5));
//             Console.WriteLine(math.Abs(-10));

//             Console.WriteLine(math.Pow(2, 3));
//             Console.WriteLine(math.Sqrt(16));

//             Console.WriteLine(math.Max(10, 20));
//             Console.WriteLine(math.Min(10, 20));

//             Console.WriteLine(Math.PI);
//             Console.WriteLine(Math.E);
//         }
//     }
// }


// Task8
using System;
using System.Collections.Generic;

namespace MyProject
{
    class MyProgram
    {
        static void Main()
        {
            List<Post> posts = new List<Post>();

            posts.Add(new Post { Title = "Post 1", Description = "First description" });
            posts.Add(new Post { Title = "Post 2", Description = "Second description" });
            posts.Add(new Post { Title = "Post 3", Description = "Third description" });
            posts.Add(new Post { Title = "Post 4", Description = "Fourth description" });
            posts.Add(new Post { Title = "Post 5", Description = "Fifth description" });

            posts[0].Publish();
            posts[1].Like();
            posts[2].Like();
            posts[3].Comment("Great post!");

            posts[1].Publish();
            posts[1].Like();
            posts[1].Comment("Interesting post");

            foreach (var post in posts)
            {
                Console.WriteLine($"{post.Title} – {post.Description} – Likes: {post.LikeCount}");
            }
        }
    }
}

