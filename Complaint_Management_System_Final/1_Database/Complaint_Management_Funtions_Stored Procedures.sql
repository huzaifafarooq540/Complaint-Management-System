use Complaint_Management_System
GO

create or alter procedure usp_LoginUser
    @username varchar(50), @password varchar(100)
as
begin
    set nocount on
    if isnull(@username,'') = '' or isnull(@password,'') = ''
    begin raiserror('Username and password are required.', 16, 1); return end
    if exists (select 1 from Users where username=@username and password=@password and is_active=1)
        select user_id, username, full_name, role, 'Login successful.' as Message
        from Users where username=@username and password=@password and is_active=1
    else
        raiserror('Invalid username/password or inactive account.', 16, 1)
end
GO

create or alter procedure usp_AddUser
    @username varchar(50), @password varchar(100), @full_name varchar(100),
    @email varchar(100), @contact_no varchar(20), @role varchar(20)
as
begin
    set nocount on
    if isnull(@username,'') = '' or isnull(@password,'') = ''
       or isnull(@full_name,'') = '' or isnull(@role,'') = ''
    begin raiserror('Username, password, full name, and role are required.', 16, 1); return end
    if @role not in ('Admin','Customer','Staff')
    begin raiserror('Role must be Admin, Customer, or Staff.', 16, 1); return end
    if exists (select 1 from Users where username=@username)
    begin raiserror('Username already exists.', 16, 1); return end
    insert into Users(username,password,full_name,email,contact_no,role,is_active)
    values(@username,@password,@full_name,@email,@contact_no,@role,1)
    print 'User added successfully.'
    select SCOPE_IDENTITY() as new_id
end
GO

create or alter procedure usp_UpdateUser
    @user_id int, @full_name varchar(100), @email varchar(100),
    @contact_no varchar(20), @role varchar(20)
as
begin
    set nocount on
    if not exists (select 1 from Users where user_id=@user_id)
    begin raiserror('User does not exist.', 16, 1); return end
    if isnull(@full_name,'') = '' or @role not in ('Admin','Customer','Staff')
    begin raiserror('Enter a full name and a valid role.', 16, 1); return end
    update Users set full_name=@full_name,email=@email,contact_no=@contact_no,role=@role
    where user_id=@user_id
    print 'User updated successfully.'
end
GO

create or alter procedure usp_DeactivateUser @user_id int
as
begin
    set nocount on
    if not exists (select 1 from Users where user_id=@user_id)
    begin raiserror('User does not exist.', 16, 1); return end
    if exists (select 1 from Users where user_id=@user_id and is_active=0)
    begin raiserror('User is already inactive.', 16, 1); return end
    update Users set is_active=0 where user_id=@user_id
    print 'User deactivated successfully.'
end
GO

create or alter procedure usp_AddComplaint
    @user_id int, @category_id int, @title varchar(150), @description varchar(max)
as
begin
    set nocount on
    set xact_abort on
    if isnull(@title,'') = '' or isnull(@description,'') = ''
    begin raiserror('Title and description are required.', 16, 1); return end
    if not exists (select 1 from Users where user_id=@user_id and role='Customer' and is_active=1)
    begin raiserror('Active customer does not exist.', 16, 1); return end
    if not exists (select 1 from Categories where category_id=@category_id and is_active=1)
    begin raiserror('Active category does not exist.', 16, 1); return end
    declare @status_id int
    select top 1 @status_id=status_id from Statuses where status_name='Pending' and is_active=1 order by status_id
    if @status_id is null
    begin raiserror('Active Pending status was not found.', 16, 1); return end

    begin transaction
        insert into Complaints(user_id,category_id,title,description,status_id,updated_at,is_active)
        values(@user_id,@category_id,@title,@description,@status_id,getdate(),1)
        declare @new_id int = SCOPE_IDENTITY()
        insert into Complaint_Status_History(complaint_id,status_id,changed_by,remarks)
        values(@new_id,@status_id,@user_id,'Complaint submitted')
    commit transaction

    print 'Complaint added successfully.'
    select @new_id as complaint_id
end
GO

create or alter procedure usp_UpdateComplaint
    @complaint_id int, @category_id int, @title varchar(150), @description varchar(max)
as
begin
    set nocount on
    if not exists (select 1 from Complaints where complaint_id=@complaint_id and is_active=1)
    begin raiserror('Active complaint does not exist.', 16, 1); return end
    if not exists (select 1 from Categories where category_id=@category_id and is_active=1)
    begin raiserror('Active category does not exist.', 16, 1); return end
    if isnull(@title,'') = '' or isnull(@description,'') = ''
    begin raiserror('Title and description are required.', 16, 1); return end
    update Complaints set category_id=@category_id,title=@title,description=@description,updated_at=getdate()
    where complaint_id=@complaint_id
    print 'Complaint updated successfully.'
