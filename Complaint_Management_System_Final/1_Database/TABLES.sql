CREATE DATABASE Complaint_Management_System
GO

USE Complaint_Management_System
GO

CREATE TABLE Users(
    user_id INT IDENTITY(1,1) PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    password VARCHAR(100) NOT NULL,
    full_name VARCHAR(100) NOT NULL,
    email VARCHAR(100),
    contact_no VARCHAR(20),
    role VARCHAR(20) NOT NULL,
    is_active BIT DEFAULT 1,
    created_at DATETIME DEFAULT GETDATE()
)

CREATE TABLE Staff(
    staff_id INT IDENTITY(1,1) PRIMARY KEY,
    user_id INT NOT NULL,
    department VARCHAR(100),
    position VARCHAR(100),
    is_active BIT DEFAULT 1,
    created_at DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (user_id) REFERENCES Users(user_id)
)

CREATE TABLE Categories(
    category_id INT IDENTITY(1,1) PRIMARY KEY,
    category_name VARCHAR(100) NOT NULL,
    description VARCHAR(255),
    is_active BIT DEFAULT 1
)

CREATE TABLE Statuses(
    status_id INT IDENTITY(1,1) PRIMARY KEY,
    status_name VARCHAR(50) NOT NULL,
    description VARCHAR(255),
    is_active BIT DEFAULT 1
)

CREATE TABLE Priorities(
    priority_id INT IDENTITY(1,1) PRIMARY KEY,
    priority_name VARCHAR(50) NOT NULL,
    level INT NOT NULL,
    description VARCHAR(255),
    is_active BIT DEFAULT 1
)

CREATE TABLE Complaints(
    complaint_id INT IDENTITY(1,1) PRIMARY KEY,
    user_id INT NOT NULL,
    category_id INT NOT NULL,
    status_id INT NOT NULL,
    title VARCHAR(150) NOT NULL,
    description VARCHAR(MAX) NOT NULL,
    created_at DATETIME DEFAULT GETDATE(),
    updated_at DATETIME DEFAULT GETDATE(),
    is_active BIT DEFAULT 1,
    FOREIGN KEY (user_id) REFERENCES Users(user_id),
    FOREIGN KEY (category_id) REFERENCES Categories(category_id),
    FOREIGN KEY (status_id) REFERENCES Statuses(status_id)
)

CREATE TABLE Assignments(
    assignment_id INT IDENTITY(1,1) PRIMARY KEY,
    complaint_id INT NOT NULL,
    staff_id INT NOT NULL,
    priority_id INT NOT NULL,
    assigned_at DATETIME DEFAULT GETDATE(),
    remarks VARCHAR(255),
    is_active BIT DEFAULT 1,
    FOREIGN KEY (complaint_id) REFERENCES Complaints(complaint_id),
    FOREIGN KEY (staff_id) REFERENCES Staff(staff_id),
    FOREIGN KEY (priority_id) REFERENCES Priorities(priority_id)
)

CREATE TABLE Complaint_Status_History(
    history_id INT IDENTITY(1,1) PRIMARY KEY,
    complaint_id INT NOT NULL,
    status_id INT NOT NULL,
    changed_by INT NOT NULL,
    changed_at DATETIME DEFAULT GETDATE(),
    remarks VARCHAR(255),
    FOREIGN KEY (complaint_id) REFERENCES Complaints(complaint_id),
    FOREIGN KEY (status_id) REFERENCES Statuses(status_id),
    FOREIGN KEY (changed_by) REFERENCES Users(user_id)
)

