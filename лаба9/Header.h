#pragma once
#define _CRT_SECURE_NO_WARNINGS
using namespace std;
#include <windows.h>
#include <iostream>
#include <conio.h>
#include <stdio.h>

class Employee {
private:
	int salary;

protected:
	char* job_title;


public:
	int experience;
	char* company;
	char* Full_name;

	Employee(const char* Full_name_ = "None", const char* company_ = "None", \
		const char* job_title_ = "None", int salary_ = 30000, int experience_ = 5);
	Employee(const Employee* obj);
	virtual ~Employee();

	virtual void Input();
	virtual void Output() const;
	friend ostream& operator << (ostream& os, const Employee* obj);
};