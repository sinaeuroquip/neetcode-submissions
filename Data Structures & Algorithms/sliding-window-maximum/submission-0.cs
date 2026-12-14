public class Solution {
    public int[] MaxSlidingWindow(int[] nums, int k) {
              var output = new List<int>();
 var q = new LinkedList<int>();
 int l = 0;
 int r = 0;

 while (r < nums.Length)
 {
     while (q.Count > 0 && nums[q.Last.Value] < nums[r])
     {
         q.RemoveLast();
     }
     q.AddLast(r);

     if (l > q.First!.Value)
     {
         q.RemoveFirst();
     }
     if (r + 1 >= k)
     {
         output.Add(nums[q.First!.Value]);
         l++;
     }
     r++;
 }
 return output.ToArray();
    }
}