INSERT INTO Users(username, password, full_name, email, contact_no, role, is_active)
VALUES
('admin01','12345','Ali Khan','ali@gmail.com','03001234567','Admin',1),
('admin02','12345','Ahmed Raza','ahmed@gmail.com','03001234568','Admin',1),
('user01','12345','Hassan Ali','hassan@gmail.com','03001234569','Customer',1),
('user02','12345','Usman Khan','usman@gmail.com','03001234570','Customer',1),
('user03','12345','Bilal Ahmed','bilal@gmail.com','03001234571','Customer',1),
('user04','12345','Hamza Malik','hamza@gmail.com','03001234572','Customer',1),
('user05','12345','Saad Ali','saad@gmail.com','03001234573','Customer',1),
('user06','12345','Ahsan Raza','ahsan@gmail.com','03001234574','Customer',1),
('user07','12345','Fahad Khan','fahad@gmail.com','03001234575','Customer',1),
('user08','12345','Danish Ahmed','danish@gmail.com','03001234576','Customer',1),
('staff01','12345','Usman Shah','usman.shah@gmail.com','03001234577','Staff',1),
('staff02','12345','Kamran Ali','kamran@gmail.com','03001234578','Staff',1),
('staff03','12345','Noman Khan','noman@gmail.com','03001234579','Staff',1),
('staff04','12345','Arslan Ahmed','arslan@gmail.com','03001234580','Staff',1),
('staff05','12345','Waqas Malik','waqas@gmail.com','03001234581','Staff',1),
('staff06','12345','Zain Raza','zain@gmail.com','03001234582','Staff',1),
('staff07','12345','Talha Ali','talha@gmail.com','03001234583','Staff',1),
('staff08','12345','Shahzaib Khan','shahzaib@gmail.com','03001234584','Staff',1),
('staff09','12345','Muneeb Ahmed','muneeb@gmail.com','03001234585','Staff',1),
('staff10','12345','Haris Malik','haris@gmail.com','03001234586','Staff',1)

INSERT INTO Staff(user_id, department, position, is_active)
VALUES
(11,'IT','IT Support Officer',1),
(12,'IT','System Administrator',1),
(13,'Maintenance','Maintenance Officer',1),
(14,'Electrical','Electrical Technician',1),
(15,'Transport','Transport Officer',1),
(16,'Security','Security Officer',1),
(17,'Accounts','Accounts Officer',1),
(18,'Administration','Administrative Officer',1),
(19,'Customer Service','Customer Service Officer',1),
(20,'IT','Technical Support Officer',1)

INSERT INTO Categories(category_name, description, is_active)
VALUES
('Internet','Internet and connectivity complaints',1),
('Electricity','Electricity related complaints',1),
('Water','Water supply complaints',1),
('Gas','Gas supply complaints',1),
('Transport','Transport related complaints',1),
('Security','Security related complaints',1),
('Maintenance','Building maintenance complaints',1),
('Cleanliness','Cleaning related complaints',1),
('Accounts','Accounts and billing complaints',1),
('IT Support','Computer and technical complaints',1),
('Staff Behavior','Staff behavior complaints',1),
('Facilities','Facility related complaints',1),
('Parking','Parking related complaints',1),
('Noise','Noise related complaints',1),
('Furniture','Furniture related complaints',1),
('Air Conditioning','AC and cooling complaints',1),
('Heating','Heating related complaints',1),
('Lighting','Lighting complaints',1),
('Communication','Communication related complaints',1),
('Other','Other general complaints',1)

INSERT INTO Statuses(status_name, description, is_active)
VALUES
('Pending','Complaint has been submitted',1),
('Submitted','Complaint has been received',1),
('Under Review','Complaint is being reviewed',1),
('Assigned','Complaint has been assigned',1),
('In Progress','Complaint is currently being handled',1),
('Investigating','Complaint is under investigation',1),
('Waiting','Waiting for additional information',1),
('On Hold','Complaint temporarily on hold',1),
('Escalated','Complaint has been escalated',1),
('Forwarded','Complaint forwarded to another department',1),
('Reopened','Previously closed complaint reopened',1),
('Awaiting Approval','Waiting for approval',1),
('Awaiting Response','Waiting for response',1),
('Scheduled','Resolution has been scheduled',1),
('Partially Resolved','Part of the complaint has been resolved',1),
('Resolved','Complaint has been resolved',1),
('Closed','Complaint has been closed',1),
('Rejected','Complaint has been rejected',1),
('Cancelled','Complaint has been cancelled',1),
('Archived','Complaint has been archived',1)

