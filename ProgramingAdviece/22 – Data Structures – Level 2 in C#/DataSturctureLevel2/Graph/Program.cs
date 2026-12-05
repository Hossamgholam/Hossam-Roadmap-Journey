using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Graphs
{
    public class Graph
    {
        public enum enGraphDirectionType { Direct,UnDirect}

        private int[,] _adjacencyMatrix;
        private int _NumberOFVertix;
        private Dictionary<string, int> _DictionaryMap;
        private enGraphDirectionType _directionType;

        public Graph(List<string> vertices, enGraphDirectionType DirectionType)
        {
            _NumberOFVertix = vertices.Count;

            _adjacencyMatrix=new int[_NumberOFVertix, _NumberOFVertix];

            _directionType = DirectionType;

            _DictionaryMap = new Dictionary<string, int>();

            for (int i = 0; i<vertices.Count; i++)
            {
                _DictionaryMap[vertices[i]] = i;
            }
        }

        public void AddEdge(string Source, string Destination, int Weight)
        {
            if (_DictionaryMap.ContainsKey(Source) &&_DictionaryMap.ContainsKey(Destination))
            {
                int sourceIndex = _DictionaryMap[Source];
                int DestinationIndex = _DictionaryMap[Destination];

                _adjacencyMatrix[sourceIndex, DestinationIndex] = Weight;

                if (_directionType==enGraphDirectionType.UnDirect)
                {
                    _adjacencyMatrix[DestinationIndex,sourceIndex] = Weight;
                }
            }
            else
            {
                Console.WriteLine($"We ignore vertix {Source}:{Destination} ");
            }
        }
        public void RemoveEdge(string Source,string Destination)
        {
            if (_DictionaryMap.ContainsKey(Source)&&_DictionaryMap.ContainsKey(Destination))
            {
                int SourceIndex= _DictionaryMap[Source];
                int DestIndex= _DictionaryMap[Destination];

                _adjacencyMatrix[SourceIndex, DestIndex] = 0;

                if (_directionType==enGraphDirectionType.UnDirect)
                {
                    _adjacencyMatrix[DestIndex, SourceIndex] = 0;
                }

            }
            else
            {
                Console.WriteLine($"We ignore vertix {Source}:{Destination} Not Exsit ");
            }
        }
        public bool IsEdge(string Source,string Destination)
        {
            if (_DictionaryMap.ContainsKey(Source)&&_DictionaryMap.ContainsKey(Destination))
            {
                int SourceIndex=_DictionaryMap[Source];
                int DestinationIndex = _DictionaryMap[Destination];

                if (_adjacencyMatrix[SourceIndex, DestinationIndex] == 0)
                {
                    return false;
                }
                
            }
            else
            {
                Console.WriteLine($"We ignore vertix {Source}:{Destination} not Exsit ");
                return false;
            }
            return true;
        }

        public int GetOutDegree(string Vertix)
        {
            int count = 0;

            if (_DictionaryMap.ContainsKey(Vertix))
            {
                int VertixIndex = _DictionaryMap[Vertix];

                for(int i = 0; i<_NumberOFVertix; i++)
                {
                    if (_adjacencyMatrix[VertixIndex, i]>0)
                    {
                        count++;
                    }
                }

            }
            else
            {
               
                return -1;
            }

            return count;
        }

        //search on column
        public int GetInDegree(string Vertix)
        {
            int count = 0;
            if(_DictionaryMap.ContainsKey(Vertix))
            {
                int VertixIndex= _DictionaryMap[Vertix];

                for(int i = 0; i<_NumberOFVertix; i++)
                {
                    if (_adjacencyMatrix[i, VertixIndex]>0)
                    {
                        count++;
                    }
                }
            }
            else
            {
                return -1;
            }
            return count;
        }

        public void PrintAdjacendyMatrix(string message)
        {
            Console.WriteLine("-------------------------------------------------------");
            Console.WriteLine (message);
            Console.WriteLine("-------------------------------------------------------");
       
            foreach(var vertix in _DictionaryMap)
            {
                Console.Write($"\t{vertix.Key}");
            }
            Console.WriteLine();

            foreach (var vertix in _DictionaryMap)
            {
                Console.Write($"{vertix.Key}\t");

                for(int i = 0; i<_NumberOFVertix; i++)
                {
                    Console.Write($"{_adjacencyMatrix[vertix.Value, i]}\t");
                }
                Console.WriteLine();
            }
        }


    }

    public class GraphList
    {
        public enum EnGrapyDirectionType { Direct, Undirect}
        

        // component we need to make graplist
        private Dictionary<string, List<Tuple<string, int>>> _AdjacencyList;

        private Dictionary<string, int> _DictionaryMap;

        private int _NumberOFVertix;

        private EnGrapyDirectionType _DirectionType;


        //initialized object
        public GraphList(List<string> Vertix,EnGrapyDirectionType DirectionType)
        {
            //we make initialization for adjacencylist  but list insid it not initialized 
            _AdjacencyList=new Dictionary<string, List<Tuple<string, int>>>();

            _DictionaryMap=new Dictionary<string, int>();

            _NumberOFVertix=Vertix.Count;

            _DirectionType=DirectionType;

            for(int i = 0; i<_NumberOFVertix; i++)
            {
                //map string item in list wity number (A,0)
                _DictionaryMap[Vertix[i]]=i;

                _AdjacencyList[Vertix[i]]=new List<Tuple<string, int>>();
            }

        }

        public void AddEdge(string Source ,string Destination,int Weight)
        {
            if (_DictionaryMap.ContainsKey(Source)&&_DictionaryMap.ContainsKey(Destination))
            {
                _AdjacencyList[Source].Add(new Tuple<string, int>(Destination, Weight));

                if (_DirectionType==EnGrapyDirectionType.Undirect) {

                    _AdjacencyList[Destination].Add(new Tuple<string, int>(Source, Weight));
                }
            }
            else
            {
                Console.WriteLine($"We Ignore this operatioin . {Source}:{Destination} Wrong ");
            }
        }

        public void RemoveEdge(string Source, string Destination)
        {
            if (_DictionaryMap.ContainsKey(Source)&&_DictionaryMap.ContainsKey(Destination))
            {
                _AdjacencyList[Source].RemoveAll(item=>item.Item1==Destination);

                if (_DirectionType==EnGrapyDirectionType.Undirect)
                {

                    _AdjacencyList[Destination].RemoveAll(item => item.Item1==Source);
                }
            }
            else
            {
                Console.WriteLine($"We Ignore this operatioin . {Source}:{Destination} Wrong ");
            }
        }

        public bool IsEdge(string Source,string Destination)
        {
            if (_DictionaryMap.ContainsKey(Source)&&_DictionaryMap.ContainsKey(Destination))
            {
                //we loop only in row of source 
                foreach(var item in _AdjacencyList[Source])
                {
                    if (item.Item1==Destination)
                    {
                        return true;
                    }
                }
            }
            else
            {
                Console.WriteLine($"We Ignore this operatioin . {Source}:{Destination} Wrong ");
            }
            return false;
        }

        public int GetOutDegree(string Vertix)
        {
            int outDegree = 0;
            if (_DictionaryMap.ContainsKey(Vertix))
            {
                outDegree= _AdjacencyList[Vertix].Count;
            }
            else
            {
                Console.WriteLine($"We Ignore this operatioin . {Vertix} Wrong ");
            }
            return outDegree;
           
        }
        public int GetInDegree(string Vertix)
        {
            int inDegree = 0;
            foreach (var row in _AdjacencyList)
            {
                foreach (var item in row.Value) {

                    if (item.Item1==Vertix) {
                        inDegree++;
                    }
                }
            }
            return inDegree;
        }

        public void printGraphList(string message)
        {
            Console.WriteLine("-------------------------------------------------------");
            Console.WriteLine(message);
            Console.WriteLine("-------------------------------------------------------");
            foreach (var row in _AdjacencyList)
            {
                Console.Write($"{row.Key} => ");
                foreach (var item in row.Value)
                {
                    Console.Write($"({item.Item1},{item.Item2}) ");
                }
                Console.WriteLine();
            }
        }

    }
    internal class Program
    {
        /*
         * a-------D
           |       |
           |       |
           B-------C---------E
        
         * what is Graph?
           * A graph is a non-linear DS that consists of Vertices(nodes) and Edges .
           
         * Basic Terminologies:
           * Vertex: A vertex is a node in a graph.
           * Edge: An edge is a connection between two vertices in a graph.
           * adjacendy : The vertices that are connected to a vertex are called adjacent vertices.
           * path: A path is a sequence of vertices that are connected by edges.
           * cycle: A cycle is a path that starts and ends at the same vertex.
           * 
         *Real word App:
           * maps
           * social networks
           * computer networks
           * recommendation systems
           
         *types of graph:
           * directed graph: A directed graph is a graph in which the edges have a direction.(in-degree and out-degree)
           * undirected graph: An undirected graph is a graph in which the edges do not have a direction.
           
           * weighted graph: A weighted graph is a graph in which the edges have weights.
           * unweighted graph: An unweighted graph is a graph in which the edges do not have weights.
           
           * cyclic graph: A cyclic graph is a graph that contains at least one cycle.
           * Acyclic graph: An acyclic graph is a graph that does not contain any cycles.(tree is a special case of acyclic graph)
           
           * dense graph: A dense graph is a graph in which the number of edges is close to the maximum number of edges.
           * sparse graph: A sparse graph is a graph in which the number of edges is much less than the maximum number of edges.
           

         *representation of graph:
           * adjacency matrix: An adjacency matrix is a 2D array in which the rows and columns represent the vertices and the values represent the edges.
                             :fast lookup , but takes more space.
           * adjacency list: An adjacency list is an array of lists in which each list represents a vertex and contains the adjacent vertices.
           *               :
         * */
        static void Main(string[] args)
        {
            #region Graph matrix
            //List<string> list = new List<string> { "A", "B", "C", "D", "E" };


            //Graph Undirected = new Graph(list, Graph.enGraphDirectionType.UnDirect);
            //Undirected.AddEdge("A", "B", 1);
            //Undirected.AddEdge("B", "D", 1);
            //Undirected.AddEdge("A", "C", 1);
            //Undirected.AddEdge("C", "D", 1);
            //Undirected.AddEdge("D", "E", 1);
            //Undirected.AddEdge("E", "B", 1);

            //Undirected.PrintAdjacendyMatrix("Un directed Graph");
            //Console.WriteLine("____________________________");

            //Console.WriteLine(Undirected.IsEdge("A", "B") ? "True" : "False");
            //Console.WriteLine(Undirected.IsEdge("B", "A") ? "True" : "False");
            //Console.WriteLine(Undirected.IsEdge("A", "D") ? "True" : "False");
            //Console.WriteLine(Undirected.IsEdge("A", "s") ? "True" : "False");

            //Console.WriteLine("\n\n\n");



            //Graph Direct = new Graph(list, Graph.enGraphDirectionType.Direct);
            //Direct.AddEdge("A", "B", 1);
            //Direct.AddEdge("A", "C", 1);
            //Direct.AddEdge("A", "A", 1);
            //Direct.AddEdge("B", "E", 1);
            //Direct.AddEdge("D", "E", 1);
            //Direct.AddEdge("D", "B", 1);
            //Direct.AddEdge("D", "C", 1);

            //Direct.PrintAdjacendyMatrix(" Direct Graph");

            //Console.WriteLine("____________________________");
            ////Degree
            //int countOutDegreeA = Direct.GetOutDegree("A"); int CountInDegreeA = Direct.GetInDegree("A");
            //int CountoutDegreeB = Direct.GetOutDegree("B"); int CountinDegreeB = Direct.GetInDegree("B");


            //Console.WriteLine($"Size out Degree :{countOutDegreeA} and in Degree: {CountInDegreeA} for A");
            //Console.WriteLine($"Size out Degree :{CountoutDegreeB} and in Degree: {CountinDegreeB} for A");


            //Console.WriteLine("____________________________");
            //Console.WriteLine(Direct.IsEdge("A", "B") ? "True" : "False");
            //Console.WriteLine(Direct.IsEdge("B", "A") ? "True" : "False");
            //Console.WriteLine(Direct.IsEdge("B", "D") ? "True" : "False");
            //Console.WriteLine(Direct.IsEdge("A", "D") ? "True" : "False");


            //Console.WriteLine("\n\n\n");


            //Graph Weigthed = new Graph(list, Graph.enGraphDirectionType.UnDirect);
            //Weigthed.AddEdge("A", "B", 5);
            //Weigthed.AddEdge("A", "C", 3);
            //Weigthed.AddEdge("B", "D", 12);
            //Weigthed.AddEdge("B", "E", 2);
            //Weigthed.AddEdge("E", "D", 7);
            //Weigthed.AddEdge("D", "C", 10);


            //Weigthed.PrintAdjacendyMatrix("Weighted graph");

            #endregion

            #region graph list
            List<string> list = new List<string> { "A", "B", "C", "D", "E" };


            GraphList Undirected = new GraphList(list, GraphList.EnGrapyDirectionType.Undirect);
            Undirected.AddEdge("A", "B", 1);
            Undirected.AddEdge("B", "D", 1);
            Undirected.AddEdge("A", "C", 1);
            Undirected.AddEdge("C", "D", 1);
            Undirected.AddEdge("D", "E", 1);
            Undirected.AddEdge("E", "B", 1);

            Undirected.printGraphList("Un directed Graph");
            Console.WriteLine("____________________________");

            Console.Write("is ther edge between A:B:"); Console.WriteLine(Undirected.IsEdge("A", "B") ? "True" : "False");
            Console.Write("is ther edge between B:A:"); Console.WriteLine(Undirected.IsEdge("B", "A") ? "True" : "False");
            Console.Write("is ther edge between A:D:"); Console.WriteLine(Undirected.IsEdge("A", "D") ? "True" : "False");
            Console.Write("is ther edge between A:s:"); Console.WriteLine(Undirected.IsEdge("A", "s") ? "True" : "False");

            Console.WriteLine("\n\n\n");



            GraphList Direct = new GraphList(list, GraphList.EnGrapyDirectionType.Direct);
            Direct.AddEdge("A", "B", 1);
            Direct.AddEdge("A", "C", 1);
            Direct.AddEdge("A", "A", 1);
            Direct.AddEdge("B", "E", 1);
            Direct.AddEdge("D", "E", 1);
            Direct.AddEdge("D", "B", 1);
            Direct.AddEdge("D", "C", 1);

            Direct.printGraphList(" Direct Graph");

            Console.WriteLine("____________________________");
            //Degree
            int countOutDegreeA = Direct.GetOutDegree("A"); int CountInDegreeA = Direct.GetInDegree("A");
            int CountoutDegreeB = Direct.GetOutDegree("B"); int CountinDegreeB = Direct.GetInDegree("B");
            int CountoutDegreeC = Direct.GetOutDegree("C"); int CountinDegreeC = Direct.GetInDegree("C");

            Console.WriteLine($"for A:Size out Degree :{countOutDegreeA} and in Degree: {CountInDegreeA} ");
            Console.WriteLine($"for B:Size out Degree :{CountoutDegreeB} and in Degree: {CountinDegreeB} ");
            Console.WriteLine($"for c: Size out Degree :{CountoutDegreeC} and in Degree: {CountinDegreeC}");

             Console.WriteLine("____________________________");
             Console.WriteLine(Direct.IsEdge("A", "B") ? "True" : "False");
             Console.WriteLine(Direct.IsEdge("B", "A") ? "True" : "False");
             Console.WriteLine(Direct.IsEdge("B", "D") ? "True" : "False");
             Console.WriteLine(Direct.IsEdge("A", "D") ? "True" : "False");


            Console.WriteLine("\n\n\n");


            GraphList Weigthed = new GraphList(list, GraphList.EnGrapyDirectionType.Undirect);
            Weigthed.AddEdge("A", "B", 5);
            Weigthed.AddEdge("A", "C", 3);
            Weigthed.AddEdge("B", "D", 12);
            Weigthed.AddEdge("B", "E", 2);
            Weigthed.AddEdge("E", "D", 7);
            Weigthed.AddEdge("D", "C", 10);


            Weigthed.printGraphList("Weighted graph");
            #endregion
        }
    }
}
