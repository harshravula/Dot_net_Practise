using System;
class Test
{
	private Object[] items;
	private int index;
	public Test()
	{
		items=new Object[10];
		index=0;
	}
	public void Add(Object Item)
	{
		this.items[index]=Item;
		this.index+=1;
	}
	public Object Get(int position)
	{
		return items[position];
	}
	public int Index()
	{
		return index;
	}
	public int Length()
	{
		return items.Length;
	}
}
public class employee
{
	public int id =100;
	public string Name="Harsh";
}
public class  program
{
	public static void Main()
	{
		Test T=new Test();
		employee e=new employee();
		T.Add(100);
		T.Add("harsh");
		T.Add(25.5);
		T.Add(new Test());
		
		T.Add(e);
		int i=0;
		while(i<T.Index())
		{
			Console.WriteLine(T.Get(i));
			i++;
		}
		int d =(int)T.Get(0);
		d+=1;
		Console.WriteLine(d);
		int s=100;
		int k=200;
		Console.WriteLine(((employee)T.Get(4)).id);
		Console.WriteLine(e.ToString());
		Console.WriteLine(T.ToString());
		Console.WriteLine((new Object()).ToString());
		Console.WriteLine("Here the ToString() of the integers is being done");
		Console.WriteLine(s.ToString()+k.ToString());
		
		
		
	}
}