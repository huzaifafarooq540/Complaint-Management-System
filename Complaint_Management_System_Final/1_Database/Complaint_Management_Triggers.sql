use Complaint_Management_System
GO

if object_id('dbo.Audit_Log', 'U') is null
begin
    create table Audit_Log(
        audit_id INT IDENTITY(1,1) PRIMARY KEY,
        table_name VARCHAR(50) NOT NULL,
        action VARCHAR(20) NOT NULL,
        record_id INT NOT NULL,
        details VARCHAR(500) NOT NULL,
        changed_at DATETIME DEFAULT GETDATE(),
        db_login VARCHAR(128) DEFAULT SUSER_SNAME()
    )
end
GO

create or alter trigger trg_Users_AfterInsert_Audit
on Users
after insert
as
begin
    set nocount on

    insert into Audit_Log(table_name, action, record_id, details)
    select 'Users', 'INSERT', i.user_id,
           'New ' + i.role + ' account created: ' + i.username + ' (' + i.full_name + ')'
    from inserted i
end
GO

create or alter trigger trg_Users_AfterUpdate_SyncStaff
on Users
after update
as
begin
    set nocount on

    update s
    set is_active = 0
    from Staff s
    inner join inserted i on i.user_id = s.user_id
    inner join deleted d on d.user_id = i.user_id
    where isnull(d.is_active, 1) = 1
      and isnull(i.is_active, 1) = 0
      and isnull(s.is_active, 1) = 1

    insert into Audit_Log(table_name, action, record_id, details)
    select 'Users', 'UPDATE', i.user_id,
           'User ' + i.username + ':'
           + case when d.role <> i.role
                  then ' role ' + d.role + ' -> ' + i.role + ';' else '' end
           + case when isnull(d.is_active, 1) <> isnull(i.is_active, 1)
                  then case when i.is_active = 1 then ' account activated;'
                            else ' account deactivated;' end
                  else '' end
    from inserted i
    inner join deleted d on d.user_id = i.user_id
    where d.role <> i.role
       or isnull(d.is_active, 1) <> isnull(i.is_active, 1)
end
GO

create or alter trigger trg_Staff_AfterUpdate_ReleaseWork
on Staff
after update
as
begin
    set nocount on

    declare @left table (staff_id INT PRIMARY KEY, user_id INT)

    insert into @left(staff_id, user_id)
    select i.staff_id, i.user_id
    from inserted i
    inner join deleted d on d.staff_id = i.staff_id
    where isnull(d.is_active, 1) = 1
      and isnull(i.is_active, 1) = 0

    if not exists (select 1 from @left)
        return

    declare @released table (assignment_id INT, complaint_id INT, staff_id INT)

    update a
    set is_active = 0
    output inserted.assignment_id, inserted.complaint_id, inserted.staff_id
        into @released(assignment_id, complaint_id, staff_id)
    from Assignments a
    inner join @left l on l.staff_id = a.staff_id
    inner join Complaints c on c.complaint_id = a.complaint_id
    inner join Statuses st on st.status_id = c.status_id
    where a.is_active = 1
      and c.is_active = 1
      and st.status_name not in ('Resolved', 'Closed', 'Rejected', 'Cancelled', 'Archived')

    declare @pending INT

    select top 1 @pending = status_id
    from Statuses
    where status_name = 'Pending' and is_active = 1
    order by status_id

    if @pending is not null
    begin
        declare @reset table (complaint_id INT PRIMARY KEY, changed_by INT)

        insert into @reset(complaint_id, changed_by)
        select r.complaint_id, min(l.user_id)
        from @released r
        inner join @left l on l.staff_id = r.staff_id
        where not exists (select 1 from Assignments a
                          where a.complaint_id = r.complaint_id and a.is_active = 1)
        group by r.complaint_id

        update c
        set status_id = @pending, updated_at = getdate()
        from Complaints c
        inner join @reset x on x.complaint_id = c.complaint_id

        insert into Complaint_Status_History(complaint_id, status_id, changed_by, remarks)
        select complaint_id, @pending, changed_by,
               'Staff member deactivated - waiting to be assigned again'
        from @reset
    end

    insert into Audit_Log(table_name, action, record_id, details)
    select 'Staff', 'UPDATE', l.staff_id,
           'Staff deactivated; '
           + cast((select count(*) from @released r where r.staff_id = l.staff_id) as VARCHAR(10))
           + ' open assignment(s) released'
    from @left l
