using System;

interface IOutput
{
    void Show();
    void Show(string info);
}

interface IMath
{
    int Max();
    int Min();
    float Avg();
    bool Search(int valueToSearch);
}

interface ISort
{
    void SortAsc();
    void SortDesc();
    void SortByParam(bool isAsc);
}

class Array : IOutput, IMath, ISort
{
    private int[] data;

    public Array(int[] data)
    {
        this.data = data;
    }

    public void Show()
    {
        foreach (int item in data)
        {
            Console.Write(item + " ");
        }
        Console.WriteLine();
    }

    public void Show(string info)
    {
        Console.WriteLine(info);
        Show();
    }

    public int Max()
    {
        int max = data[0];

        foreach (int item in data)
        {
            if (item > max)
                max = item;
        }

        return max;
    }

    public int Min()
    {
        int min = data[0];

        foreach (int item in data)
        {
            if (item < min)
                min = item;
        }

        return min;
    }

    public float Avg()
    {
        int sum = 0;

        foreach (int item in data)
        {
            sum += item;
        }

        return (float)sum / data.Length;
    }

    public bool Search(int valueToSearch)
    {
        foreach (int item in data)
        {
            if (item == valueToSearch)
                return true;
        }

        return false;
    }

    public void SortAsc()
    {
        System.Array.Sort(data);
    }

    public void SortDesc()
    {
        System.Array.Sort(data);
        System.Array.Reverse(data);
    }

    public void SortByParam(bool isAsc)
    {
        if (isAsc)
            SortAsc();
        else
            SortDesc();
    }
}

class Program
{
    static void Main()
    {
        Array arr = new Array(new int[] { 7, 2, 9, 1, 5 });

        arr.Show("Початковий масив:");

        Console.WriteLine("Max = " + arr.Max());
        Console.WriteLine("Min = " + arr.Min());
        Console.WriteLine("Avg = " + arr.Avg());

        Console.WriteLine("Пошук 9: " + arr.Search(9));
        Console.WriteLine("Пошук 100: " + arr.Search(100));

        arr.SortAsc();
        arr.Show("Сортування за зростанням:");

        arr.SortDesc();
        arr.Show("Сортування за спаданням:");

        arr.SortByParam(true);
        arr.Show("SortByParam(true):");

        arr.SortByParam(false);
        arr.Show("SortByParam(false):");
    }
}