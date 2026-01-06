## Shell脚本语言基本认知

1. 什么是shell脚本

   - shell脚本是包含一系列Linux命令的文本文件，默认的扩展名是.sh，通过shell解释器（bash、sh、zsh）执行，主要是实现命令的批量执行

2. shell脚本的优势

   - 轻量级的工具：无需依赖特殊的环境，所有的Linux都预装了shell解释器
   - 脚本可移植性强：同一脚本可在大多数的Linux发行版（Ubuntu，CentOS）中运行，仅少量需要适配
   - 与系统的深度集成：直接调用Linux的内核功能和系统工具（systemctl,df,ps）,适合系统级的任务

3. shell脚本的基本结构

   ```c
   #!/bin/bash   #指定解释起（必须放在第一行，#！成为释伴，告诉系统采用bash解释器执行）
   :<<COMMENT
   这是注释1
   这是注释2
   COMMENT
   echo "这是测试脚本命令"
   ls4
   ```

  4.shell脚本的创建及执行

- ​	通过vi  或者touch命令创建xxx.sh格式的文件

- ​    通过./xxx.sh

- ​    如果出现权限不够的提示，则有可能是该文件没有x权限，需要通过chmod添加执行权限

  ```c
  touch xxx.sh
  vi xxx.sh
  chmod 777 xxx.sh
  chmod u+x xxx.sh
  ```

-   组合命令创建sh脚本

  ```c
  cat > hello.sh  << EOF
  > #! /bin/bash
  > echo "测试"
  > touch abc.txt
  > ls -l
  > EOF
  //cat把查看的内容输出到hello.sh文件中，查看的内容由<<EOF输入
  ```

  5.补充重定向

- 标准输出重定向
  - ​	>   覆盖目标文件中的内容

  -    \>>   将内容追加到目标文件中（自动换行）

  -    2>   将标准错误覆盖到目标文件中

    ```c
     ls xxx.sh 2>err.txt   //将错误信息覆盖输出到指定文件，正确执行的话不输出
    ```

  -    2>> 将标准错误追加到目标文件中

    ```c
    ls xxx.sh 2>>err.txt   //将错误信息追加输出到指定文件，正确执行的话不输出
    ```

- 标准输入重定向

  - <   将文件内容作为标准输入传递给指定的命令

    ```c
    cat < err.txt
    grep "sh" -n < test.sh    //把文件内容作为数据源输入到前面的命令
    ```

  - << （Here Document） ：指定一个“结束符”，将<<到结束符之间的所有内容作为标准输入，一般默认是EOF，当然你也可以自定义

    ```c
    cat << EOF
    > 123
    > abc
    > 你好啊
    > EOF    //输入结束，把输入的数据都传给了cat
    123   //cat输出的结果
    abc
    你好啊
    ```

  -  <<< (Here String)：后面拼接的是字符串内容

    ```c
    cat  <<< "121打扫打扫"
    grep "1" -n <<< "123"
    ```

  6.变量与参数

  - 变量的定义与使用

    - 区分大小写

    - 禁止使用关键字

    - 弱类型的语言，变量没有类型

      ```c
      name="1.txt"
      cat < $name
      echo $name
      echo "要查看的文件是：$name" //相当于C语言里的格式化输出
      echo "要查看的文件是：${name}txt"  //拼接的内容有干扰是，用{}把变量名标注起来
      echo "$name$height$weight" //连续打印多个变量，相互之间没有影响
      echo '$name$height$weight' //单引号不解析变量内容，按原格式打印
      ```

  - 字符串处理

    - 字符串截取

    ```c
    str="abcdefg"
    echo "${str:2:3}"  //2是截取的开始索引，3是截取的字符个数
    echo "${str:3}"    //从索引3开始截取到字符串结束
    echo "${str: -3}"  //注意：-3前面有空格，代表从右往左截取指定个数的字符
    ```

    - 字符串替换

      ```c
      echo "${str:-3}"   //如果str不存在，则使用默认值3，存在则打印str的值
      ```

    - 删除变量

      ```c
      unset 变量名C
      ```

  - 系统环境变量

    - $HOSTNAME      获取主机名

      ```c
      hostnamectl set-hostname xxx   //把主机名修改为xxx
      reboot
      $HOSTNAME   //xxx
      ```

    - $SHELL  获取系统默认shell解释器

    - $LANG  获取系统语言环境

      ```c
      echo $LANG
      ```

    - $PPID  获取当前进程的父进程

      ```c
      echo $PPID
      ```

      

