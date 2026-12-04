' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' To change this license header, choose License Headers in Project Properties. 
' To change this template file, choose Tools | Templates 
' and open the template in the editor.  
Namespace AllBinary

    Public Class AbDatabaseManagement
        Inherits AbSqlBean
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_sqlCommandLog As StringMaker
        Public f_GRANT_ALL As String
        Public f_DOT_STAR As String
        Public f_TO As String
        Public f_AT_LOCALHOST As String
        Public f_IDENTIFIED_BY As String
        Public f_WITH_GRANT_OPTION As String
        Public f_FAILED As String
        Public f_GET_HOST_NAME As String
        Public f_METHOD_ADD_USER As String
        Public f_METHOD_ADD_USERS As String
        Public f_METHOD_ADD_DB As String
        Public f_METHOD_ADD_DATABASES As String
        Public f_METHOD_ADD_TABLES As String
        Public f_UNABLE_TO_CREATE_USER As String
        Public f_UNABLE_TO_CREATE_DATABASE As String
        Public f_UNABLE_TO_CREATE_TABLES As String
        Public f_ADD_TABLES_RESULTS_LABEL As String

        Private Sub jfields_AbDatabaseManagement()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_sqlCommandLog = New StringMaker()
            Me.f_GRANT_ALL = "GRANT SELECT, INSERT, UPDATE, DELETE, CREATE, DROP, INDEX, ALTER ON "
            Me.f_DOT_STAR = ".*"
            Me.f_TO = " TO "
            Me.f_AT_LOCALHOST = "@localhost"
            Me.f_IDENTIFIED_BY = " IDENTIFIED BY '"
            Me.f_WITH_GRANT_OPTION = "' WITH GRANT OPTION"
            Me.f_FAILED = "Failed"
            Me.f_GET_HOST_NAME = "getHostName()"
            Me.f_METHOD_ADD_USER = "addUser()"
            Me.f_METHOD_ADD_USERS = "addUsers()"
            Me.f_METHOD_ADD_DB = "addDb()"
            Me.f_METHOD_ADD_DATABASES = "addDatabases()"
            Me.f_METHOD_ADD_TABLES = "addTables()"
            Me.f_UNABLE_TO_CREATE_USER = "Unable to Create User: "
            Me.f_UNABLE_TO_CREATE_DATABASE = "Unable to Create Database: "
            Me.f_UNABLE_TO_CREATE_TABLES = "Unable to Create Tables"
            Me.f_ADD_TABLES_RESULTS_LABEL = "Add Table Results: "
        End Sub
    

        Public Sub New(ByVal databaseConnectionInfoInterface_ As DatabaseConnectionInfoInterface)
            MyBase.New(CType(databaseConnectionInfoInterface_, DbConnectionInfo))
            Me.jfields_AbDatabaseManagement()
        
        End Sub
    

        Public Sub New(ByVal connectionInfo As DbConnectionInfo)
            MyBase.New(connectionInfo)
            Me.jfields_AbDatabaseManagement()
        
        End Sub
    

        Public Overloads Function getHostName() As String
        Try
            Dim addr As InetAddress = InetAddress.getLocalHost()
            Return addr.getHostName()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_FAILED, Me, Me.f_GET_HOST_NAME, e)
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function addDbUser(ByVal hostName As String, ByVal db As String, ByVal userName As String, ByVal password As String) As Boolean
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_GRANT_ALL)
        stringBuffer.append(db)
        stringBuffer.append(Me.f_DOT_STAR)
        stringBuffer.append(Me.f_TO)
        stringBuffer.append(userName)
        stringBuffer.append(hostName)
        stringBuffer.append(Me.f_IDENTIFIED_BY)
        stringBuffer.append(password)
        stringBuffer.append(Me.f_WITH_GRANT_OPTION)
        Dim sqlStatement As String = JR.toString(stringBuffer)
        Me.f_sqlCommandLog.append(sqlStatement)
        Me.f_sqlCommandLog.append(Me.f_commonSeps.f_NEW_LINE)
        MyBase.executeSQLStatement(sqlStatement)
        Return True
        End Function
    

        Public Overridable Overloads Function addDbUser(ByVal db As String, ByVal userName As String, ByVal password As String) As Boolean
        Try
            Me.addDbUser(Me.f_AT_LOCALHOST, db, userName, password)
            Dim hostName As String = Me.getHostName()
            If hostName IsNot Nothing Then
                Me.addDbUser(hostName, db, userName, password)
            End If
            Return True
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Me.f_logUtil.put(JR.str(Me.f_UNABLE_TO_CREATE_USER) & JR.str(userName), Me, Me.f_METHOD_ADD_USER, e)
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function addDb(ByVal db As String) As Object
        Try
            Dim sqlStatement As String = JR.str(Me.f_sqlStrings.f_CREATE_DATABASE) & JR.str(db)
            Me.f_sqlCommandLog.append(sqlStatement)
            Me.f_sqlCommandLog.append(Me.f_commonSeps.f_NEW_LINE)
            MyBase.executeSQLStatement(sqlStatement)
            Return True
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Me.f_logUtil.put(JR.str(Me.f_UNABLE_TO_CREATE_DATABASE) & JR.str(db), Me, Me.f_METHOD_ADD_DB, e)
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