end
GO

create or alter trigger trg_Complaints_AfterUpdate_Audit
on Complaints
after update
as
begin
    set nocount on

    insert into Audit_Log(table_name, action, record_id, details)
    select 'Complaints', 'UPDATE', i.complaint_id,
           'Complaint ' + cast(i.complaint_id as VARCHAR(10)) + ':'
           + case when d.title <> i.title
                  then ' title "' + left(d.title, 60) + '" -> "' + left(i.title, 60) + '";' else '' end
           + case when d.description <> i.description
                  then ' description changed;' else '' end
           + case when d.category_id <> i.category_id
                  then ' category ' + dc.category_name + ' -> ' + ic.category_name + ';' else '' end
           + case when isnull(d.is_active, 1) <> isnull(i.is_active, 1)
                  then case when i.is_active = 1 then ' reactivated;' else ' deactivated;' end
                  else '' end
    from inserted i
    inner join deleted d on d.complaint_id = i.complaint_id
    inner join Categories ic on ic.category_id = i.category_id
    inner join Categories dc on dc.category_id = d.category_id
    where d.title <> i.title
       or d.description <> i.description
       or d.category_id <> i.category_id
       or isnull(d.is_active, 1) <> isnull(i.is_active, 1)
end
GO

create or alter trigger trg_Assignments_AfterUpdate_Audit
on Assignments
after update
as
begin
    set nocount on

    insert into Audit_Log(table_name, action, record_id, details)
    select 'Assignments', 'UPDATE', i.assignment_id,
           'Assignment ' + cast(i.assignment_id as VARCHAR(10))
           + ' (complaint ' + cast(i.complaint_id as VARCHAR(10)) + '):'
           + case when d.staff_id <> i.staff_id
                  then ' staff ' + isnull(du.full_name, '?') + ' -> ' + isnull(iu.full_name, '?') + ';'
                  else '' end
           + case when d.priority_id <> i.priority_id
                  then ' priority ' + isnull(dp.priority_name, '?') + ' -> ' + isnull(ip.priority_name, '?') + ';'
                  else '' end
           + case when isnull(d.is_active, 1) <> isnull(i.is_active, 1)
                  then case when i.is_active = 1 then ' reactivated;' else ' deactivated;' end
                  else '' end
    from inserted i
    inner join deleted d on d.assignment_id = i.assignment_id
    left join Staff ds on ds.staff_id = d.staff_id
    left join Users du on du.user_id = ds.user_id
    left join Staff iss on iss.staff_id = i.staff_id
    left join Users iu on iu.user_id = iss.user_id
    left join Priorities dp on dp.priority_id = d.priority_id
    left join Priorities ip on ip.priority_id = i.priority_id
    where d.staff_id <> i.staff_id
       or d.priority_id <> i.priority_id
       or isnull(d.is_active, 1) <> isnull(i.is_active, 1)
end
GO

create or alter trigger trg_Categories_AfterUpdate_Audit
on Categories
after update
as
begin
    set nocount on

    insert into Audit_Log(table_name, action, record_id, details)
    select 'Categories', 'UPDATE', i.category_id,
           'Category ' + cast(i.category_id as VARCHAR(10)) + ':'
           + case when d.category_name <> i.category_name
                  then ' renamed "' + d.category_name + '" -> "' + i.category_name + '";' else '' end
           + case when isnull(d.is_active, 1) = 1 and isnull(i.is_active, 1) = 0
                  then ' deactivated while used by '
                       + cast((select count(*) from Complaints c
                               where c.category_id = i.category_id and c.is_active = 1) as VARCHAR(10))
                       + ' active complaint(s);'
                  when isnull(d.is_active, 1) = 0 and isnull(i.is_active, 1) = 1
                  then ' reactivated;'
                  else '' end
    from inserted i
    inner join deleted d on d.category_id = i.category_id
    where d.category_name <> i.category_name
       or isnull(d.is_active, 1) <> isnull(i.is_active, 1)
end
GO

create or alter trigger trg_Users_InsteadOfDelete
on Users
instead of delete
as
begin
    set nocount on

    update u
    set is_active = 0
    from Users u
    inner join deleted d on d.user_id = u.user_id
    where isnull(u.is_active, 1) = 1

    print 'Users are not deleted because complaints and history refer to them. '
        + 'The account(s) were deactivated instead.'
