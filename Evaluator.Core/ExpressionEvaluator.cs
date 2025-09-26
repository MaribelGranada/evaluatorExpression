using System.Globalization;

namespace Evaluator.Core;

public class ExpressionEvaluator
{
    public static double Evaluate(string infix)
    {
        var postfix = InfixToPostfix(infix);
        return Calculate(postfix);
    }

    private static List<string> InfixToPostfix(string infix)
    {
        var tokens = Tokenize(infix);
        var stack = new Stack<string>();
        var postfix = new List<string>();

        foreach (var token in tokens)
        {
            if (IsOperator(token))
            {
                if (token == ")")
                {
                    while (stack.Count > 0 && stack.Peek() != "(")
                    {
                        postfix.Add(stack.Pop());
                    }
                    if (stack.Count > 0)
                        stack.Pop(); // Remove '('
                }
                else if (token == "(")
                {
                    stack.Push(token);
                }
                else
                {
                    while (stack.Count > 0 && 
                           PriorityInfix(token) <= PriorityStack(stack.Peek()))
                    {
                        postfix.Add(stack.Pop());
                    }
                    stack.Push(token);
                }
            }
            else
            {
                postfix.Add(token); 
            }
        }

        while (stack.Count > 0)
        {
            postfix.Add(stack.Pop());
        }

        return postfix;
    }

    private static List<string> Tokenize(string expression)
    {
        var tokens = new List<string>();
        var currentNumber = string.Empty;

        for (int i = 0; i < expression.Length; i++)
        {
            char c = expression[i];

            if (char.IsDigit(c) || c == '.')
            {
                currentNumber += c;
            }
            else if (IsOperatorChar(c))
            {
                if (!string.IsNullOrEmpty(currentNumber))
                {
                    tokens.Add(currentNumber);
                    currentNumber = string.Empty;
                }
                tokens.Add(c.ToString());
            }
            
        }

       
        if (!string.IsNullOrEmpty(currentNumber))
        {
            tokens.Add(currentNumber);
        }

        return tokens;
    }

    private static bool IsOperator(string token) => 
        token is "^" or "/" or "*" or "%" or "+" or "-" or "(" or ")";

    private static bool IsOperatorChar(char c) => 
        c is '^' or '/' or '*' or '%' or '+' or '-' or '(' or ')';

    private static int PriorityInfix(string op) => op switch
    {
        "^" => 4,
        "*" or "/" or "%" => 2,
        "-" or "+" => 1,
        "(" => 5,
        _ => throw new Exception("Invalid expression."),
    };

    private static int PriorityStack(string op) => op switch
    {
        "^" => 3,
        "*" or "/" or "%" => 2,
        "-" or "+" => 1,
        "(" => 0,
        _ => throw new Exception("Invalid expression."),
    };

    private static double Calculate(List<string> postfix)
    {
        var stack = new Stack<double>();
        
        foreach (var token in postfix)
        {
            if (IsOperator(token))
            {
                if (stack.Count < 2)
                    throw new Exception("Invalid expression - insufficient operands.");
                    
                var op2 = stack.Pop();
                var op1 = stack.Pop();
                stack.Push(Calculate(op1, token, op2));
            }
            else
            {
             
                if (double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out double number))
                {
                    stack.Push(number);
                }
                else
                {
                    throw new Exception($"Invalid number format: {token}");
                }
            }
        }

        if (stack.Count != 1)
            throw new Exception("Invalid expression - malformed postfix.");

        return stack.Pop();
    }

    private static double Calculate(double op1, string op, double op2) => op switch
    {
        "*" => op1 * op2,
        "/" => op2 != 0 ? op1 / op2 : throw new Exception("Division by zero."),
        "^" => Math.Pow(op1, op2),
        "+" => op1 + op2,
        "-" => op1 - op2,
        "%" => op1 % op2,
        _ => throw new Exception("Invalid operator."),
    };
}