end
GO

create or alter procedure usp_DeactivateComplaint @complaint_id int
as
begin
    set nocount on
    set xact_abort on
    if not exists (select 1 from Complaints where complaint_id=@complaint_id)
    begin raiserror('Complaint does not exist.', 16, 1); return end
    if exists (select 1 from Complaints where complaint_id=@complaint_id and is_active=0)
    begin raiserror('Complaint is already inactive.', 16, 1); return end
    begin transaction
        update Complaints set is_active=0,updated_at=getdate() where complaint_id=@complaint_id
        update Assignments set is_active=0 where complaint_id=@complaint_id and is_active=1
    commit transaction
    print 'Complaint deactivated successfully.'
end
GO

create or alter procedure usp_AssignComplaint
    @complaint_id int, @staff_id int, @priority_id int, @remarks varchar(255),
    @assigned_by int = null
as
begin
    set nocount on
    set xact_abort on
    if not exists (select 1 from Complaints where complaint_id=@complaint_id and is_active=1)
    begin raiserror('Active complaint does not exist.', 16, 1); return end
    if not exists (select 1 from Staff s join Users u on u.user_id=s.user_id
                   where s.staff_id=@staff_id and s.is_active=1 and u.is_active=1 and u.role='Staff')
    begin raiserror('Active staff member does not exist.', 16, 1); return end
    if not exists (select 1 from Priorities where priority_id=@priority_id and is_active=1)
    begin raiserror('Active priority does not exist.', 16, 1); return end
    if exists (select 1 from Assignments where complaint_id=@complaint_id and is_active=1)
    begin raiserror('This complaint already has an active assignment. Update or deactivate it first.', 16, 1); return end

    declare @assigned_status int
    select top 1 @assigned_status=status_id from Statuses where status_name='Assigned' and is_active=1 order by status_id

    begin transaction
        insert into Assignments(complaint_id,staff_id,priority_id,remarks,is_active)
        values(@complaint_id,@staff_id,@priority_id,@remarks,1)
        declare @new_id int = SCOPE_IDENTITY()

        if @assigned_by is not null and @assigned_status is not null
        begin
            update Complaints set status_id=@assigned_status,updated_at=getdate()
            where complaint_id=@complaint_id
            insert into Complaint_Status_History(complaint_id,status_id,changed_by,remarks)
            values(@complaint_id,@assigned_status,@assigned_by,
                   isnull(@remarks,'Complaint assigned to staff'))
        end
    commit transaction

    print 'Complaint assigned successfully.'
    select @new_id as new_id
end
GO

create or alter procedure usp_UpdateComplaintStatus
    @complaint_id int, @status_id int, @changed_by int, @remarks varchar(255)
as
begin
    set nocount on
    set xact_abort on
    if not exists (select 1 from Complaints where complaint_id=@complaint_id and is_active=1)
    begin raiserror('Active complaint does not exist.', 16, 1); return end
    if not exists (select 1 from Statuses where status_id=@status_id and is_active=1)
    begin raiserror('Active status does not exist.', 16, 1); return end
    if not exists (select 1 from Users where user_id=@changed_by and is_active=1)
    begin raiserror('Active user does not exist.', 16, 1); return end
    if exists (select 1 from Users where user_id=@changed_by and role='Customer')
    begin raiserror('Customers cannot change complaint status.', 16, 1); return end
    if exists (select 1 from Users where user_id=@changed_by and role='Staff')
       and not exists (select 1 from Assignments a join Staff s on s.staff_id=a.staff_id
                       where a.complaint_id=@complaint_id and a.is_active=1
                       and s.user_id=@changed_by and s.is_active=1)
    begin raiserror('This complaint is not assigned to you.', 16, 1); return end

    begin transaction
        update Complaints set status_id=@status_id,updated_at=getdate() where complaint_id=@complaint_id
        insert into Complaint_Status_History(complaint_id,status_id,changed_by,remarks)
        values(@complaint_id,@status_id,@changed_by,@remarks)
    commit transaction

    print 'Status updated and history saved.'
end
GO

create or alter procedure usp_ComplaintReport @include_inactive bit=0
as
begin
    set nocount on
    select c.complaint_id,c.title,u.full_name as customer_name,cat.category_name,
           st.status_name,c.created_at,c.updated_at,su.full_name as assigned_staff,
           p.priority_name,p.level as priority_level,c.is_active
    from Complaints c
    join Users u on u.user_id=c.user_id
    join Categories cat on cat.category_id=c.category_id
    join Statuses st on st.status_id=c.status_id
    outer apply (
        select top 1 a.staff_id,a.priority_id from Assignments a
        where a.complaint_id=c.complaint_id and a.is_active=1
        order by a.assigned_at desc,a.assignment_id desc
    ) la
    left join Staff s on s.staff_id=la.staff_id
    left join Users su on su.user_id=s.user_id
    left join Priorities p on p.priority_id=la.priority_id
    where @include_inactive=1 or c.is_active=1
    order by c.created_at desc,c.complaint_id desc
