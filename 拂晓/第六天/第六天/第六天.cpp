// 第六天.cpp : 此文件包含 "main" 函数。程序执行将在此处开始并结束。
#include <iostream>
#include <vector>
using namespace std;
int main()
{
    vector<int>v;
    v.push_back(10);
    v.push_back(20);
    v.push_back(30);
    v.push_back(40);
    v.push_back(50);
    //在开头插入5
    v.insert(v.begin(), 5);
    //在末尾插入60
    v.push_back(60);
    v.erase(v.begin()+1);//删除第二个元素
    cout << "下标遍历:";
    for (int i = 0;i < v.size();i++) {
        cout << v[i] << " ";
    }
    cout << endl;
    cout << "范围for:";
    for (int x : v) {
        cout << x << " ";

    }
    cout << endl;
    cout << "迭代器遍历: ";
    for (auto it = v.begin();it != v.end();++it) {
        cout << *it << "";
    }
    cout << endl;
    return 0;
}
