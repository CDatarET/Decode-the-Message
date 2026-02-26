public class Solution {
    public string DecodeMessage(string key, string message) {
        Dictionary<char, char> d = new Dictionary<char, char>();
        char c = 'a';
        for(int i = 0; i < key.Length; i++){
            if(key[i] == ' ' || d.ContainsKey(key[i])){
                continue;
            }

            d[key[i]] = c++;
        }

        StringBuilder sb = new StringBuilder();
        for(int i = 0; i < message.Length; i++){
            if(message[i] == ' '){
                sb.Append(' ');
                continue;
            }

            sb.Append(d[message[i]]);
        }

        return(sb.ToString());
    }
}
