Create database GrifindoLanka_Toys;
use GrifindoLanka_Toys;

create table Login_Details
(Username varchar(30) primary key ,
User_Password varchar(10) Not null);

Create table Employee_Details
(Emp_ID int primary key,
Emp_Name varchar(30) not null,
Emp_Address varchar(60) not null,
Gender varchar(10) not null,
Job varchar(60) not null,
Roaster_Start_Time float not null,
Roaster_End_Time float not null,
Joined_Date date not null);

Create table Leave_Details
(Emp_ID int foreign key references Employee_Details(Emp_ID),
Leave_type varchar (30) primary key,
no_of_days  int)

create table Employee_Leave
(Leave_ID int primary key,
Emp_ID int foreign key references Employee_Details(Emp_ID),
Leave_Type varchar(30) foreign key references Leave_Details(Leave_type),
StartDate date,
EndDate date,
Leave_Status Varchar(30))





