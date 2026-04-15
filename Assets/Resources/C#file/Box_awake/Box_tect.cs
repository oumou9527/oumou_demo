using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MySqlConnector;
using Unity.VisualScripting;
using UnityEngine.UI;
using System;

public class Box_tect : MonoBehaviour
{
    public MySqlConnection mysql;
    static string host = "localhost";
    static string port = "3306";
    static string username = "root";
    static string pwd = "123456";
    static string database = "wuxiangshou";

   

    public int id; 
    [TextArea] private string test;
    [TextArea] private string select1;
    [TextArea] private string select2;
    [TextArea] private string select3;
    [TextArea] private string select4;
    public string answer;

    public static Box_tect Instance { get; private set; }

    //private void Awake()
    //{
    //    if (Instance == null)
    //    {
    //        Instance = this;
    //        DontDestroyOnLoad(gameObject);
    //        Debug.Log("Box_tect单例初始化完成");
            
    //    }
    //    else
    //    {
    //        Destroy(gameObject);
    //    }
    //}

    public int getid()
    {
        Transform transformid = transform.parent;
        
        foreach (Transform transformbox in transformid)
        {   
            if(transformbox.gameObject.name == "box")
            {
                foreach (Transform transformchild in transformbox)
                {
                    if (transformchild.name != "Square" && transformchild != null &&  transformchild?.GetComponent<Collider2D>()?.OverlapCollider(new ContactFilter2D(), new Collider2D[1]) > 0)
                    {
                        if (int.TryParse(transformchild.name, out int childId))
                        {
                            id = childId;
                            break;
                        }
                    }
                }
            }
               
            //if (id>0)
            //{
            //    break;
            //}
            
        }
        return id;
    }

    private void Start()
    {
        Instance = this;
        if (Application.isPlaying)
        {
            Debug.Log("开始数据库连接...");
            TryConnect();
        }
    }

    private void TryConnect()
    {
        try
        {
            string constr = $"server={host};port={port};database={database};user={username};password={pwd};";
            mysql = new MySqlConnection(constr);

            Debug.Log("正在打开数据库连接...");
            mysql.Open();

            if (mysql.State == System.Data.ConnectionState.Open)
            {
                Debug.Log("数据库连接成功");

                // 修复SQL语法错误
                using (var cmd = new MySqlCommand("SELECT 1 FROM tect LIMIT 1", mysql))
                {
                    var result = cmd.ExecuteScalar();
                    Debug.Log($"连接测试成功: {result}");
                }
            }
            else
            {
                Debug.LogError($"连接状态异常: {mysql.State}");
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"连接失败: {ex.Message}");
            Debug.LogError($"堆栈跟踪: {ex.StackTrace}");
        }
    }

    public void Readdata(int readId)
    {
        Debug.Log($"开始读取数据，id={readId}");

        // 检查连接状态
        if (mysql == null)
        {
            Debug.LogError("数据库连接对象为null");
            TryConnect();
            return;
        }

        if (mysql.State != System.Data.ConnectionState.Open)
        {
            Debug.LogError($"数据库连接未打开，当前状态: {mysql.State}");
            TryConnect();

            // 再次检查
            if (mysql.State != System.Data.ConnectionState.Open)
            {
                Debug.LogError("重新连接失败，无法读取数据");
                return;
            }
        }

        string query = "SELECT test, select1, select2, select3, select4, answer FROM tect WHERE id = @id";

        try
        {
            using (MySqlCommand command = new MySqlCommand(query, mysql))
            {
                command.Parameters.AddWithValue("@id", readId);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        test = reader["test"]?.ToString() ?? "";
                        select1 = reader["select1"]?.ToString() ?? "";
                        select2 = reader["select2"]?.ToString() ?? "";
                        select3 = reader["select3"]?.ToString() ?? "";
                        select4 = reader["select4"]?.ToString() ?? "";
                        answer = reader["answer"]?.ToString() ?? "";

                        Debug.Log($"成功读取数据: test={test}");
                    }
                    else
                    {
                        Debug.LogWarning($"未找到id={readId}的数据");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"读取数据时出错: {ex.Message}");
            Debug.LogError($"堆栈跟踪: {ex.StackTrace}");
        }
    }

    public void Ontext()
    {
        // 添加空值检查
        Transform textChild = transform.Find("tect/question");
        if (textChild == null)
        {
            Debug.LogError("未找到question");
            return;
        }

        Transform textChildbutton1 = transform.Find("tect/Button (Legacy)");
        Transform textChildbutton2 = transform.Find("tect/Button (Legacy) (1)");
        Transform textChildbutton3 = transform.Find("tect/Button (Legacy) (2)");
        Transform textChildbutton4 = transform.Find("tect/Button (Legacy) (3)");

        // 检查所有按钮是否存在
        if (textChildbutton1 == null || textChildbutton2 == null ||
            textChildbutton3 == null || textChildbutton4 == null)
        {
            Debug.LogError("未找到所有按钮");
            return;
        }

        Transform Text1 = textChildbutton1.Find("select1");
        Transform Text2 = textChildbutton2.Find("select2");
        Transform Text3 = textChildbutton3.Find("select3");
        Transform Text4 = textChildbutton4.Find("select4");

        // 检查所有文本组件是否存在
        if (Text1 == null || Text2 == null || Text3 == null || Text4 == null)
        {
            Debug.LogError("未找到按钮文本组件");
            return;
        }

        Text test_text = textChild.GetComponent<Text>();
        Text button1_text = Text1.GetComponent<Text>();
        Text button2_text = Text2.GetComponent<Text>();
        Text button3_text = Text3.GetComponent<Text>();
        Text button4_text = Text4.GetComponent<Text>();

        // 检查所有Text组件是否存在
        if (test_text == null || button1_text == null || button2_text == null ||
            button3_text == null || button4_text == null)
        {
            Debug.LogError("未找到Text组件");
            return;
        }

        // 更新文本内容
        test_text.text = test ?? "无内容";
        button1_text.text = select1 ?? "选项1";
        button2_text.text = select2 ?? "选项2";
        button3_text.text = select3 ?? "选项3";
        button4_text.text = select4 ?? "选项4";

        Debug.Log("文本更新完成");
    }

    private void OnDestroy()
    {
        if (mysql != null)
        {
            if (mysql.State == System.Data.ConnectionState.Open)
            {
                mysql.Close();
                Debug.Log("数据库连接已关闭");
            }
            mysql.Dispose();
        }
    }



}