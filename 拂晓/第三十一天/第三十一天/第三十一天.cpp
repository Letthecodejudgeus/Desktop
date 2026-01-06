
#include <iostream>
#include<stdlib.h>
#include<sched.h>
#include<unistd.h>
#include<string.h>
#include<unistd.h>

	pthread
		ret = pthread_attr_setdetachstate(&attr, detachstate:PTHREAD_CREATE_DETACHED);
	void* task(void* arg) { return void(*)42; }
	int main() {
		pthread_t tt;
		void* ret;
		pthread_create(&t, NULL, task, NULL);
		pthread_join(t, &ret);
		printf("Result:%ld\n", (long)ret)
	}











}