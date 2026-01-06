#include <stdio.h>
#include <stdlib.h>
#include <pthread.h>
#include <sched.h>  //跟线程调度策略相关
#include <unistd.h>  //sleep等睡眠函数
#include <string.h>

void* thread_task(void* arg) {
    pthread_t  tid = pthread_self();
    int policy;//保存线程调度策略
    struct sched_param param;//存储线程优先级
    int res = pthread_getschedparam(tid, &policy, &param);//获取指定线程的策略和优先级信息
    if (res != 0) {
        perror("pthread_getschedparam failed!\n");
        return NULL;//pthread_exit();
    }
    printf("子线程ID：%lu\n", tid);
    printf("调度策略：");
    switch (policy) {
    case SCHED_OTHER:
        printf("SCHED_OTHER 非实时\n");
        break;
    case SCHED_RR:
        printf("SCHED_RR 实时，轮转法\n");
        break;
    case SCHED_FIFO:
        printf("SCHED_FIFO 实时，先入先出\n");
        break;
    }
    printf("线程的优先级：%d\n", param.sched_priority);
    printf("子线程开始执行任务!");
    sleep(2);
    printf("子线程任务结束！");
    return NULL;

}

int main() {
    pthread_attr_t attr;//用于存储线程属性（分离状态，调度策略）
    pthread_t tid;//用于存储线程ID
    int ret;//用来存储函数执行结果
    //给属性结构体初始化，必须初始化才能赋值，初始化后属性是默认值
    ret = pthread_attr_init(&attr);

    if (ret != 0) {
        perror("pthread_attr_init failed");
        return -1;
    }
    //设置分离状态为PTHREAD_CREATE_DETACHED（分离状态，不可以使用join函数同步）
    ret = pthread_attr_setdetachstate(&attr, PTHREAD_CREATE_DETACHED);
    printf("打印属性对象中的信息：%d %d\n", attr.__align, attr.__size);
    if (ret != 0) {
        perror("pthread_attr_setdetachstate failed\n");
        return -2;
    }

    //设置分离状态为PTHREAD_CREATE_JOINABLE（非分离状态，可以使用join函数同步）
    //根上面的分离状态的设置不能同时执行
    ret = pthread_attr_setdetachstate(&attr, PTHREAD_CREATE_JOINABLE);
    if (ret != 0) {
        perror("pthread_attr_setdetachstate failed\n");
        return -2;
    }
    //设置线程调度策略 SCHED_OTHER 默认  SCHED_RR  实时，轮转法   SCHED_FIFO 实时，先入先出
    ret = pthread_attr_setschedpolicy(&attr, SCHED_RR);
    if (ret != 0) {
        perror("pthread_attr_setschedpolicy failed\n");
        return -3;
    }
    //设置调度属性的继承方式：PTHREAD_EXPLICIT_SCHED 表示不继承主线程的调度属性
    ret = pthread_attr_setinheritsched(&attr, PTHREAD_EXPLICIT_SCHED);
    if (ret != 0) {
        perror("pthread_attr_setinheritsched failed\n");
        return -4;
    }

}