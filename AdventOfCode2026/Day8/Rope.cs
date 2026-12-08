using System.Collections;

namespace Day8
{
    /// <summary>
    ///  A Rope of T https://en.wikipedia.org/wiki/Rope_(data_structure)
    ///     Supports the following edits:
    ///     - Concat: Add left and right ropes together
    ///     - Slice: Select a subection of a rope
    ///     - Reverse: Reverse the order of a rope.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class Node<T> : IEnumerable<T>
    {
        public abstract long Length { get; }

        public abstract T this[long index] { get; }

        public Node<T> Concat(Node<T> right) => new ConcatNode<T>(this, right);
        public Node<T> Slice(long start, long count) => new SliceNode<T>(this, start, count);
        public Node<T> Reverse() => new ReverseNode<T>(this);

        public IEnumerator<T> GetEnumerator()
        {
            for (var i = 0; i < Length; i++)
            {
                yield return this[i];
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    public class Rope<T>(ReadOnlyMemory<T> data) : Node<T>
    {

        public ReadOnlyMemory<T> Data { get; } = data;

        public override long Length { get; } = data.Length;

        public override T this[long index]
        {
            get
            {
                if (index > int.MaxValue)
                {
                    throw new ArgumentOutOfRangeException(nameof(index), "index must be less than int.MaxValue");
                }
                return Data.Span[(int)index];
            }
        }
    }

    public class ConcatNode<T>(Node<T> left, Node<T> right) : Node<T>
    {
        public Node<T> Left { get; } = left;
        public Node<T> Right { get; } = right;

        public override long Length { get; } = left.Length + right.Length;

        public override T this[long index]
        {
            get
            {
                // Walk down the tree until we find a node that isn't a concat node and return
                // First version concatenated left and right enumerators and stackoverflowed :(
                Node<T> current = this;
                while (current is ConcatNode<T> concat)
                {
                    if (index < concat.Left.Length)
                    {
                        current = concat.Left;
                    }
                    else
                    {
                        index -= concat.Left.Length;
                        current = concat.Right;
                    }
                }
                return current[index];
            }
        }
    }

    public class SliceNode<T>(Node<T> node, long start, long count) : Node<T>
    {
        public Node<T> Node { get; } = node;
        public long Start { get; } = start;

        public override long Length { get; } = count;

        public override T this[long index]
        {
            get
            {
                return Node[Start + index];
            }
        }
    }

    public class ReverseNode<T>(Node<T> node) : Node<T>
    {
        public Node<T> Node { get; } = node;

        public override long Length { get; } = node.Length;

        public override T this[long index]
        {
            get
            {
                return Node[Length - index - 1];
            }
        }
    }
}
