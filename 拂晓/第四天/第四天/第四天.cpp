
#include <iostream>
using namespace std;

int main()
{
    int arr[] = { 11,33,22,44,77,55,99,76 };
    int n = sizeof(arr) / sizeof(arr[0]);
    for (int i = 0;i <n-1;i++) {
        for (int j = 0;j < n - i-1;j++) {
            if (arr[j] > arr[j + 1]) {
                int temp = 0;
                temp = arr[j + 1];
                arr[j + 1] = arr[j];
                arr[j] = temp;
            }
        }
    }
    for (int i = 0;i<n;i++) {
        cout << arr[i] << endl;
    }
    return 0;
}
