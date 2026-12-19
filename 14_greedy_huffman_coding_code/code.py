import heapq
from collections import Counter
from itertools import count    

class HeapNode:
    def __init__(self, data, freq, left=None, right=None):
        self.data = data
        self.freq = freq
        self.left = left
        self.right = right

class Huffman: 
    def __init__(self, message):
        self.codes = {}
        if not message:
            return
        
        freq_map = Counter(message)

        counter = count()
        min_heap = []
        for char, freq in freq_map.items():
            heapq.heappush(min_heap, (freq, next(counter), HeapNode(char, freq)))

        while len(min_heap) > 1:
            _, _, left = heapq.heappop(min_heap)
            _, _, right = heapq.heappop(min_heap)

            new_freq = left.freq + right.freq
            top = HeapNode(None, new_freq, left, right)
            heapq.heappush(min_heap, (new_freq, next(counter), top))

        root = min_heap[0][2]
        self._generate_codes(root, "")

    def _generate_codes(self, node, code):
        if node is None:
            return

        if node.left is None and node.right is None:
            self.codes[node.data] = code if code else "0"
            return

        self._generate_codes(node.left, code + "0")
        self._generate_codes(node.right, code + "1")

    def print_codes(self):
        for char, code in self.codes.items():
            print(f"{char} : {code}")

if __name__ == "__main__":
    huffman = Huffman("internet")
    huffman.print_codes()