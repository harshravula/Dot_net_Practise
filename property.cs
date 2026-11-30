using System;
public class Employee
{
	public int Id;
	public string Name;
	public Employee(int id , string name)
	{
		Id=id;
		Name=name;
	}
}
public class EmployeeCollection
{
	private Employee[] employees=new Employee[10];
	private int count=0;
	public void Add(Employee employee)
	{
		employees[count]=employee;
		count++;
	}
	public int Count()
	{
		return count;
	}
	public void read(int i)
	{
		Console.WriteLine("ID: " + employees[i].Id + ", Name: " + employees[i].Name);
	}
}
public class EmployeeManager
{
	private EmployeeCollection items=new EmployeeCollection();
	public EmployeeCollection Items
	{
		get
		{
			return items;
		}
	}
}
public class program
{
	public static void Main()
	{
		EmployeeManager manager=new EmployeeManager();
		Employee ep1=new Employee(1,"harsh");
		Employee ep2=new Employee(2,"sonu");
		manager.Items.Add(ep1);
		manager.Items.Add(ep2);
		int i =0;
		while(i<manager.Items.Count())
		{
			manager.Items.read(i);
			i++;
		}
	}
}
	