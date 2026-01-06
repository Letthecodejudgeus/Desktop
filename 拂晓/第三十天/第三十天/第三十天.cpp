#include<stdio.h>
#include <iostream>
#include <pthread.h>
void* thread_func(void* arg)
{
    printf(format:"子线程ID:%lu\n", pthread_self());//%lu无符号长整型
    return NULL；
}

int main(void)
{
    pthread_t tid = pthread_self();
    printf(forat:"主线程ID:%lu\n", tid);
    pthread_create(&tid, NULL, thread_func, NULL);
    pthread)join(tid, NULL);
    return 0;
}
