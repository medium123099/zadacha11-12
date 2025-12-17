using System;
using System.IO;

namespace Vectorrr
{
  
    public class IpAddress
    {
        public string Address { get; set; }
        public int StartPosition { get; set; }
        public int EndPosition { get; set; }

        public IpAddress(string address, int start, int end)
        {
            Address = address;
            StartPosition = start;
            EndPosition = end;
        }
    }

    public class MyStack<T> : MyVector<T>
    {
       
        public MyStack() : base() { }
        public MyStack(int initialCapacity) : base(initialCapacity) { }

        // на вершину стека
        public void Push(T item)
        {
            
            Add(item); 
        }

        //  извлечь верхний эл
        public T Pop()
        {
          
            T topElement = Get(Size() - 1);

          
            elementCount--;

            return topElement;
        }

        //верхний
        public T Peek()
        {
            

            return Get(Size() - 1); 
        }

        // пустота
        public bool Empty()
        {
            return IsEmpty(); 
        }

        //глубина
        public int Search(T item)
        {
           
            for (int i = Size() - 1; i >= 0; i--)
            {
                T current = Get(i);

                if ((item == null && current == null) ||
                    (item != null && item.Equals(current)))
                {
                    
                    return Size() - i;
                }
            }

            return -1; 
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            
            TestStack();

          
            try
            {
                MyVector<string> allLines = new MyVector<string>();
                MyVector<IpAddress> ipAddresses = new MyVector<IpAddress>();

                using (StreamReader reader = new StreamReader("input.txt"))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        allLines.Add(line);
                    }
                }

                for (int i = 0; i < allLines.Size(); i++)
                {
                    FindIpAddresses(allLines.Get(i), ipAddresses);
                }

                MyVector<string> validIps = new MyVector<string>();
                bool[] occupiedPositions = new bool[10000];

                for (int i = 0; i < ipAddresses.Size(); i++)
                {
                    IpAddress ip = ipAddresses.Get(i);
                    bool isOverlapping = false;

                    for (int pos = ip.StartPosition; pos <= ip.EndPosition; pos++)
                    {
                        if (occupiedPositions[pos])
                        {
                            isOverlapping = true;
                            break;
                        }
                    }

                    if (!isOverlapping)
                    {
                        for (int pos = ip.StartPosition; pos <= ip.EndPosition; pos++)
                        {
                            occupiedPositions[pos] = true;
                        }
                        validIps.Add(ip.Address);
                    }
                }

