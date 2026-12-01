public class Solution {
    public string MinWindow(string s, string t) {
       var ans = string.Empty;

if (s.Length < t.Length)
    return ans;

var map = new Dictionary<char, int>();

for (int i = 0; i < t.Length; i++)
{
    var ch = t[i];
    if (!map.ContainsKey(ch))
    {
        map[ch] = 0;
    }
    map[ch]++;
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
            count--;

        map[rCh]--;
    }
    while (count == 0)
    {
        if (right - left + 1 < minLength)
        {
            minLength = right - left + 1;
            start = left;
        }
        var leftCh = s[left];
        if (map.ContainsKey(leftCh))
        {
            map[leftCh]++;
            if (map[leftCh] > 0)
            {
                count++;
            }
        }

        left++;
    }
}
if (minLength == int.MaxValue)
    return "";

ans=s.Substring(start, minLength);

return ans;
    }
}
