using System.Collections;
using System;
using System.Collections.Generic;

// ========================
// 1. Heap Node Class
// ========================

public class HeapNode
{
    public char data;
    public int freq;
    public HeapNode left;
    public HeapNode right;

    public HeapNode(char data, int freq)
    {
        this.data = data;
        this.freq = freq;
        this.left = this.right = null;
    }
}

// ========================
// 2. Huffman Class
// ========================
public class Huffman
{
    private readonly char internalChar = (char)0;
    // Min Heap
    private PriorityQueue<HeapNode, int> minHeap =
    new PriorityQueue<HeapNode, int>();

    public Hashtable codes = new Hashtable();

    // ========================
    // 3. Constructor
    // ========================

    public Huffman(string message)
    {
        if (string.IsNullOrEmpty(message))
        {
            return;
        }
        // step 1 : calculate chararcter frequencies
        Hashtable freqHash = new Hashtable();
        for (int i = 0; i < message.Length; i++)
        {
            char currentChar = message[i];
            if (freqHash[currentChar] == null)
            {
                freqHash[currentChar] = 1;
            }
            else
            {
                freqHash[currentChar] = (int)freqHash[currentChar] + 1;
            }
        }

        // step 2 : convert Hashtable to Min Heap
        foreach (char key in freqHash.Keys)
        {
            HeapNode newNode = new HeapNode(key, (int)freqHash[key]);
            minHeap.Enqueue(newNode, newNode.freq);
        }
        // step 3: Build Huffman Tree
        while (minHeap.Count > 1)
        {
            // Get Two Smallest nodes
            HeapNode left = minHeap.Dequeue();
            HeapNode right = minHeap.Dequeue();
            // Calculate their combined frequency
            int newFreq = left.freq + right.freq;

            // Create a new internal node
            HeapNode top = new HeapNode(internalChar, newFreq);
            // connect the two nodes
            top.left = left;
            top.right = right;
            //Insert the new node into Min Heap
            minHeap.Enqueue(top, newFreq);
        }

        // Step 4 : Generate Huffman Code
        generateCodes(minHeap.Peek(), "");
    }
    private void generateCodes(HeapNode node, string str)
    {
        if (node == null)
        {
            return;
        }
        // Leaf Node: Store Character and its Code
        if (node.left == null && node.right == null)
        {
            codes[node.data] = str == "" ? "0" : str;
            return;
        }
        // left Branch = 0
        generateCodes(node.left, str + "0");
        //Right Branch  = 1
        generateCodes(node.right, str + "1");
    }
    // ========================
    // 4. print Huffman Codes
    // ========================

    public void PrintCodes()
    {
        foreach (DictionaryEntry entry in codes)
        {
            Console.WriteLine($"{entry.Key} : {entry.Value}");
        }
    }
}
class Program
{
    public static void Main(string[] args)
    {
        string message = "internet";

        Huffman huffman = new Huffman(message);
        huffman.PrintCodes();
        // foreach (char k in huff.codes.keys)
        // {
        //     Console.Write(k + " ");
        //     Console.WriteLine(huff.codes[k]);
        // }



    }
}