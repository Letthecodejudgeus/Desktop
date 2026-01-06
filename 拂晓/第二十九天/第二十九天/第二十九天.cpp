#include<stdio.h>
#include<fcntl.h>
#include<uhistd.h>
#include<errno.h>
#include<string.h>
int main() {
	const char* path = "/home/jiahaox/桌面/xxxx/test.c";
	int fd = open(path, oflag:O_RDONLY);
	if (fd == -1)
	{
		printf(format:"open error:%s\n", strerror(errno));
		return -1;
	}
	char buf[10];
	int rlen = read(fd, buf, nbytes:10);

}