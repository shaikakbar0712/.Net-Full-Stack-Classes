create database sqlserverDb

use sqlserverDb;

create table Departments(DeptId INT PRIMARY KEY,
						 DeptName VARCHAR(50) NOT NULL);

CREATE TABLE EMPLOYEES(EmpId INT PRIMARY KEY, 
					   EmpName VARCHAR(25) NOT NULL,
					   Email VARCHAR(25) UNIQUE, 
					   Salary DECIMAL(10,2),
					   City VARCHAR(30) DEFAULT 'Banglore',
					   DeptId INT FOREIGN KEY(DeptId) 
					   REFERENCES DEPARTMENTS(DeptId));

INSERT INTO Departments VALUES
					(1004,'LEGAL'),
					(1005,'FINANCE'),
					(1006,'HUMAN RESOURCES'),
					(1007,'ENGINEERING'),
                    (1008,'OPERATIONS'),
					(1009,'CUSTOMER SUPPORT'),
					(1010,'INFORMATION TECHNOLOGY');

					

INSERT INTO EMPLOYEES(EmpId, EmpName, Email, Salary, City, DeptId) VALUES
    (104, 'eK', 'ek@gmail.com', 9476.45, 'vijayawada', 1003),
    (105, 'fK', 'fk@gmail.com', 9376.45, 'pedana', 1004),
    (106, 'gK', 'gk@gmail.com', 9276.45, 'machilipatnam', 1003),
    (107, 'hK', 'hk@gmail.com', 9176.45, DEFAULT, 1005),
    (108, 'iK', 'idk@gmail.com', 9076.45, 'dokiparru', 1006),
    (109, 'jK', 'jk@gmail.com', 9566.45, 'gudlavalleru', 1007),
    (110, 'kK', 'kk@gmail.com', 9556.45, 'gudivada', 1008);


select * from Departments;
select * from EMPLOYEES;


create table Banks(bankId INT PRIMARY KEY,
					bName VARCHAR(25),
					establishDate DATE);

create table Branches(branchId INT PRIMARY KEY,
					  branchName VARCHAR(25),
					  bankId INT FOREIGN KEY(bankId) 
					  REFERENCES Banks(bankId),
					  IFScode VARCHAR(20),
					  manager VARCHAR(20));



	INSERT INTO Banks (bankId, bName, establishDate) VALUES
    (1, 'State Bank of India', '1955-07-01'),
    (2, 'HDFC Bank', '1994-08-01'),
    (3, 'ICICI Bank', '1994-01-05'),
    (4, 'Union Bank of India', '1919-11-11'),
    (5, 'Canara Bank', '1906-07-01');

	INSERT INTO Branches (branchId, branchName, bankId, IFScode, manager) VALUES
    (101, 'Vijayawada Main', 1, 'SBIN0000948', 'Ramesh Kumar'),
    (102, 'Gudivada Branch', 1, 'SBIN0000836', 'Suresh Babu'),
    (103, 'Machilipatnam Branch', 2, 'HDFC0001234', 'Anitha Rao'),
    (104, 'Gudlavalleru Branch', 3, 'ICIC0002345', 'Prakash Varma'),
    (105, 'Pedana Branch', 4, 'UBIN0534567', 'Kavitha Devi');

	INSERT INTO Account (accountNo, holderName, phone, bankId, branchId) VALUES
    (10001, 'Karthik Reddy', '9848012345', 1, 101),
    (10002, 'Lakshmi Narayana', '9848023456', 1, 102),
    (10003, 'Divya Sree', '9848034567', 2, 103),
    (10004, 'Venkatesh Rao', '9848045678', 3, 104),
    (10005, 'Swathi Krishna', '9848056ee789', 4, 105);


--update - modify the records
update Account set phone='8019494525' where accountNo=10006;
update Account set phone='8019492525', holderName='Akbar Shaik' where accountNo=10006;

--delete- removes records
delete from Account where accountNo=10006;
delete from Branches where branchId=105;--got an error for foreign key reference

select * from Banks where establishDate between '1955-07-01' AND '1994-01-05';
--b/w operator
select * from EMPLOYEES where Salary BETWEEN 9076.45 AND 9476.45;

--check whether a value exists in a given list
select * from EMPLOYEES where city IN ('vijayawada','dokiparru');

--check whether a value Not exists in a give list
select * from EMPLOYEES where city NOT IN ('vijayawada','dokiparru');

--like operator used  for pattern matching
   --A% -> Starts with A
   --%a -> ends with a
   --%av% -> Constains AV
   --_A%  -> second char is A
   -- ____ ->exactly 4 characters

