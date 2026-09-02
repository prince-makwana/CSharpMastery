using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace CSharpMastery.Collections_Stacks_Queues
{
    /// <summary>
    /// Project 17: Collections - Stacks & Queues
    /// 
    /// Demonstrates Stack<T> and Queue<T> with:
    /// - Basic operations (Push/Pop, Enqueue/Dequeue)
    /// - LIFO vs FIFO behavior
    /// - Real-world applications (undo/redo, BFS, parsing)
    /// - Competitive programming patterns
    /// 
    /// Run in Main(): Uncomment methods to test (one at a time)
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Project 17: Collections - Stacks & Queues ===\n");

            // Uncomment to run individual demonstrations:
            // RunStackBasicsDemo();
            // RunQueueBasicsDemo();
            // RunParenthesesMatchingDemo();
            // RunUndoRedoDemo();
            // RunPostfixEvaluationDemo();
            // RunBFSDemo();
            // RunPrintQueueDemo();
            // RunStackVsQueuePerformanceDemo();
            // RunNextGreaterElementDemo();
            // RunBalancedStringDemo();

            Console.WriteLine("\n✓ All demonstrations available (see Main() to uncomment)");
        }

        /// <summary>
        /// Demonstrates Stack<T> basic operations
        /// </summary>
        static void RunStackBasicsDemo()
        {
            Console.WriteLine("--- Stack<T> Basics (LIFO) ---\n");

            var stack = new Stack<int>();

            // Push
            Console.WriteLine("--- Push: Add elements to stack ---");
            stack.Push(10);
            stack.Push(20);
            stack.Push(30);
            Console.WriteLine($"After Push(10), Push(20), Push(30): Count = {stack.Count}");

            // Peek
            Console.WriteLine("\n--- Peek: View top (O(1), no removal) ---");
            int top = stack.Peek();
            Console.WriteLine($"Peek(): {top}");
            Console.WriteLine($"Count still {stack.Count} (Peek doesn't remove)");

            // Pop
            Console.WriteLine("\n--- Pop: Remove from top (LIFO, O(1)) ---");
            int popped1 = stack.Pop();
            Console.WriteLine($"Pop(): {popped1}");

            int popped2 = stack.Pop();
            Console.WriteLine($"Pop(): {popped2}");
            Console.WriteLine($"Remaining: Count = {stack.Count}");

            // Iteration (top to bottom)
            Console.WriteLine("\n--- Iteration (top to bottom) ---");
            Console.Write("Stack contents: ");
            foreach (var value in stack)
                Console.Write($"{value} ");
            Console.WriteLine();
        }

        /// <summary>
        /// Demonstrates Queue<T> basic operations
        /// </summary>
        static void RunQueueBasicsDemo()
        {
            Console.WriteLine("--- Queue<T> Basics (FIFO) ---\n");

            var queue = new Queue<int>();

            // Enqueue
            Console.WriteLine("--- Enqueue: Add to back ---");
            queue.Enqueue(10);
            queue.Enqueue(20);
            queue.Enqueue(30);
            Console.WriteLine($"After Enqueue(10), Enqueue(20), Enqueue(30): Count = {queue.Count}");

            // Peek
            Console.WriteLine("\n--- Peek: View front (O(1), no removal) ---");
            int front = queue.Peek();
            Console.WriteLine($"Peek(): {front}");
            Console.WriteLine($"Count still {queue.Count} (Peek doesn't remove)");

            // Dequeue
            Console.WriteLine("\n--- Dequeue: Remove from front (FIFO, O(1)) ---");
            int dequeued1 = queue.Dequeue();
            Console.WriteLine($"Dequeue(): {dequeued1}");

            int dequeued2 = queue.Dequeue();
            Console.WriteLine($"Dequeue(): {dequeued2}");
            Console.WriteLine($"Remaining: Count = {queue.Count}");

            // Iteration
            Console.WriteLine("\n--- Iteration (front to back) ---");
            Console.Write("Queue contents: ");
            foreach (var value in queue)
                Console.Write($"{value} ");
            Console.WriteLine();
        }

        /// <summary>
        /// Demonstrates balanced parenthesis matching using Stack
        /// </summary>
        static void RunParenthesesMatchingDemo()
        {
            Console.WriteLine("--- Balanced Parentheses Check ---\n");

            bool IsBalanced(string s)
            {
                var stack = new Stack<char>();

                foreach (char c in s)
                {
                    if (c == '(' || c == '[' || c == '{')
                    {
                        stack.Push(c);  // O(1)
                    }
                    else if (c == ')' || c == ']' || c == '}')
                    {
                        if (stack.Count == 0)
                            return false;

                        char open = stack.Pop();  // O(1)

                        if ((c == ')' && open != '(') ||
                            (c == ']' && open != '[') ||
                            (c == '}' && open != '{'))
                            return false;
                    }
                }

                return stack.Count == 0;
            }

            var testCases = new[]
            {
                "({[()]})",
                "({[}])",
                "(((",
                ")))",
                "",
                "([)]"
            };

            foreach (var test in testCases)
            {
                bool result = IsBalanced(test);
                Console.WriteLine($"IsBalanced(\"{test}\"): {result}");
            }
        }

        /// <summary>
        /// Demonstrates undo/redo functionality using two Stacks
        /// </summary>
        static void RunUndoRedoDemo()
        {
            Console.WriteLine("--- Undo/Redo Text Editor ---\n");

            var editor = new TextEditor();

            Console.WriteLine("Typing: 'Hello'");
            editor.Type("Hello");
            Console.WriteLine($"Text: \"{editor.GetText()}\"");

            Console.WriteLine("\nTyping: ' World'");
            editor.Type(" World");
            Console.WriteLine($"Text: \"{editor.GetText()}\"");

            Console.WriteLine("\nUndoing...");
            editor.Undo();
            Console.WriteLine($"Text: \"{editor.GetText()}\"");

            Console.WriteLine("\nUndoing...");
            editor.Undo();
            Console.WriteLine($"Text: \"{editor.GetText()}\"");

            Console.WriteLine("\nRedoing...");
            editor.Redo();
            Console.WriteLine($"Text: \"{editor.GetText()}\"");

            Console.WriteLine("\nTyping: '!!!' (clears redo history)");
            editor.Type("!!!");
            Console.WriteLine($"Text: \"{editor.GetText()}\"");

            Console.WriteLine("\nAttempting redo (should fail - history cleared)");
            editor.Redo();
            Console.WriteLine($"Text: \"{editor.GetText()}\"");
        }

        /// <summary>
        /// Demonstrates postfix expression evaluation using Stack
        /// </summary>
        static void RunPostfixEvaluationDemo()
        {
            Console.WriteLine("--- Postfix Expression Evaluation ---\n");

            int EvaluatePostfix(string expression)
            {
                var stack = new Stack<int>();
                var tokens = expression.Split(' ');

                foreach (string token in tokens)
                {
                    if (int.TryParse(token, out int num))
                    {
                        stack.Push(num);  // O(1)
                    }
                    else
                    {
                        int b = stack.Pop();  // O(1)
                        int a = stack.Pop();  // O(1)

                        int result = token switch
                        {
                            "+" => a + b,
                            "-" => a - b,
                            "*" => a * b,
                            "/" => a / b,
                            "^" => (int)Math.Pow(a, b),
                            _ => 0
                        };

                        stack.Push(result);  // O(1)
                    }
                }

                return stack.Pop();
            }

            var expressions = new[]
            {
                ("3 4 +", "3 + 4 = 7"),
                ("3 4 + 2 *", "(3 + 4) * 2 = 14"),
                ("3 4 + 2 * 7 /", "((3 + 4) * 2) / 7 = 2"),
                ("5 3 -", "5 - 3 = 2"),
                ("10 2 /", "10 / 2 = 5"),
                ("2 3 ^", "2 ^ 3 = 8")
            };

            foreach (var (expr, explanation) in expressions)
            {
                int result = EvaluatePostfix(expr);
                Console.WriteLine($"Result: {result}  ({explanation})");
            }
        }

        /// <summary>
        /// Demonstrates Breadth-First Search using Queue
        /// </summary>
        static void RunBFSDemo()
        {
            Console.WriteLine("--- Breadth-First Search (BFS) with Queue ---\n");

            var graph = new Graph();
            graph.AddEdge(0, 1);
            graph.AddEdge(0, 2);
            graph.AddEdge(1, 3);
            graph.AddEdge(1, 4);
            graph.AddEdge(2, 5);

            Console.WriteLine("Graph edges:");
            Console.WriteLine("0 → 1, 2");
            Console.WriteLine("1 → 3, 4");
            Console.WriteLine("2 → 5");

            Console.WriteLine("\nBFS from node 0:");
            var traversal = graph.BFS(0);
            Console.WriteLine(string.Join(" → ", traversal));

            Console.WriteLine("\nBFS from node 1:");
            traversal = graph.BFS(1);
            Console.WriteLine(string.Join(" → ", traversal));
        }

        /// <summary>
        /// Demonstrates print queue (real-world Queue application)
        /// </summary>
        static void RunPrintQueueDemo()
        {
            Console.WriteLine("--- Print Queue (FIFO Job Scheduling) ---\n");

            var printQueue = new PrintQueue();

            Console.WriteLine("Submitting print jobs...");
            printQueue.EnqueueJob(new PrintJob { Id = 1, FileName = "Report.pdf", Pages = 10 });
            printQueue.EnqueueJob(new PrintJob { Id = 2, FileName = "Letter.docx", Pages = 2 });
            printQueue.EnqueueJob(new PrintJob { Id = 3, FileName = "Newsletter.pptx", Pages = 15 });

            Console.WriteLine($"\nQueue length: {printQueue.GetQueueLength()}");

            Console.WriteLine("\nProcessing jobs...");
            for (int i = 0; i < 4; i++)
                printQueue.ProcessNext();
        }

        /// <summary>
        /// Compares Stack vs Queue performance
        /// </summary>
        static void RunStackVsQueuePerformanceDemo()
        {
            Console.WriteLine("--- Stack vs Queue Performance ---\n");

            const int itemCount = 100000;
            var stopwatch = new Stopwatch();

            // Stack Push
            stopwatch.Start();
            var stack = new Stack<int>();
            for (int i = 0; i < itemCount; i++)
                stack.Push(i);
            stopwatch.Stop();
            Console.WriteLine($"Stack.Push({itemCount}): {stopwatch.ElapsedMilliseconds}ms (O(1) amortized)");

            // Queue Enqueue
            stopwatch.Restart();
            var queue = new Queue<int>();
            for (int i = 0; i < itemCount; i++)
                queue.Enqueue(i);
            stopwatch.Stop();
            Console.WriteLine($"Queue.Enqueue({itemCount}): {stopwatch.ElapsedMilliseconds}ms (O(1) amortized)");

            // Stack Pop
            stopwatch.Restart();
            while (stack.Count > 0)
                stack.Pop();
            stopwatch.Stop();
            Console.WriteLine($"\nStack.Pop({itemCount}): {stopwatch.ElapsedMilliseconds}ms (O(1))");

            // Queue Dequeue
            stopwatch.Restart();
            while (queue.Count > 0)
                queue.Dequeue();
            stopwatch.Stop();
            Console.WriteLine($"Queue.Dequeue({itemCount}): {stopwatch.ElapsedMilliseconds}ms (O(1))");

            Console.WriteLine("\n✓ Both Stack and Queue are O(1) for core operations");
        }

        /// <summary>
        /// Demonstrates next greater element problem (competitive programming)
        /// </summary>
        static void RunNextGreaterElementDemo()
        {
            Console.WriteLine("--- Next Greater Element (Stack Application) ---\n");

            int[] NextGreaterElement(int[] arr)
            {
                int n = arr.Length;
                int[] result = new int[n];
                var stack = new Stack<int>();

                for (int i = n - 1; i >= 0; i--)
                {
                    while (stack.Count > 0 && stack.Peek() <= arr[i])
                        stack.Pop();

                    result[i] = stack.Count == 0 ? -1 : stack.Peek();
                    stack.Push(arr[i]);
                }

                return result;
            }

            int[] testArray = { 1, 5, 0, 3, 4, 5 };
            Console.WriteLine($"Array: [{string.Join(", ", testArray)}]");

            int[] result = NextGreaterElement(testArray);
            Console.WriteLine("Next Greater Element:");
            for (int i = 0; i < testArray.Length; i++)
                Console.WriteLine($"  {testArray[i]} → {(result[i] == -1 ? "none" : result[i].ToString())}");
        }

        /// <summary>
        /// Demonstrates balanced string checking with complex cases
        /// </summary>
        static void RunBalancedStringDemo()
        {
            Console.WriteLine("--- Complex Balanced String Check ---\n");

            bool IsBalancedComplex(string s)
            {
                var stack = new Stack<char>();

                foreach (char c in s)
                {
                    if (c == '(' || c == '[' || c == '{')
                        stack.Push(c);
                    else if (c == ')' || c == ']' || c == '}')
                    {
                        if (stack.Count == 0) return false;

                        char open = stack.Pop();
                        if ((c == ')' && open != '(') ||
                            (c == ']' && open != '[') ||
                            (c == '}' && open != '{'))
                            return false;
                    }
                }

                return stack.Count == 0;
            }

            var complexTests = new[]
            {
                "function test() { return [1, 2, 3]; }",
                "if (x > 0) { y = [x, (x+1)]; }",
                "map({a: [1, 2], b: (3, 4)})",
                "array[(index)",
                "{{[()]}}",
                "{[}]"
            };

            foreach (var test in complexTests)
            {
                bool result = IsBalancedComplex(test);
                Console.WriteLine($"Balanced: {result} → \"{test}\"");
            }
        }
    }

    /// <summary>
    /// Text editor with Undo/Redo capabilities using Stacks
    /// </summary>
    public class TextEditor
    {
        private Stack<string> undoStack = new();
        private Stack<string> redoStack = new();
        private string currentText = "";

        public void Type(string text)
        {
            undoStack.Push(currentText);
            currentText += text;
            redoStack.Clear();
        }

        public void Undo()
        {
            if (undoStack.Count == 0) return;
            redoStack.Push(currentText);
            currentText = undoStack.Pop();
        }

        public void Redo()
        {
            if (redoStack.Count == 0) return;
            undoStack.Push(currentText);
            currentText = redoStack.Pop();
        }

        public string GetText() => currentText;
    }

    /// <summary>
    /// Graph for BFS demonstration
    /// </summary>
    public class Graph
    {
        private Dictionary<int, List<int>> adjacencyList = new();

        public void AddEdge(int u, int v)
        {
            if (!adjacencyList.ContainsKey(u))
                adjacencyList[u] = new List<int>();
            adjacencyList[u].Add(v);
        }

        public List<int> BFS(int start)
        {
            var result = new List<int>();
            var visited = new HashSet<int>();
            var queue = new Queue<int>();

            queue.Enqueue(start);
            visited.Add(start);

            while (queue.Count > 0)
            {
                int node = queue.Dequeue();
                result.Add(node);

                if (adjacencyList.ContainsKey(node))
                {
                    foreach (int neighbor in adjacencyList[node])
                    {
                        if (!visited.Contains(neighbor))
                        {
                            visited.Add(neighbor);
                            queue.Enqueue(neighbor);
                        }
                    }
                }
            }

            return result;
        }
    }

    /// <summary>
    /// Print job representation
    /// </summary>
    public class PrintJob
    {
        public int Id { get; set; }
        public string FileName { get; set; }
        public int Pages { get; set; }
    }

    /// <summary>
    /// Print queue manager (FIFO job scheduling)
    /// </summary>
    public class PrintQueue
    {
        private Queue<PrintJob> jobs = new();

        public void EnqueueJob(PrintJob job)
        {
            jobs.Enqueue(job);
            Console.WriteLine($"  Job {job.Id} ({job.FileName}) added to queue");
        }

        public void ProcessNext()
        {
            if (jobs.TryDequeue(out var job))
            {
                Console.WriteLine($"  ▶ Printing Job {job.Id}: {job.FileName} ({job.Pages} pages)");
            }
            else
            {
                Console.WriteLine($"  (No jobs in queue)");
            }
        }

        public int GetQueueLength() => jobs.Count;
    }
}
