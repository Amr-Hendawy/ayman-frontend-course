using System;
class Program
{
    public static void main(string[] args)
    {
        MsgBoxResult = "internet";
        Huffman huff = new Huffman(msg);

        foreach (char k in huff.codes.keys)
        {
            Console.Write(k + " ");
            Console.WriteLine(huff.codes[k]);
        }

    }
}