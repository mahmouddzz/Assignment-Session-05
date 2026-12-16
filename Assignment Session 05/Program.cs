namespace Assignment_Session_05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Theoretical Questions

            #region Q1 Object Copying

            // A)) the reference is copied not the actual object Both variables point to the same object in memory
            // B)) no , because so both variables point to the same object in memory 
            // c)) copying an object creates a new object in memory with its own data so changes to one object do not affect the other However
            // copying a reference only copies the reference so both variables point to the same object and changes made through one variable affect the other

            #endregion

            #region Q2 Shallow Copy vs Deep Copy

            // A)) A Shallow Copy creates a new object and copies the values of its fields

            // B)) A Deep Copy creates a new object and recursively copies all its fields, including referenced objects

            // C)) When a Shallow Copy is created reference type members have their references copied instead of creating new objects
            //As a result both the original and copied objects share the same referenced objects in memory

            // D)) new copies of reference-type members are created

            // E)) when creating a copy of an employee record for editing without affecting the original data
            //It creates independent copies of nested objects such as the employee's address preventing changes to the copied object from affecting the original one


            #endregion

            #region Q3 Static Members

            // A)) A Static Field belongs to the class itself and is shared among all objects of that class
            //Instance Field belongs to each individual object, so every object has its own separate copy.

            // B)) A Static Method belongs to the class itself rather than individual objects 
            //It can be called using the class name without creating an object    ,,  No 

            // C)) A Static Constructor is used to initialize static members of a class it has no parameters or access modifiers
            //is executed automatically

            // D)) A Static Class is a class that contains only static members and is accessed directly using its class name
            // No 


            #endregion

            #region Q4 Extension Methods

            // A)) an Extension Method is a static method that allows adding new functionality to an existing type without modifying its original source code

            // B)) => This

            // C)) in static class 

            // D)) No 


            #endregion

            #region Q5 Partial Classes and Partial Methods

            // A)) A Partial Class allows a class definition to be split across multiple files using the partial keyword

            // B)) Because the code becomes large

            // C)) Partial Method is a method whose declaration and implementation can be defined in different parts of the same partial class It helps separate method declarations from their implementations

            // D)) the compiler removes its declaration


            #endregion

            #endregion

        }
    }
}