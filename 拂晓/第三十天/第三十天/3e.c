#include<stdio.h>
#include<pthread.h>
#include<unisted.h>
void* thread_func(void* arg) {
	int tid = *(int*)arg;
	for (int i = 0;i < 3;i++) {
		printf(format:"线程:%d,计数:%d\n", tid, i);
		sleep(seconds:1);
	}
	return NULL;
}
int main() {
	pthread_t tids[3];
	int num[3] = { 1,2,3 };
	for (int i = 0;i < 3;i++) {
		if (pthread_create(&tids[i], NULL, thread_func, &nums[i] != 0)) {
			printf(format:"pthread_create error\n");
			return -1;
		}
	}
	for (int i = 0;i < 3;i++) {
		pthread_join(tids[i], NULL);
	}
	printf(format:"所有线程执行完毕");
	return 0;
}