end
GO

create or alter function dbo.fn_UserFullName(@user_id int)
returns varchar(100)
as
begin
    declare @name varchar(100)
    select @name=full_name from Users where user_id=@user_id
    return @name
end
GO

create or alter function dbo.fn_ComplaintAgeDays(@complaint_id int)
returns int
as
begin
    declare @days int
    select @days=datediff(day,created_at,getdate()) from Complaints where complaint_id=@complaint_id
    return @days
end
GO

create or alter function dbo.fn_ComplaintStatusName(@complaint_id int)
returns varchar(50)
as
begin
    declare @name varchar(50)
    select @name=s.status_name from Complaints c join Statuses s on s.status_id=c.status_id
    where c.complaint_id=@complaint_id
    return @name
end
GO

create or alter function dbo.fn_StaffAssignmentCount(@staff_id int)
returns int
as
begin
    declare @total int
    select @total=count(*) from Assignments where staff_id=@staff_id and is_active=1
    return isnull(@total,0)
end
GO

create or alter function dbo.fn_ActiveComplaintsByUser(@user_id int)
returns table
as
return
(
    select c.complaint_id,c.title,c.description,cat.category_name,s.status_name,c.created_at,c.updated_at
    from Complaints c join Categories cat on cat.category_id=c.category_id
    join Statuses s on s.status_id=c.status_id
    where c.user_id=@user_id and c.is_active=1
)
GO

create or alter function dbo.fn_ComplaintsByStatus(@status_name varchar(50))
returns table
as
return
(
    select c.complaint_id,c.title,u.full_name as customer_name,cat.category_name,s.status_name,c.created_at
    from Complaints c join Users u on u.user_id=c.user_id
    join Categories cat on cat.category_id=c.category_id
    join Statuses s on s.status_id=c.status_id
    where s.status_name=@status_name and c.is_active=1
)
GO

create or alter function dbo.fn_StaffAssignments(@staff_id int)
returns table
as
return
(
    select a.assignment_id,a.complaint_id,c.title,p.priority_name,p.level,a.assigned_at,a.remarks
    from Assignments a join Complaints c on c.complaint_id=a.complaint_id
    join Priorities p on p.priority_id=a.priority_id
    where a.staff_id=@staff_id and a.is_active=1 and c.is_active=1
)
GO

create or alter function dbo.fn_ComplaintHistory(@complaint_id int)
returns @History table
(
    history_id int, complaint_id int, status_name varchar(50),
    changed_by_name varchar(100), changed_at DATETIME, remarks varchar(255)
)
as
begin
    insert into @History
    select h.history_id,h.complaint_id,s.status_name,u.full_name,h.changed_at,h.remarks
    from Complaint_Status_History h join Statuses s on s.status_id=h.status_id
    join Users u on u.user_id=h.changed_by
    where h.complaint_id=@complaint_id
    return
end
GO

create or alter function dbo.fn_StaffPerformance()
returns @Performance table
(
    staff_id int,staff_name varchar(100),department varchar(100),
    total_assignments int,resolved_complaints int
)
as
begin
    insert into @Performance
    select s.staff_id,u.full_name,s.department,count(a.assignment_id),
           SUM(case when st.status_name='Resolved' then 1 else 0 end)
    from Staff s join Users u on u.user_id=s.user_id
    left join Assignments a on a.staff_id=s.staff_id and a.is_active=1
    left join Complaints c on c.complaint_id=a.complaint_id and c.is_active=1
    left join Statuses st on st.status_id=c.status_id
    group by s.staff_id,u.full_name,s.department
    return
end
GO

create or alter function dbo.fn_CategoryComplaintSummary()
returns @Summary table
(
    category_id int,category_name varchar(100),total_active_complaints int,
    resolved_complaints int,unresolved_complaints int
)
as
begin
    insert into @Summary
    select cat.category_id,cat.category_name,count(c.complaint_id),
           SUM(case when st.status_name='Resolved' then 1 else 0 end),
           SUM(case when c.complaint_id is not null and st.status_name not in ('Resolved','Closed')
                    then 1 else 0 end)
    from Categories cat
    left join Complaints c on c.category_id=cat.category_id and c.is_active=1
    left join Statuses st on st.status_id=c.status_id
    group by cat.category_id,cat.category_name
    return
end
GO