select * from EMPLOYEES where EmpName Like '__';

select * from EMPLOYEES where EmpName Like 'f%';
--IS NULL
select * from EMPLOYEES where Salary IS NULL;

--Logical Operators 
		--AND
		--OR
		--NOT
select * from EMPLOYEES where City='vijayawada' or City='gudivada';

select * from EMPLOYEES where NOT City='vijayawada';

--Order By, distinct and top
Select * from EMPLOYEES Order by Salary ASC;
Select * from EMPLOYEES Order by Salary DESC;
--Distincct -> to fetch unique elements

Select Distinct City from EMPLOYEES;

--left join
select a.accountNo, a.holderName,a.phone,b.bname
from Banks b
LEFT JOIN Account a
ON a.bankId=b.bankId;

--right join
select a.accountNo, a.holderName,a.phone,b.bname
from Banks b
RIGHT JOIN Account a
ON a.bankId=b.bankId;


--CROSS JOIN -> returns the cartesian product of two tables
select a.accountNo, a.holderName,a.phone,b.bname
from Banks b
CROSS JOIN Account a;

--Projections -> projecting required columns instead of entire table
select accountNo ACCOUNT_NO, holderName HOLDER_NAME, phone as PHONE_NO
from Account;
-- GROUP BY

--select e.City,e.Email,d.DeptName,SUM(e.Salary) as TOTAL_SAL
--from EMPLOYEES e
--inner join Departments d
--ON e.DeptId=d.DeptId
--GROUP BY d.DeptName,e.City,e.Email;

select e.City,d.DeptName,
SUM(e.Salary) as TOTAL_SAL,
AVG(e.Salary) as AVG_SAL,
MAX(e.Salary) as MAX_SAL,
MIN(e.Salary) as MIN_SAL,
COUNT(e.City) as COUNT_OF_EMP
from EMPLOYEES e
inner join Departments d
ON e.DeptId=d.DeptId
GROUP BY d.DeptName,e.City;

-- WAQRD all department names and totsl salary of each department who's depts total salary more than 2lakhs
select d.DeptName,SUM(e.Salary) as TOT_SAL
from EMPLOYEES e
inner join Departments d
ON e.DeptId=d.DeptId
Group by d.DeptName
having SUM(e.Salary)>10000;

--TOP
select TOP 3 *
from EMPLOYEES;

--off set and display number of next records

select * 
from EMPLOYEES
order by EmpName ASC;

select * 
from EMPLOYEES
order by EmpName ASC
offset 5 rows
fetch next 2 rows only;

-- SUB QUERY
SELECT * 
FROM  EMPLOYEES 
Where Salary=(
	SELECT MAX(Salary) 
	FROM EMPLOYEES 
	WHERE Salary <(
			SELECT MAX(Salary) 
			FROM EMPLOYEES
			));


	CREATE table Students(stdId int,name varchar(25),rollNo varchar(10));
--Clustered Index
CREATE CLUSTERED INDEX IX_stdId
ON Students(stdId);

--drop index
DROP INDEX IXX_stdId ON Students;

--NON CLUSTERED INDEX
CREATE NONCLUSTERED INDEX IXX_stdId
ON Students(stdId);

--composite index
create index IX_name_rollNo
ON Students(name,rollNo);

--select * from EMPLOYEES
--where 

--filter index
create INDEX XI_HIGHSalary
ON EMPLOYEES(Salary)
where DeptId=1003 AND Salary>9000;
--Explain Execution plan
SET SHOWPLAN_TEXT ON;
GO
SELECT * FROM EMPLOYEES
WHERE City = 'PALNADU';
GO
SET SHOWPLAN_TEXT OFF;
GO

--views 
CREATE VIEW AcoountDetails AS
SELECT holderName, phone, bankId
From Account;

--create table candidates(
--id int primary key,
--name varchar(20),

--DROPVINDEX
DROP INDEX IX_stdD ON students;

--address varchar(25),)

BEGIN TRANSACTION
UPDATE EMPLOYEES
SET Salary = Salary+5000
WHERE EmpId=103;
COMMIT;
ROLLBACK;

CREATE TRIGGER trg_SalaryUpdates
ON emp
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO SalaryAudit(empid, oldSalary, newSalary)
    SELECT 
        I.empid,
        D.Salary,
        I.Salary
    FROM inserted I
    INNER JOIN deleted D
        ON I.empid = D.empid
    WHERE I.Salary <> D.Salary;
END;

select * from AcoountDetails;
select * from Banks;
select * from Branches;
select * from Account;




