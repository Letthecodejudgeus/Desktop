#include"stdio.h"
#include"stdlib.h"
#define LIST_INIT_SIZE 100
typedef struct
{
int *elem;
int length;
int listsize;
}SqeList;

int initList(SqeList&L)
{
L.elem =(int*)malloc(LIST_INIT_SIZE*SIZEOF(INT));
if(!L.elem)
return o;
L.length =0;
L.listsize =LIST_INIT_SIZE;
return 1;
}

int DestroyList (SqeList&L)
{
free(L.elem );
L.elem =null;
L.length =0;
L.listsize=0;
return 1; 
}

int Clear(SqeList&L)
{
L.length =0;
return 1;
}

int ListEmpty(SqeList&L)
{
if(L.length ==0)
return 1;
else
return 0;
}

int ListLength(SqeList&L)
{
return L.length;
}

int GetElem(SqeList L,int i,int &e)
{
if(i<1||i>L.length )
return 0;
e=L.elem [i-1];
return 1;
}

int LocateElem(SqeList L,int e)
{
int i;
for(i=0;i<L.length ;i++)
if(L.elem [i]==e)
return i+1;
return 0;
}

int PriorElem(SqeList L,int cur_e,int &pre_e)
{
int i;
for(i=0;i<L.length ;i++)
if(L.elem [i]==cur_e)
break
if(i==0||i==L.length )
return 0;
pre_e=L.elem [i-1];
return 1;
}

int NextElem(SqeList L,int cur_e,int &next_e)
{
int i;
for(i=0;i<L.length ;i++)
if(L.elem [i]==cur_e)
break
if(i==L.length -1||i==L.length )
return 0;
next_e=L.elem [i+1];
return 1;
}


int ListInsert(SqeList &L,int i,int e)
{
int j;
if(i<1||i>L.length+1 )
return 0;
for(j=L.length ;j>=i;j--)
L.elem [j]=L.elem [j-1];
L.elem [i-1]=e
L.length++;
return 1;
}

int ListTraverse(SqeList&L,int i,int &e)
{
int j;
if(i<1||i>L.length )
return 0;
e=L.elem [i-1];
for(j=i;j<L.length ;j++)
L.elem [j-1]=L.elem [j];
printf("\n");
return 1;
}

int 