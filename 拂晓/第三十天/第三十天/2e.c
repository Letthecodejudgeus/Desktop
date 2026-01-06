#include<stdio.h>
#include<pthread.h>
#include<unisted.h>

void* count_func(void* arg) {
	int* max_num = (int*)arg;
	for(int i=0;i<*max_num;i++)
	{
		printf(format:"子线程计数:%d\n", i);
		sleep(seconds:1);//
		int* max_num = (int*)arg;

	}
}
int main(void)
{
	pthread_t tid;
	int max = 5;
	int ret = pthread_create(&tid, NULL, count_func, &max);//创建并启动线程
	if (ret != 0) {
		printf(format:"pthread_create failed\n");
		return -1;
	}
	for (int i = 0;i < 3;i++) {
		printf(format:"主线程计数:%d\n", i);
		sleep(seconds:2);
	}
	pthread_join(tid, NULL);
	printf(format:"所有线程执行结束!\n");
	return 0;
}