#include<stdio.h>
int Time[] = { 11,22,33 };
int* Gettime(void) {
	return Time;
}
int main(void) {
	int* pt;
	pt = Gettime();
	printf("pt[1]=%d\n", pt[1]);
	printf("pt[2]=%d\n", pt[2]);
	printf("pt[3]=%d\n", pt[3]);
	return o;
}