                using (StreamWriter writer = new StreamWriter("output.txt"))
                {
                    for (int i = 0; i < validIps.Size(); i++)
                    {
                        writer.WriteLine(validIps.Get(i));
                    }
                }
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine(" input.txt не найден");
            }
            catch (Exception ex)
            {
                Console.WriteLine($" {ex.Message}");
            }
        }

        
        static void TestStack()
        {
      

            MyStack<int> stack = new MyStack<int>();

            Console.WriteLine(" элементы: ");
            stack.Push(10);
            stack.Push(20);
            stack.Push(30);

            Console.WriteLine($"Верхний элемент (peek): {stack.Peek()}");

            Console.WriteLine($"поиск : глубина = {stack.Search(20)}");
            Console.WriteLine($"поиск : глубина = {stack.Search(99)}");
            Console.WriteLine($"извлечение: {stack.Pop()}");
            Console.WriteLine($"извлеение: {stack.Pop()}");
            Console.WriteLine($"остался ли эл {!stack.Empty()}");
            Console.WriteLine($"извлечение: {stack.Pop()}");
            Console.WriteLine($"пуст или нет {stack.Empty()}");

          

        }

        static void FindIpAddresses(string line, MyVector<IpAddress> ipAddresses)
        {
            for (int i = 0; i < line.Length; i++)
            {
                if (!char.IsDigit(line[i])) continue;

                int endPos = TryParseIpAddress(line, i, ipAddresses);

                if (endPos > i)
                {
                    i = endPos;
                }
            }
        }

        static int TryParseIpAddress(string line, int startIndex, MyVector<IpAddress> ipAddresses)
        {
            int originalStart = startIndex;
            int[] octets = new int[4];
            int octetIndex = 0;
            int currentNumber = 0;
            int digitCount = 0;

            while (startIndex < line.Length && octetIndex < 4)
            {
                char c = line[startIndex];

                if (char.IsDigit(c))
                {
                    digitCount++;
                    int digit = c - '0';
                    currentNumber = currentNumber * 10 + digit;

                    if (currentNumber > 255)
                    {
                        return originalStart;
                    }

                    startIndex++;
                }
                else if (c == '.' && digitCount > 0)
                {
                    octets[octetIndex] = currentNumber;
                    octetIndex++;

                    currentNumber = 0;
                    digitCount = 0;
                    startIndex++;
                }
                else
                {
                    break;
                }
            }

            if (octetIndex == 3 && digitCount > 0)
            {
                octets[octetIndex] = currentNumber;

                if (startIndex < line.Length)
                {
                    char nextChar = line[startIndex];
                    if (char.IsDigit(nextChar) || nextChar == '.')
                    {
                        return originalStart;
                    }
                }

                if (line[startIndex - 1] == '.')
                {
                    return originalStart;
                }

                string ipAddress = $"{octets[0]}.{octets[1]}.{octets[2]}.{octets[3]}";
                ipAddresses.Add(new IpAddress(ipAddress, originalStart, startIndex - 1));

                return startIndex - 1;
            }

            return originalStart;
        }
    }


    public class MyVector<T>
    {
        
        protected T[] elementData;
        protected int elementCount;
        protected int capacityIncrement;

        public MyVector(int initialCapacity, int capacityIncrement)
        {
            if (initialCapacity < 0)
                throw new ArgumentException("начальн ёмкость не может быть отрицательной");

            this.elementData = new T[initialCapacity];
            this.elementCount = 0;
            this.capacityIncrement = capacityIncrement;
        }

        public MyVector(int initialCapacity) : this(initialCapacity, 0) { }

        public MyVector() : this(10, 0) { }

        public MyVector(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException("Массив не может быть нулевой");

            this.elementData = new T[a.Length];
            Array.Copy(a, this.elementData, a.Length);
            this.elementCount = a.Length;
            this.capacityIncrement = 0;
        }

        protected void EnsureCapacity(int minCapacity)
        {
            if (minCapacity > elementData.Length)
            {
                int newCapacity;
                if (capacityIncrement > 0)
                {
                    newCapacity = elementData.Length + capacityIncrement;
                }
                else
                {
                    newCapacity = elementData.Length * 2;
                }

                if (newCapacity < minCapacity)
                    newCapacity = minCapacity;

                T[] newArray = new T[newCapacity];
                Array.Copy(elementData, newArray, elementCount);
                elementData = newArray;
            }
        }

        public virtual void Add(T e)
        {
            EnsureCapacity(elementCount + 1);
            elementData[elementCount] = e;
            elementCount++;
        }

        public virtual T Get(int index)
        {
            if (index < 0 || index >= elementCount)
                throw new IndexOutOfRangeException("Индекс вне диапазона");

            return elementData[index];
        }

        public int Size()
        {
            return elementCount;
        }

        public void Clear()
        {
            for (int i = 0; i < elementCount; i++)
            {
                elementData[i] = default(T);
            }
            elementCount = 0;
        }

        public bool IsEmpty()
        {
            return elementCount == 0;
        }

        public T[] ToArray()
        {
            T[] result = new T[elementCount];
            Array.Copy(elementData, result, elementCount);
            return result;
        }

        public void AddAll(T[] a)
        {
            if (a == null) return;

            EnsureCapacity(elementCount + a.Length);
            Array.Copy(a, 0, elementData, elementCount, a.Length);
            elementCount += a.Length;
        }

        public bool Contains(object o)
        {
            if (o == null)
            {
                for (int i = 0; i < elementCount; i++)
                {
                    if (elementData[i] == null) return true;
                }
            }
            else
            {
                for (int i = 0; i < elementCount; i++)
                {
                    if (o.Equals(elementData[i])) return true;
                }
            }
            return false;
        }

        public bool Remove(object o)
        {
            int index = IndexOf(o);
            if (index >= 0)
            {
                RemoveAt(index);
                return true;
            }
            return false;
        }

        public int IndexOf(object o)
        {
            if (o == null)
            {
                for (int i = 0; i < elementCount; i++)
                {
                    if (elementData[i] == null) return i;
                }
            }
            else
            {
                for (int i = 0; i < elementCount; i++)
                {
                    if (o.Equals(elementData[i])) return i;
                }
            }
            return -1;
        }

        protected void RemoveAt(int index)
        {
            if (index < 0 || index >= elementCount)
                throw new IndexOutOfRangeException();

            int numToMove = elementCount - index - 1;
            if (numToMove > 0)
            {
                Array.Copy(elementData, index + 1, elementData, index, numToMove);
            }

            elementData[elementCount - 1] = default(T);
            elementCount--;
        }
    }
}