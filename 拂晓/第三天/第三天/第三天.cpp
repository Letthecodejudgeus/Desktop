// 第三天 : 判断奇偶
#include <iostream>
using namespace std;
void uuu(long long n) {
    if (n % 2 == 0) {
        cout << n << "是偶数" << endl;

    }
    else {
        cout << n << "是奇数" << endl;
    }
}

int main()
{
    long long n;
    cout << "请输入一个数字" << endl;
    
    while (true) {
        cin >> n;
        if (cin.fail()) {
            cout << "请重新输入:";
            cin.clear();                    // 清除错误标志
            cin.ignore(10000, '\n');        // 忽略缓冲区中的非法输入
            continue;

        }
        uuu(n);
        break;
      
        
    }
  
    return 0;
}


