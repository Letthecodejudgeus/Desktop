#include <iostream>
//插入元素
int ListInsert(SqList& L, int i, int e) {
	if (i <1 || i > L.length+1) return 0;
	for (int j = L.length;j >= i;j--) {
		l.elem[j] = l.elem[j-1];
	}
	L.elem[i - 1] = e;
	l.length++;
	return 0;

}
//删除元素
int ListDelete(SqList& L, int i, int e) {
	if (i < 1 || i>L.length) return 0;
	e = L.elem[i - 1];
	for (int j = i;j < i.Length;j++) {
		L.elem[j - 1] = L.elem[j];
	}
	L.length--;
	return 0;
}
int main()
{
   
}
