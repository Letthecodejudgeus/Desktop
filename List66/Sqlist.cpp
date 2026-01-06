#include <stdio.h>
#include <stdlib.h>

#define MAXSIZE 100  // 顺序表最大长度

// 定义顺序表结构
typedef struct {
    int data[MAXSIZE];  // 存储元素的数组
    int length;         // 当前表长
} SqList;

// 创建顺序表（从键盘输入）
void CreateSqList(SqList *L) {
    int i, n;
    printf("请输入要排序的元素个数（<= %d）: ", MAXSIZE);
    scanf("%d", &n);
    if (n <= 0 || n > MAXSIZE) {
        printf("输入非法！默认创建5个元素。\n");
        n = 5;
    }
    L->length = n;
    printf("请输入 %d 个整数:\n", n);
    for (i = 0; i < n; i++) {
        scanf("%d", &L->data[i]);
    }
}

// 打印顺序表
void PrintSqList(SqList L) {
    int i;
    for (i = 0; i < L.length; i++) {
        printf("%d ", L.data[i]);
    }
    printf("\n");
}

// 直接插入排序
void InsertionSort(SqList *L) {
    int i, j, temp;
    for (i = 1; i < L->length; i++) {
        temp = L->data[i];  // 待插入元素
        j = i - 1;
        // 向后移动大于temp的元素
        while (j >= 0 && L->data[j] > temp) {
            L->data[j + 1] = L->data[j];
            j--;
        }
        L->data[j + 1] = temp;  // 插入到正确位置
    }
}

// 起泡排序（冒泡排序）
void BubbleSort(SqList *L) {
    int i, j, temp;
    int swapped;
    for (i = 0; i < L->length - 1; i++) {
        swapped = 0;
        for (j = 0; j < L->length - 1 - i; j++) {
            if (L->data[j] > L->data[j + 1]) {
                // 交换
                temp = L->data[j];
                L->data[j] = L->data[j + 1];
                L->data[j + 1] = temp;
                swapped = 1;
            }
        }
        if (!swapped) break; // 优化：若一趟无交换，已有序
    }
}

// 简单选择排序
void SelectionSort(SqList *L) {
    int i, j, minIndex, temp;
    for (i = 0; i < L->length - 1; i++) {
        minIndex = i;
        // 找出 i 到末尾的最小值下标
        for (j = i + 1; j < L->length; j++) {
            if (L->data[j] < L->data[minIndex]) {
                minIndex = j;
            }
        }
        // 交换
        if (minIndex != i) {
            temp = L->data[i];
            L->data[i] = L->data[minIndex];
            L->data[minIndex] = temp;
        }
    }
}

// 主函数
int main() {
    SqList L1, L2, L3;

    // 创建原始顺序表（用户输入）
    CreateSqList(&L1);

    // 复制三份用于不同排序（避免互相影响）
    L2 = L1;
    L3 = L1;

    printf("\n原始序列: ");
    PrintSqList(L1);

    // 直接插入排序
    InsertionSort(&L1);
    printf("直接插入排序结果: ");
    PrintSqList(L1);

    // 起泡排序
    BubbleSort(&L2);
    printf("起泡排序结果:     ");
    PrintSqList(L2);

    // 简单选择排序
    SelectionSort(&L3);
    printf("简单选择排序结果: ");
    PrintSqList(L3);

    return 0;
}