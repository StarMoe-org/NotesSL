using MessagePack;
using MessagePack.Internal;

// 原程序集自带的标注，反编译时没有导出：MessagePack 靠它找到本程序集预先生成的格式化代码。
// 没有它时 Mono 会临时生成代码代替，IL2CPP（安卓）不能，读写设置会报错。
[assembly: GeneratedAssemblyMessagePackResolver(typeof(GeneratedMessagePackResolver), 3, 1)]
