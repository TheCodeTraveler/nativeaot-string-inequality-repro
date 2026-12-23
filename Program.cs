using System.Linq.Expressions;
#if WORKAROUND
using System.Diagnostics.CodeAnalysis;
#endif

Run();

#if WORKAROUND
[DynamicDependency("op_Inequality", typeof(string))]
#endif
static void Run()
{
	// Built at run time: an interned "ada" would be the same reference as the literal.
	var customer = new Customer(new string(['a', 'd', 'a']));

	Expression<Func<Customer, bool>> isNotAda = c => c.Name != "ada";
	var method = ((BinaryExpression)isNotAda.Body).Method?.ToString() ?? "null";

	Console.WriteLine(System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription);
	Console.WriteLine($"expression: Method = {method}, result = {isNotAda.Compile()(customer)}");

	Customer[] customers = [customer, new("bob")];
	var others = customers.AsQueryable().Where(c => c.Name != "ada").Select(c => c.Name);
	Console.WriteLine($"queryable:  {string.Join(",", others)}");
}

record Customer(string Name);
