// dllmain.cpp : Определяет точку входа для приложения DLL.
#include "pch.h"
#include <iostream>
#include <Windows.h>
#include <conio.h>
#include <stdio.h>
#include <locale.h>
#include <time.h>

BOOL APIENTRY DllMain( HMODULE hModule,
                       DWORD  ul_reason_for_call,
                       LPVOID lpReserved
                     )
{
    switch (ul_reason_for_call)
    {
    case DLL_PROCESS_ATTACH:
    case DLL_THREAD_ATTACH:
    case DLL_THREAD_DETACH:
    case DLL_PROCESS_DETACH:
        break;
    }
    return TRUE;
}

typedef struct qwe {
    int n;
    tm date;
};

extern "C" __declspec(dllexport) void gett(qwe* p)
{
    time_t t1 = time(NULL);
    p->date = *localtime(&t1);
    SYSTEM_INFO sysinfo;
    GetSystemInfo(&sysinfo);
    p->n = sysinfo.dwNumberOfProcessors;
}

typedef struct Self_Employeed {
    int n;
};

typedef struct Businessman {
    wchar_t str[100];
};

typedef struct Translator {
    wchar_t str[100];
};

extern "C" __declspec(dllexport) void print_Self_Employeed(Self_Employeed * p)
{
    printf("Время работы: %d\n", p->n);
}
extern "C" __declspec(dllexport) Self_Employeed scanf_Self_Employeed()
{
    Self_Employeed v;
    scanf("%d", &v.n);
    return v;
}
extern "C" __declspec(dllexport) void print_Businessman(Businessman * p)
{
    printf("Бизнес: %S\n", p->str);
}
extern "C" __declspec(dllexport) Businessman scanf_Businessman()
{
    Businessman v;
    scanf("%ws", &v.str);
    return v;
}
extern "C" __declspec(dllexport) void print_Translator(Translator * p)
{
    printf("Язык: %S\n", p->str);
}
extern "C" __declspec(dllexport) Translator scanf_Translator()
{
    Translator v;
    scanf("%ws", &v.str);
    return v;
}
extern "C" __declspec(dllimport) void print(wchar_t* name);
extern "C" __declspec(dllimport) int scan_int();
extern "C" __declspec(dllimport) void scan_str(wchar_t* t);

void print(wchar_t* name) {
    printf("%ws\n", name);
}
int scan_int() {
    int t;
    scanf("%d", &t);
    return t;
}
void scan_str(wchar_t* t) {
    wchar_t soo[100];
    scanf("%ws", &soo);
    wcscpy(t, soo);
}
