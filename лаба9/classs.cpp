#include "Header.h"


Employee::Employee(const char* Full_name_, const char* company_, const char* job_title_, int salary_, int experience_) {
	this->Full_name = new char[strlen(Full_name_) + 1];
	strcpy(this->Full_name, Full_name_);
	this->company = new char[strlen(company_) + 1];
	strcpy(this->company, company_);
	this->job_title = new char[strlen(job_title_) + 1];
	strcpy(this->job_title, job_title_);
	salary = salary_;
	experience = experience_;
}

Employee::Employee(const Employee* obj) {

	this->Full_name = new char[strlen(obj->Full_name) + 1];
	strcpy(this->Full_name, obj->Full_name);
	this->company = new char[strlen(obj->company) + 1];
	strcpy(this->company, obj->company);
	this->job_title = new char[strlen(obj->job_title) + 1];
	strcpy(this->job_title, obj->job_title);
	salary = obj->salary;
	experience = obj->experience;

}

Employee::~Employee() {

	if (Full_name != nullptr) {
		delete[] Full_name;
		Full_name = nullptr;
	}
	if (company != nullptr) {
		delete[] company;
		company = nullptr;
	}
	if (job_title != nullptr) {
		delete[] job_title;
		job_title = nullptr;
	}
}

void Employee::Input() {

	if (Full_name != nullptr) delete[] Full_name;
	if (company != nullptr) delete[] company;
	if (job_title != nullptr) delete[] job_title;


	char* str = new char[100];

	cout << "Введите Фамилию" << endl;
	cin >> str;
	Full_name = new char[strlen(str) + 1];
	strcpy(Full_name, str);

	cout << "Компанию" << endl;
	cin >> str;
	company = new char[strlen(str) + 1];
	strcpy(company, str);

	cout << "Должность" << endl;
	cin >> str;
	job_title = new char[strlen(str) + 1];
	strcpy(job_title, str);

	cout << "Зарплату" << endl;
	cin >> salary;
	cout << "Опыт" << endl;
	cin >> experience;
}

void Employee::Output() const {
	cout << "ФИО: " << Full_name << endl;
	cout << "предприятие: " << company << endl;
	cout << "должность: " << salary << endl;
	cout << "зарплата: " << experience << endl;
	cout << "стаж: " << job_title << endl;
}

ostream& operator << (ostream& os, const Employee* obj)
{
	return os << "ФИО: " << obj->Full_name << "\nпредприятие: " << obj->company << "\nдолжность: " << obj->salary << "\nзарплата: " << obj->experience << "\nстаж: " << obj->job_title << "\n";
}

