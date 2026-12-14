public class Solution {
    public int[] MaxSlidingWindow(int[] nums, int k) {
             
            
            var output = new List<int>();
            var q = new LinkedList<int>();

            var l = 0;

            for (int r = 0; r < nums.Length; r++)
            {
                while (q.Count > 0 && nums[q.Last!.Value] < nums[r])
                {
                    q.RemoveLast();
                }
                q.AddLast(r);

                if (l > q.First!.Value)
                {
                    q.RemoveFirst();
                }
                if(r+1>=k)
                {
                    output.Add(nums[q.First!.Value]);
                    l++;
                }
            }
            return output.ToArray();
    }
}
