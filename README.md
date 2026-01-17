# PathConverter

A Windows Form application that changes all `\` to `/` in file paths, written in C# using Visual Studio

一个将文件路径内所有的`\`改为`/`的Windows Form应用，使用C#与Visual Studio编写

---

原因是Python文件在写文件路径时，有两种方法：

```py
FilePath1 = "C:\\Users\\file"
FilePath2 = r"C:\Users\file"
FilePath3 = "C:/Users/file"
```

Python里可以使用转义字符`\\`，也可以使用原始字符串`r"\"`，但最方便且各种系统兼容性最好的还是正斜杠`/`

但是Windows系统下，不管直接复制路径，还是使用**Ctrl + Shift + C**快捷键复制下来的文件路径，都是反斜杠格式的

因此写出这个应用，在写Python代码时，可以快速复制并格式化文件路径
