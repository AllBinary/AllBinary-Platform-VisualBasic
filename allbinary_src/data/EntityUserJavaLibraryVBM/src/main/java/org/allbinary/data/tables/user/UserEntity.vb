' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
' 
' By agreeing to this license you and any business entity you represent are
' legally bound to the AllBinary Open License Version 1 legal agreement.
' 
' You may obtain the AllBinary Open License Version 1 legal agreement from
' AllBinary or the root directory of AllBinary's AllBinary Platform repository.
' 
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Class UserEntity
        Inherits AbSqlBean
        Implements UserEntityInterface
        Public f_logUtil As LogUtil
        Public f_tableName As String
        Public f_COMMAND_SUCCESS_FOR_USER As String
        Public f_PASSWORD_LABEL As String
        Public f_EQUALS As String
        Public f_COMMAND_SUCCESS_BUT_LOGIN_FAILED As String
        Public f_INVALID_PASSWORD_LABEL As String
        Public f_NOT_EQUAL As String
        Public f_END_QUOTES As String

        Private Sub jfields_UserEntity()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_tableName = "user"
            Me.f_COMMAND_SUCCESS_FOR_USER = "Command Success for user: "
            Me.f_PASSWORD_LABEL = " Password: "
            Me.f_EQUALS = "=="
            Me.f_COMMAND_SUCCESS_BUT_LOGIN_FAILED = "Command Success but login failed for user: "
            Me.f_INVALID_PASSWORD_LABEL = (" Password: " & ChrW(10) & "" & """" & "")
            Me.f_NOT_EQUAL = ("" & """" & "!=" & """" & "")
            Me.f_END_QUOTES = CommonSeps.getInstance().f_QUOTE
        End Sub
    

        Public Sub New()
            MyBase.New(New UserDbInitInfo())
            Me.jfields_UserEntity()
        
        Me.setTableName(Me.f_tableName)
        End Sub
    

        Public Overloads Overrides Sub insert(ByVal values As BasicArrayList)
        Try
            MyBase.insert(values)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_SUCCESS, Me, Me.f_INSERT)
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, Me.f_INSERT, e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function getAdministrators() As BasicArrayList
        Return Me.getUsersWithRole(UserRoleFactory.getInstance().f_ADMINISTRATOR)
        End Function
    

        Public Overridable Overloads Function getStoreManagers(ByVal storeFrontInterface_ As StoreFrontInterface) As BasicArrayList
        Dim keysAndValues As HashMap = StdUtil.getInstance().createHashMap()
        Dim usersVector As BasicArrayList = New BasicArrayListD()
        keysAndValues.put(JString.toString(UserRoleData.f_NAME), JR.toString(UserRoleFactory.getInstance().f_STOREMANAGER))
        keysAndValues.put(UserData.f_PERMISSIONS, storeFrontInterface_.getName())
        Dim usersHashMapVector As BasicArrayList = MyBase.getRows(keysAndValues)
        Dim size As Integer = usersHashMapVector.size()
        If True Then
        Dim i As Integer = 0
        Do While i < size
            Dim userHashMap As HashMap = CType(usersHashMapVector.[get](i), HashMap)
            If userHashMap IsNot Nothing Then
            usersVector.add(New User(userHashMap))
            End If
        jcontinue1:
            i += 1
        Loop
        End If
        jbreak1:
        Return usersVector
        End Function
    

        Public Overridable Overloads Function getCustomers() As BasicArrayList
        Return Me.getUsersWithRole(UserRoleFactory.getInstance().f_CUSTOMER)
        End Function
    

        Public Overridable Overloads Function getUsersWithRole(ByVal userRole_ As UserRole) As BasicArrayList
        Dim keysAndValues As HashMap = StdUtil.getInstance().createHashMap()
        Dim usersVector As BasicArrayList = New BasicArrayListD()
        keysAndValues.put(JString.toString(UserRoleData.f_NAME), JR.toString(userRole_))
        Dim usersHashMapVector As BasicArrayList = MyBase.getRows(keysAndValues)
        Dim size As Integer = usersHashMapVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim userHashMap As HashMap = CType(usersHashMapVector.[get](index), HashMap)
            If userHashMap IsNot Nothing Then
            usersVector.add(New User(userHashMap))
            End If
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return usersVector
        End Function
    

        Public Overridable Overloads Function getUsers(ByVal storeFrontInterface_ As StoreFrontInterface) As BasicArrayList
        Dim keysAndValues As HashMap = StdUtil.getInstance().createHashMap()
        Dim usersVector As BasicArrayList = New BasicArrayListD()
        keysAndValues.put(StoreFrontData.getInstance().f_NAME, storeFrontInterface_.getName())
        Dim usersHashMapVector As BasicArrayList = MyBase.getRows(keysAndValues)
        Dim size As Integer = usersHashMapVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim userHashMap As HashMap = CType(usersHashMapVector.[get](index), HashMap)
            If userHashMap IsNot Nothing Then
            usersVector.add(New User(userHashMap))
            End If
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Return usersVector
        End Function
    

        Public Overridable Overloads Function getUser(ByVal userName As String) As UserInterface
        Dim row As HashMap = StdUtil.getInstance().createHashMap()
        row.put(UserData.f_USERNAME, userName)
        Dim userHashMap As HashMap = MyBase.getRow(row)
        If userHashMap IsNot Nothing Then
            Return CreateUserFactory.getInstance(userHashMap)
        Else
            Return Nothing
        End If
        End Function
    

        Public Overloads Overrides Sub deleteWhere(ByVal key As String, ByVal value As String)
        Try
            MyBase.deleteWhere(key, value)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_SUCCESS, Me, "deleteWhere")
            End If
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "deleteWhere", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function login(ByVal userName As String, ByVal password_ As String) As String
        Try
            Dim isUserNameAndPasswordCorrect As Integer = 0
            Dim result As String = MyBase.getField(UserData.f_USERNAME, userName, UserData.f_PASSWORD)
            Dim encryption As String = MyBase.getField(UserData.f_USERNAME, userName, EntryData.getInstance().f_ENCRYPTION)
            If (encryption IsNot Nothing) AndAlso (JString.compareTo(encryption, Me.f_stringUtil.f_EMPTY_STRING) <> 0) Then
            isUserNameAndPasswordCorrect = JString.compareTo(result, New SuperCrypt(JR.intValue(JR.boxInteger(encryption))).encrypt(password_))
            Else
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                    Me.f_logUtil.putF("Command Success but login failed for user: " & JR.str(userName) & " because user did not exist", Me, "login")
                End If
                Return GLOBALS2.f_LOGINFAILED
            End If
            If isUserNameAndPasswordCorrect = 0 Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                    Dim stringBuffer As StringMaker = New StringMaker()
                    stringBuffer.append(Me.f_COMMAND_SUCCESS_FOR_USER)
                    stringBuffer.append(userName)
                    stringBuffer.append(Me.f_PASSWORD_LABEL)
                    stringBuffer.append(password_)
                    stringBuffer.append(Me.f_EQUALS)
                    stringBuffer.append(result)
                    Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "login")
                End If
                Return GLOBALS2.f_LOGINSUCCESS
            Else
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                    Dim stringBuffer As StringMaker = New StringMaker()
                    stringBuffer.append(Me.f_COMMAND_SUCCESS_BUT_LOGIN_FAILED)
                    stringBuffer.append(userName)
                    stringBuffer.append(Me.f_INVALID_PASSWORD_LABEL)
                    stringBuffer.append(New SuperCrypt(JR.intValue(JR.boxInteger(encryption))).encrypt(password_))
                    stringBuffer.append(Me.f_NOT_EQUAL)
                    stringBuffer.append(result)
                    stringBuffer.append(Me.f_END_QUOTES)
                    Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "login")
                End If
                Return GLOBALS2.f_LOGINFAILED
            End If
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "login", e)
            End If
            Return "Error"
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Sub update(ByVal userName As String, ByVal updatedValues As HashMap)
        MyBase.updateWhere(UserData.f_USERNAME, userName, updatedValues)
        End Sub
    

        Public Overridable Overloads Function dropTables() As String
        Return MyBase.dropTable()
        End Function
    

        Public Overloads Function createTableStatement() As String
        Dim entryData_ As EntryData = EntryData.getInstance()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_CREATE_TABLE).append(Me.f_tableName).append(Me.f_sqlStrings.f_START).append(UserData.f_USERNAME).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(UserData.f_PREFIXNAME).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN).append(UserData.f_FIRSTNAME).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN).append(UserData.f_LASTNAME).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN).append(UserData.f_MIDDLENAME).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN).append(UserData.f_SUFFIXNAME).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN).append(UserData.f_COMPANY).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN).append(UserData.f_POSITIONATCOMPANY).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN).append(UserData.f_MAINEMAIL).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(UserData.f_SECONDARYEMAIL).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN).append(UserData.f_HOMEPHONE).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN).append(UserData.f_CELLPHONE).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN).append(UserData.f_WORKPHONE).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN).append(UserData.f_OTHERCONTACT).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN).append(UserData.f_ELECTRONICDEVICE).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN).append(UserData.f_FAX).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN).append(JString.toString(UserRoleData.f_NAME)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(UserData.f_CONFIGURATION).append(Me.f_sqlTypeStrings.f_BLOB_NOT_NULL).append(UserData.f_PERMISSIONS).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN).append(entryData_.f_ENCRYPTION).append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL).append(UserData.f_SECRET).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN).append(UserData.f_PASSWORD).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(entryData_.f_ENABLE).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN).append(entryData_.f_TIMECREATED).append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL).append(entryData_.f_LASTMODIFIED).append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL).append(Me.f_sqlStrings.f_PRIMARY_KEY).append(UserData.f_USERNAME).append(Me.f_sqlStrings.f_END)
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function createTable() As String
        Return MyBase.createTable(Me.createTableStatement())
        End Function
    

        Public Overloads Overrides Function dropTable() As String
        Return MyBase.dropTable()
        End Function

        Private Function jimpl_UserEntityInterface_getAdministrators_1() As BasicArrayList Implements UserEntityInterface.getAdministrators
            Return Me.getAdministrators()
        End Function

        Private Function jimpl_UserEntityInterface_getStoreManagers_2(ByVal jp0 As StoreFrontInterface) As BasicArrayList Implements UserEntityInterface.getStoreManagers
            Return Me.getStoreManagers(jp0)
        End Function

        Private Function jimpl_UserEntityInterface_getCustomers_3() As BasicArrayList Implements UserEntityInterface.getCustomers
            Return Me.getCustomers()
        End Function

        Private Function jimpl_UserEntityInterface_getUsersWithRole_4(ByVal jp0 As UserRole) As BasicArrayList Implements UserEntityInterface.getUsersWithRole
            Return Me.getUsersWithRole(jp0)
        End Function

        Private Function jimpl_UserEntityInterface_getUsers_5(ByVal jp0 As StoreFrontInterface) As BasicArrayList Implements UserEntityInterface.getUsers
            Return Me.getUsers(jp0)
        End Function

        Private Function jimpl_UserEntityInterface_getUser_6(ByVal jp0 As String) As UserInterface Implements UserEntityInterface.getUser
            Return Me.getUser(jp0)
        End Function

        Private Function jimpl_UserEntityInterface_login_7(ByVal jp0 As String, ByVal jp1 As String) As String Implements UserEntityInterface.login
            Return Me.login(jp0, jp1)
        End Function

        Private Sub jimpl_UserEntityInterface_deleteWhere_8(ByVal jp0 As String, ByVal jp1 As String) Implements UserEntityInterface.deleteWhere
            Me.deleteWhere(jp0, jp1)
        End Sub

        Private Sub jimpl_UserEntityInterface_insert_9(ByVal jp0 As BasicArrayList) Implements UserEntityInterface.insert
            Me.insert(jp0)
        End Sub

        Private Sub jimpl_UserEntityInterface_update_10(ByVal jp0 As String, ByVal jp1 As HashMap) Implements UserEntityInterface.update
            Me.update(jp0, jp1)
        End Sub

        Private Function jimpl_BasicDataTableInterface_createTable_1() As String Implements BasicDataTableInterface.createTable
            Return Me.createTable()
        End Function

        Private Function jimpl_BasicDataTableInterface_dropTable_2() As String Implements BasicDataTableInterface.dropTable
            Return Me.dropTable()
        End Function
    End Class

End Namespace

