using System.Collections.Generic;
using UnityEngine;
using System.Collections;

[System.Serializable]
public class Stories
{
    public int timestamp;
    public List<JsonObject> stories;
    public List<JsonObject> deletedStories;
}
[System.Serializable]
public class JsonObject
{
    public int id;
    public string title;
    public string songTitle;
    public string description;
    public string image_url;
    public string songsImages;
    public string file_url;
    public int file_filesize;
    public int songs_filesize;
    public string videos_url;
    public string songs;
    public long videos_filesize;
    public int videos_count;
    public int scenes_count;
    public bool updated;
}