using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine.Networking;

[Serializable]
public class RankData
{
    public string username;
    public int score;

    public RankData(string username, int score)
    {
        this.username = username;
        this.score = score;
    }
}

internal sealed class RankingClient
{
    private const string API_URL = "https://tapce-server-aorrihtos-aorrihtos-projects.vercel.app/api/rank";
    private const string API_KEY = "N2E5NDFiZGUtY2RiNy00NTM4LWJkMTEtZGNmZWUzMzNhNTFh";

    public IEnumerator PostScore(string username, int score, Action<string> onCompleted)
    {
        string data = "{ \"username\": \"" + username + "\", \"score\": \"" + score + "\"}";
        using (UnityWebRequest request = UnityWebRequest.Post(API_URL, data, "application/json"))
        {
            request.SetRequestHeader("Authorization", API_KEY);

            yield return request.SendWebRequest();

            onCompleted(request.result == UnityWebRequest.Result.Success ? null : request.error);
        }
    }

    public IEnumerator GetRank(Action<List<RankData>, string> onCompleted)
    {
        using (UnityWebRequest request = UnityWebRequest.Get(API_URL))
        {
            request.SetRequestHeader("Authorization", API_KEY);
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                onCompleted(null, request.error);
                yield break;
            }

            var rankings = JsonConvert.DeserializeObject<List<RankData>>(request.downloadHandler.text);
            onCompleted(rankings, null);
        }
    }
}
