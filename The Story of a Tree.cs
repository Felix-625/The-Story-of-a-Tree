using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Text;
using System;

class Result
{

    /*
     * Complete the 'storyOfATree' function below.
     *
     * The function is expected to return a STRING.
     * The function accepts following parameters:
     *  1. INTEGER n
     *  2. 2D_INTEGER_ARRAY edges
     *  3. INTEGER k
     *  4. 2D_INTEGER_ARRAY guesses
     */

    public static string storyOfATree(int n, List<List<int>> edges, int k, List<List<int>> guesses)
    {
        // Build the tree
    List<int>[] tree = new List<int>[n + 1];
    for (int i = 1; i <= n; i++)
    {
        tree[i] = new List<int>();
    }
    
    foreach (var edge in edges)
    {
        int u = edge[0];
        int v = edge[1];
        tree[u].Add(v);
        tree[v].Add(u);
    }
    
    // Build guess set for quick lookup
    HashSet<(int, int)> guessSet = new HashSet<(int, int)>();
    foreach (var guess in guesses)
    {
        int u = guess[0];
        int v = guess[1];
        guessSet.Add((u, v));
    }
    
    // First DFS to calculate correct guesses when root is 1
    int[] correctGuesses = new int[n + 1];
    bool[] visited = new bool[n + 1];
    
    DFS1(1, -1, tree, guessSet, correctGuesses, visited);
    
    // Second DFS to calculate correct guesses for all roots using re-rooting technique
    int[] correctForAllRoots = new int[n + 1];
    correctForAllRoots[1] = correctGuesses[1];
    
    DFS2(1, -1, tree, guessSet, correctGuesses, correctForAllRoots);
    
    // Count how many roots satisfy the condition
    int validRoots = 0;
    for (int i = 1; i <= n; i++)
    {
        if (correctForAllRoots[i] >= k)
        {
            validRoots++;
        }
    }
    
    // Calculate probability as fraction
    if (validRoots == 0)
    {
        return "0/1";
    }
    else if (validRoots == n)
    {
        return "1/1";
    }
    else
    {
        int gcd = GCD(validRoots, n);
        return $"{validRoots / gcd}/{n / gcd}";
    }
}

private static void DFS1(int node, int parent, List<int>[] tree, HashSet<(int, int)> guessSet, int[] correctGuesses, bool[] visited)
{
    visited[node] = true;
    correctGuesses[node] = 0;
    
    foreach (int child in tree[node])
    {
        if (child == parent) continue;
        
        // If (parent, child) is in guesses, it would be correct
        if (guessSet.Contains((node, child)))
        {
            correctGuesses[node]++;
        }
        
        DFS1(child, node, tree, guessSet, correctGuesses, visited);
        correctGuesses[node] += correctGuesses[child];
    }
}

private static void DFS2(int node, int parent, List<int>[] tree, HashSet<(int, int)> guessSet, int[] correctGuesses, int[] correctForAllRoots)
{
    foreach (int child in tree[node])
    {
        if (child == parent) continue;
        
        // When moving root from node to child:
        // - Guesses that become incorrect: (node, child) if it was a guess
        // - Guesses that become correct: (child, node) if it was a guess
        correctForAllRoots[child] = correctForAllRoots[node];
        
        if (guessSet.Contains((node, child)))
        {
            correctForAllRoots[child]--;
        }
        if (guessSet.Contains((child, node)))
        {
            correctForAllRoots[child]++;
        }
        
        DFS2(child, node, tree, guessSet, correctGuesses, correctForAllRoots);
    }
}

private static int GCD(int a, int b)
{
    while (b != 0)
    {
        int temp = b;
        b = a % b;
        a = temp;
    }
    return a;
    

    }

}

class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        int q = Convert.ToInt32(Console.ReadLine().Trim());

        for (int qItr = 0; qItr < q; qItr++)
        {
            int n = Convert.ToInt32(Console.ReadLine().Trim());

            List<List<int>> edges = new List<List<int>>();

            for (int i = 0; i < n - 1; i++)
            {
                edges.Add(Console.ReadLine().TrimEnd().Split(' ').ToList().Select(edgesTemp => Convert.ToInt32(edgesTemp)).ToList());
            }

            string[] firstMultipleInput = Console.ReadLine().TrimEnd().Split(' ');

            int g = Convert.ToInt32(firstMultipleInput[0]);

            int k = Convert.ToInt32(firstMultipleInput[1]);

            List<List<int>> guesses = new List<List<int>>();

            for (int i = 0; i < q; i++)
            {
                guesses.Add(Console.ReadLine().TrimEnd().Split(' ').ToList().Select(guessesTemp => Convert.ToInt32(guessesTemp)).ToList());
            }

            string result = Result.storyOfATree(n, edges, k, guesses);

            textWriter.WriteLine(result);
        }

        textWriter.Flush();
        textWriter.Close();
    }
}