INSERT INTO Priorities(priority_name, level, description, is_active)
VALUES
('Very Low',1,'Very low priority complaint',1),
('Low',2,'Low priority complaint',1),
('Low Normal',3,'Slightly below normal priority',1),
('Normal',4,'Normal priority complaint',1),
('Normal Plus',5,'Slightly above normal priority',1),
('Medium Low',6,'Medium-low priority',1),
('Medium',7,'Medium priority complaint',1),
('Medium High',8,'Medium-high priority',1),
('High',9,'High priority complaint',1),
('High Plus',10,'Very high priority',1),
('Urgent',11,'Urgent complaint',1),
('Very Urgent',12,'Very urgent complaint',1),
('Critical',13,'Critical complaint',1),
('Critical Plus',14,'Extremely critical complaint',1),
('Emergency',15,'Emergency complaint',1),
('Emergency Plus',16,'Very serious emergency',1),
('Immediate',17,'Requires immediate attention',1),
('Immediate Plus',18,'Requires very immediate attention',1),
('Severe',19,'Severe complaint',1),
('Extreme',20,'Extreme priority complaint',1)

INSERT INTO Complaints(user_id, category_id, status_id, title, description, is_active)
VALUES
(3,1,1,'Internet Not Working','Internet connection is not working properly',1),
(4,2,5,'Power Failure','Electricity supply has been interrupted',1),
(5,3,3,'Water Supply Issue','Water supply is not available',1),
(6,4,4,'Gas Pressure Problem','Gas pressure is very low',1),
(7,5,2,'Transport Delay','Transport service is delayed',1),
(8,6,5,'Security Issue','Security problem reported in the building',1),
(9,7,6,'Maintenance Required','Maintenance work is required',1),
(10,8,16,'Cleaning Complaint','Area requires proper cleaning',1),
(3,9,1,'Billing Problem','Incorrect amount appears on the bill',1),
(4,10,5,'Computer Problem','Computer system is not working',1),
(5,11,3,'Staff Behavior','Complaint regarding staff behavior',1),
(6,12,4,'Facility Problem','Facility requires attention',1),
(7,13,2,'Parking Issue','Parking space problem reported',1),
(8,14,5,'Noise Complaint','Excessive noise has been reported',1),
(9,15,6,'Furniture Damage','Damaged furniture has been reported',1),
(10,16,1,'AC Not Working','Air conditioner is not working',1),
(3,17,7,'Heating Problem','Heating system is not working',1),
(4,18,16,'Light Problem','Lights are not working properly',1),
(5,19,3,'Communication Issue','Communication problem reported',1),
(6,20,1,'General Complaint','General complaint submitted',1)

INSERT INTO Assignments(complaint_id, staff_id, priority_id, remarks, is_active)
VALUES
(1,1,9,'Assigned to IT support',1),
(2,2,13,'Assigned to system administrator',1),
(3,3,7,'Assigned to maintenance',1),
(4,4,9,'Assigned to electrical technician',1),
(5,5,5,'Assigned to transport officer',1),
(6,6,13,'Assigned to security officer',1),
(7,3,8,'Assigned to maintenance officer',1),
(8,9,4,'Assigned to customer service',1),
(9,7,10,'Assigned to accounts officer',1),
(10,10,9,'Assigned to technical support',1),
(11,8,7,'Assigned to administration',1),
(12,3,6,'Assigned to maintenance',1),
(13,5,5,'Assigned to transport officer',1),
(14,6,8,'Assigned to security officer',1),
(15,3,4,'Assigned to maintenance',1),
(16,1,11,'Assigned to IT support',1),
(17,3,6,'Assigned to maintenance',1),
(18,4,7,'Assigned to electrical technician',1),
(19,8,5,'Assigned to administration',1),
(20,9,3,'Assigned to customer service',1)

INSERT INTO Complaint_Status_History(complaint_id, status_id, changed_by, remarks)
VALUES
(1,1,3,'Complaint submitted'),
(2,5,12,'Complaint assigned and processing started'),
(3,3,13,'Complaint is under review'),
(4,4,14,'Complaint assigned to staff'),
(5,2,15,'Complaint received'),
(6,5,16,'Complaint processing started'),
(7,6,13,'Complaint investigation started'),
(8,16,19,'Complaint resolved'),
(9,1,3,'Complaint submitted'),
(10,5,20,'Technical work started'),
(11,3,18,'Complaint under review'),
(12,4,13,'Complaint assigned'),
(13,2,15,'Complaint received'),
(14,5,16,'Complaint processing started'),
(15,6,13,'Investigation started'),
(16,1,10,'Complaint submitted'),
(17,7,13,'Waiting for additional information'),
(18,16,14,'Complaint resolved'),
(19,3,18,'Complaint under review'),
(20,1,6,'Complaint submitted')
