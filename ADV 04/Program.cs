using System;
using System.Collections;
using System.Collections.Generic;

namespace ADV_04
{
    class Program
    {
        static void Main()
        {
            #region 1
            /*
            int[] a = {1,2,2,3,1};
            Dictionary<int,int> b = new Dictionary<int,int>();
            foreach(int c in a) if(b.ContainsKey(c)) b[c]++; else b[c]=1;
            foreach(var d in b) Console.WriteLine($"{d.Key} -> {d.Value}");
            */
            #endregion

            #region 2
            /*
            Dictionary<string,int> e = new Dictionary<string,int>(){{"x",5},{"y",10},{"z",3}};
            string f=null; int g=int.MinValue;
            foreach(var h in e) if(h.Value>g){g=h.Value;f=h.Key;}
            Console.WriteLine(f);
            */
            #endregion

            #region 3
            /*
            Dictionary<string,string> i=new Dictionary<string,string>(){{"k1","apple"},{"k2","banana"},{"k3","apple"}};
            string target="apple"; bool found=false;
            foreach(var j in i){if(j.Value==target){Console.WriteLine(j.Key);found=true;}}
            if(!found) Console.WriteLine("Key not found");
            */
            #endregion

            #region 4 XXXXXXXXX
            /*
          
            */
            #endregion

            #region 5
            /*
            int[] k={1,2,3,2};
            HashSet<int> l=new HashSet<int>(); bool dup=false;
            foreach(int m in k){if(l.Contains(m)){dup=true;break;} else l.Add(m);}
            Console.WriteLine(dup?"Has duplicates":"No duplicates");
            */
            #endregion

            #region 6
            /*
            SortedDictionary<int,string> n=new SortedDictionary<int,string>();
            n.Add(1,"Ali"); n.Add(2,"Mona"); n[1]="Ahmed";
            foreach(var o in n) Console.WriteLine($"{o.Key}->{o.Value}");
            */
            #endregion

            #region 7
            /*
            SortedList<int,string> p=new SortedList<int,string>();
            p.Add(100,"John"); p.Add(50,"Jane");
            foreach(var q in p) Console.WriteLine($"{q.Key}->{q.Value}");
            */
            #endregion

            #region 8
            /*
            int[] r={1,2,4,6}; int N=6;
            for(int s=1;s<=N;s++){bool foundR=false; foreach(int t in r) if(t==s){foundR=true;break;} if(!foundR) Console.Write(s+" ");}
            Console.WriteLine();
            */
            #endregion

            #region 9
            /*
            int[] u={1,2,2,3};
            HashSet<int> v=new HashSet<int>(u);
            foreach(var w in v) Console.Write(w+" ");
            Console.WriteLine();
            */
            #endregion

            #region 10
            /*
            Dictionary<int,string> x=new Dictionary<int,string>(){{1,"A"},{2,"B"}};
            Dictionary<string,int> y=new Dictionary<string,int>();
            foreach(var z in x) y[z.Value]=z.Key;
            foreach(var aa in y) Console.WriteLine($"{aa.Key}->{aa.Value}");
            */
            #endregion

            #region 11
            /*
            int[] ab={1,2,3}; int[] ac={3,4,5};
            HashSet<int> ad=new HashSet<int>(ab);
            ad.UnionWith(ac);
            foreach(var ae in ad) Console.Write(ae+" ");
            Console.WriteLine();
            */
            #endregion

            #region 12
            /*
            Dictionary<string,int> af=new Dictionary<string,int>(){{"apple",1},{"animal",2},{"airport",3}};
            char ag='a'; int count=0;
            foreach(var ah in af) if(ah.Key[0]==ag) count++;
            Console.WriteLine(count);
            */
            #endregion

            #region 13
            /*
            SortedSet<int> ai=new SortedSet<int>(){1,3,5,7,9}; int aj=4;
            List<int> ak=new List<int>();
            foreach(int al in ai) if(al>aj) ak.Add(al);
            foreach(int am in ak) Console.Write(am+" "); 
            Console.WriteLine();
            */
            #endregion

            #region 14
            /*
            SortedList<int,int> an=new SortedList<int,int>(){{1,2},{2,3},{3,4}};
            foreach(var ao in an) if(ao.Value%2==0) Console.WriteLine(ao.Key);
            */
            #endregion
        }
    }
}
