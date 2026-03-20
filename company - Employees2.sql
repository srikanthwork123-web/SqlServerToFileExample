create database company
go

use company
go

create table Employees2(
EmpID int,
EmpName nvarchar(max),
Salary decimal)
go

insert into Employees2 values(1, 'Scott', 4000)
insert into Employees2 values(2, 'Allen', 5000)
insert into Employees2 values(3, 'Jones', 6000)
go

