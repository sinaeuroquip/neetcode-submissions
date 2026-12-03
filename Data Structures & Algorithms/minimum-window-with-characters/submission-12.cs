public class Solution {
    public string MinWindow(string s, string t) {
         var ans = string.Empty;

 if (s.Length < t.Length)
     return ans;

 var map = new Dictionary<char, int>();

 foreach (var tItem in t)
 {
     if (!map.ContainsKey(tItem))
     {
         map[tItem] = 0;
     }
     map[tItem]++;
 }

 var count = t.Length;
 var left = 0;
 var start = 0;
 var minLength = int.MaxValue;

 for (int right = 0; right < s.Length; right++)
 {
     var rCh = s[right];
     if (map.ContainsKey(rCh))
     {
         if (map[rCh] > 0)
         {
             count--;
         }
         map[rCh]--;
     }
     while (count == 0)
     {
         //minlength = 3;
         if (right - left + 1 < minLength)
         {
             minLength = right - left + 1;
             start = left;
         }

         var lCh = s[left];
         if(map.ContainsKey(lCh))
         {
             map[lCh]++;
             if (map[lCh] > 0)
             {
                 count++;
             }
         }

         left++;
     }
 }
 if (minLength == int.MaxValue)
     return "";

 ans = s.Substring(start, minLength);

 return ans;
    }
}
