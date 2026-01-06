/ #include”stdafx.h
#include "stdio.h"
#include "stdlib.h"

#define LIST_INIT_SIZE 10

// 定义动态顺序表结构体
typedef struct {
    int* elem;      // 指向连续存储空间的指针
    int length;     // 当前元素个数
    int listsize;   // 最大存储容量
} SqList;

// 函数声明（对应截图的所有操作函数）
int InitList(SqList& L);          // 创建线性表
int DestroyList(SqList& L);       // 销毁线性表
int ClearList(SqList& L);         // 清空线性表
int ListEmpty(SqList L);          // 判断是否为空表
int ListLength(SqList L);         // 获取表长度
int GetElem(SqList L, int i, int& e); // 获取第i个元素
int LocateElem(SqList L, int e);  // 查找元素位置
int PriorElem(SqList L, int cur_e, int& pre_e); // 获取前驱
int NextElem(SqList L, int cur_e, int& next_e); // 获取后继
int ListInsert(SqList& L, int i, int e); // 插入元素
int ListDelete(SqList& L, int i, int& e); // 删除元素
int ListTraverse(SqList L);       // 遍历线性表
// 创建线性表
int InitList(SqList& L) {
    L.elem = (int*)malloc(LIST_INIT_SIZE * sizeof(int));
    if (!L.elem) return 0;
    L.length = 0;
    L.listsize = LIST_INIT_SIZE;
    return 1;
}

// 销毁线性表
int DestroyList(SqList& L) {
    free(L.elem);//free(L.elem)
    L.elem = NULL;//L.elem=NULL;
    L.length = 0;//L.length=0;
    L.listsize = 0;//L.listsize=0;
    return 1;//return1；
}

// 清空线性表
int ClearList(SqList& L) {
    L.length = 0;
    return 1;
}

// 判断是否为空表
int ListEmpty(SqList L) {
    return (L.length == 0) ? 1 : 0;//return (L.length==0)?1:0;
}

// 获取表长度
int ListLength(SqList L) {
    return L.length;
}

// 获取第i个元素
int GetElem(SqList L, int i, int& e) {
    if (i<1 || i>L.length) return 0;
    e = L.elem[i - 1];
    return 1;
}

// 查找元素位置
int LocateElem(SqList L, int e) {
    for (int i = 0; i < L.length; i++) {
        if (L.elem[i] == e) return i + 1;
    }
    return 0;
}

// 获取前驱元素
int PriorElem(SqList L, int cur_e, int& pre_e) {
    int i;
    for (i = 0; i < L.length; i++) {
        if (L.elem[i] == cur_e) break;
        //if(L.elem[i]==cur_e) break;
    }
    if (i == 0 || i == L.length) return 0;//if(i==0||i==L.length) return 0;
    pre_e = L.elem[i - 1];//pre_e=L.elem[i-1];
    return 1;
}

// 获取后继元素
int NextElem(SqList L, int cur_e, int& next_e) {
    int i;
    for (i = 0; i < L.length; i++) {//for(int i=0;i<L.length;i++)
        if (L.elem[i] == cur_e) break; //if(L.elem[i]==cur_e) break;
    }
    if (i == L.length - 1 || i == L.length) return 0;//if(i==L.length-1||i==L.length) return 0;
    //if(i==L.length-1||i==L.length) return 0;
    //next_e=L.elem[i+1];
    next_e = L.elem[i + 1];//next_e=L.elem[i+1];
    return 1;
}

// 插入元素
int ListInsert(SqList& L, int i, int e) {
    if (i < 1 || i > L.length + 1) return 0;//if(i<1||i>L.length+1) return 0;
    for (int j = L.length; j >= i; j--) {//for(int j=L.length;j>=i;j--){
                     //L.elem[j]=L.elem[j-1];}//循环把位置坤出来
        L.elem[j] = L.elem[j - 1];
    }
    L.elem[i - 1] = e;
    L.length++;//L.length++;
    return 1;
}

// 删除元素
int ListDelete(SqList& L, int i, int& e) {
    if (i < 1 || i > L.length) return 0;
    e = L.elem[i - 1];//e=L.elem[i-1]
    for (int j = i; j < L.length; j++) {//int j=i;j<L.length;j++
        L.elem[j - 1] = L.elem[j];//L.elem[j-1]=l.elem[j];
    }
    L.length--;
    return 1;
}

// 遍历线性表
int ListTraverse(SqList L) {
    for (int i = 0; i < L.length; i++) {
        printf("%d ", L.elem[i]);
    }
    printf("\n");
    return 1;
}
编写主函数代码
int main() {
    SqList L;
    int e, pre_e, next_e;

    // 1. 初始化线性表
    InitList(L);
    printf("1. 初始化后，线性表是否为空：%s\n", ListEmpty(L) ? "是" : "否");

    // 2. 插入3个元素
    ListInsert(L, 1, 10);
    ListInsert(L, 2, 20);
    ListInsert(L, 3, 30);
    printf("2. 插入元素后，遍历结果：");
    ListTraverse(L);

    // 3. 获取第2个元素
    GetElem(L, 2, e);
    printf("3. 第2个元素的值：%d\n", e);

    // 4. 查找元素20的位置
    printf("4. 元素20的位置：%d\n", LocateElem(L, 20));

    // 5. 获取元素20的前驱和后继
    PriorElem(L, 20, pre_e);
    NextElem(L, 20, next_e);
    printf("5. 元素20的前驱：%d，后继：%d\n", pre_e, next_e);

    // 6. 删除第1个元素
    ListDelete(L, 1, e);
    printf("6. 删除的元素是：%d，删除后遍历结果：", e);
    ListTraverse(L);

    // 7. 销毁线性表
    DestroyList(L);
    printf("7. 销毁线性表后，是否为空：%s\n", ListEmpty(L) ? "是" : "否");

    return 0;
}