end
GO

create or alter trigger trg_Complaints_InsteadOfDelete
on Complaints
instead of delete
as
begin
    set nocount on

    if not exists (select 1 from deleted)
        return

    raiserror('Complaints cannot be deleted because their history must be kept. Use usp_DeactivateComplaint instead.', 16, 1)
end
GO

create or alter trigger trg_Statuses_InsteadOfDelete
on Statuses
instead of delete
as
begin
    set nocount on

    declare @name VARCHAR(50)

    select top 1 @name = d.status_name
    from deleted d
    where d.status_name in ('Pending', 'Assigned', 'Resolved')

    if @name is not null
    begin
        raiserror('Status "%s" is required by the application and cannot be deleted.', 16, 1, @name)
        return
    end

    select top 1 @name = d.status_name
    from deleted d
    where exists (select 1 from Complaints c where c.status_id = d.status_id)
       or exists (select 1 from Complaint_Status_History h where h.status_id = d.status_id)

    if @name is not null
    begin
        raiserror('Status "%s" is used by complaints or their history and cannot be deleted. Deactivate it instead.', 16, 1, @name)
        return
    end

    delete s
    from Statuses s
    inner join deleted d on d.status_id = s.status_id
end
GO

create or alter trigger trg_History_InsteadOfUpdate
on Complaint_Status_History
instead of update
as
begin
    set nocount on

    if not exists (select 1 from inserted)
        return

    raiserror('Complaint status history is read-only. To change a status, add a new entry with usp_UpdateComplaintStatus.', 16, 1)
end
GO

create or alter trigger trg_Categories_InsteadOfInsert
on Categories
instead of insert
as
begin
    set nocount on

    declare @name VARCHAR(100)

    if exists (select 1 from inserted where ltrim(rtrim(isnull(category_name, ''))) = '')
    begin
        raiserror('Category name is required.', 16, 1)
        return
    end

    select top 1 @name = ltrim(rtrim(i.category_name))
    from inserted i
    where exists (select 1 from Categories c
                  where c.category_name = ltrim(rtrim(i.category_name)))

    if @name is null
        select top 1 @name = ltrim(rtrim(category_name))
        from inserted
        group by ltrim(rtrim(category_name))
        having count(*) > 1

    if @name is not null
    begin
        raiserror('Category "%s" already exists.', 16, 1, @name)
        return
    end

    insert into Categories(category_name, description, is_active)
    select ltrim(rtrim(category_name)),
           nullif(ltrim(rtrim(description)), ''),
           isnull(is_active, 1)
    from inserted
end
GO

create or alter trigger trg_Priorities_InsteadOfInsert
on Priorities
instead of insert
as
begin
    set nocount on

    declare @name VARCHAR(50), @level INT

    if exists (select 1 from inserted where ltrim(rtrim(isnull(priority_name, ''))) = '')
    begin
        raiserror('Priority name is required.', 16, 1)
        return
    end

    if exists (select 1 from inserted where level is null or level < 1 or level > 100)
    begin
        raiserror('Priority level must be between 1 and 100.', 16, 1)
        return
    end

    select top 1 @name = ltrim(rtrim(i.priority_name))
    from inserted i
    where exists (select 1 from Priorities p
                  where p.priority_name = ltrim(rtrim(i.priority_name)))

    if @name is null
        select top 1 @name = ltrim(rtrim(priority_name))
        from inserted
        group by ltrim(rtrim(priority_name))
        having count(*) > 1

    if @name is not null
    begin
        raiserror('Priority "%s" already exists.', 16, 1, @name)
        return
    end

    select top 1 @level = i.level
    from inserted i
    where exists (select 1 from Priorities p where p.level = i.level)

    if @level is null
        select top 1 @level = level
        from inserted
        group by level
        having count(*) > 1

    if @level is not null
    begin
        raiserror('Priority level %d is already used by another priority.', 16, 1, @level)
        return
    end

    insert into Priorities(priority_name, level, description, is_active)
    select ltrim(rtrim(priority_name)),
           level,
           nullif(ltrim(rtrim(description)), ''),
           isnull(is_active, 1)
    from inserted
end
GO
