using System;
interface Iterator 
{
	bool hasNext();
	int next();
	
}
class Stack :Iterator
{
	private int[] stack;
	private int top;
	public int Index{get;set;}
	public Stack()
	{
		stack=new int[10];
		top=-1;
		Index=-1;
	}
	public int snext()
	{
		return stack[top--];
	}
	public void push(int n)
	{
		top=top+1;
		stack[top]=n;
	}
	public void start()
	{
		Index=top;
	}
	public bool hasNext()
	{
		return Index>=0;
		
	}
	public int next()
	{
		if (hasNext())
		{
			return stack[Index--];
		}
		return 0;
		
	}
	
}
class Node
{
	public int data;
	public Node next;
	public Node(int val)
	{
		this.data=val;
		this.next=null;
	}
}

class LinkedList 
{
	private Node head=null;
	
	public void add(int value)
	{
		Node newnode=new Node(value);
		
		if(head==null)
		{
			head=newnode;
			return;
		}
		Node temp=head;
		while(temp.next!=null)
		{
			temp=temp.next;
		}
		temp.next=newnode;
	}
	
	
	public Iterator GetEnumerator()
	{
		return new Linkedlistiterator(head);
	}
}
class Linkedlistiterator : Iterator
{
	private Node current;
	public Linkedlistiterator(Node temp)
	{
		current =temp;
	}
	public bool hasNext()
	{
		return current !=null;
	}
	public int next()
	{
		if (hasNext())
		{
			int value=current.data;
			current=current.next;
			return value;
		}
		return 0;
	}
}		
class program
{
	public static void Main()
	{
		
		LinkedList list=new LinkedList();
		list.add(100);
		list.add(200);
		list.add(300);
		Iterator itr=list.GetEnumerator();
		Iterator itr2=list.GetEnumerator();
		
		while(itr.hasNext())
		{
			Console.WriteLine(itr.next());
			break;
		}
		Console.WriteLine("First End");
		while(itr2.hasNext())
		{
			Console.WriteLine(itr2.next());
			
		}
		Console.WriteLine("Second End");
		while(itr.hasNext())
		{
			Console.WriteLine(itr.next());
			
		}
		
	}	
}