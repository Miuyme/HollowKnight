using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

public class CreateTexture : MonoBehaviour
{
    //public List<Sprite> sprite=new();
    //public Texture2D source;
    //bool canCreate = true;
    //bool creating = false;
    //int i = 0;
    //string path = "Assets/Resources/Textures/";
    //private void Awake()
    //{
    //    if (!Directory.Exists(path))
    //        Directory.CreateDirectory(path);
    //}
    //private void Update()
    //{
    //    creating = UnityEngine.Input.GetKeyDown(KeyCode.Return);
    //    if (canCreate)
    //    { 
    //        if (creating)
    //        {
    //            foreach(var s in sprite)
    //            {
    //                i++;
    //                Rect rect = s.rect;
    //                Texture2D tex = new Texture2D((int)rect.width, (int)rect.height);
    //                Color[] pixels = source.GetPixels((int)rect.x,(int)rect.y,(int)rect.width,(int)rect.height);
    //                tex.SetPixels(pixels);
    //                tex.Apply();
    //                byte[] bytes = tex.EncodeToPNG();
    //                string filePath = path +"/"+ i + ".png";
    //                File.WriteAllBytes(filePath,bytes);
    //            }
    //            canCreate = false;
    //            Debug.Log("chenggong");
    //        }
    //    }
    //}
}
