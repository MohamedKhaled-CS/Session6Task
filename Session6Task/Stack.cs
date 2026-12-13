public class Stack
{

//2.1
public bool isBalanced (){
        Stack<char> stack = new Stack<char>();

        Console.Write("Enter Brackets: ");
        string text ;
        text = Console.ReadLine();
        

        foreach (char c in text )
        {
            if (c == '(' || c == '['|| c == '{')
            {
                stack.Push(c);
            }

            else if ( c == ')'|| c == ']'|| c == '}')
            {
                if (stack.Count == 0)
                {
                    Console.WriteLine("False"); return false;
                    
                }
                char last = stack.Pop();
                if (c == '(' & last !=')' || c == '[' & last !=']' || c == '{' & last != '}')
                {
                    Console.WriteLine("False"); return false;
                    
                }
            }
        
        
        
        }
        Console.WriteLine(stack.Count==0); return stack.Count==0;
        }




        //2.2


    public void Jobs()
    {
        var que = new Queue<string>();
        Queue<string> que1 = new Queue<string>();
        Console.WriteLine("Enter Job: ");  
        que.Enqueue(Console.ReadLine());
        Console.WriteLine("Enter 2nd Job: ");  
        que.Enqueue(Console.ReadLine());

        string lastJob = que.Peek();
            Console.WriteLine("Your 2nd Job: "+ lastJob);  
            



      
    }








        }