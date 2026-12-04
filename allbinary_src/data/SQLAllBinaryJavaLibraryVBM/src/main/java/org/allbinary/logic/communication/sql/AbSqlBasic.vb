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

    Public Class AbSqlBasic
        Public f_logUtil As LogUtil
        Public f_sqlConnectionPool As SqlConnectionPool
        Public f_databaseConnectionInfoInterface As DbConnectionInfo
        Public f_connectAttemptCounter As Integer
        Public f_conn As Connection
        Public f_stringUtil As StringUtil
        Public f_commonStrings As CommonStrings
        Public f_commonSeps As CommonSeps
        Public f_stdUtil As StdUtil
        Public f_sqlTypeStrings As SqlTypeStrings
        Public f_sqlStrings As SqlStrings
        Public f_INSERT As String
        Public f_UPDATE As String
        Public f_FAILED_SQL_STATEMENT As String
        Public f_SUCCESS_SQL_STATEMENT As String
        Public f_METHOD_EXECUTED_SQL_STATEMENT As String
        Public f_METHOD_CREATE As String
        Public f_DATABASE_CREATED_LABEL As String
        Public f_DATABASE_CREATION_FAILED_LABEL As String
        Public f_SQL_CONNECTION_FAILED As String
        Public f_SQL_CONNECTION_RETRYING As String
        Public f_SQL_CONNECTION_RETRY As String
        Public f_METHOD_CREATE_CONNECTION As String
        Public f_METHOD_INITIALIZE As String
        Public f_LOAD_JDBC_DRIVER_FAILED_LABEL As String

        Private Sub jfields_AbSqlBasic()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_sqlConnectionPool = SqlConnectionPool.getInstance()
            Me.f_stringUtil = StringUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_commonSeps = CommonSeps.getInstance()
            Me.f_stdUtil = StdUtil.getInstance()
            Me.f_sqlTypeStrings = SqlTypeStrings.getInstance()
            Me.f_sqlStrings = SqlStrings.getInstance()
            Me.f_INSERT = "insert"
            Me.f_UPDATE = "update"
            Me.f_FAILED_SQL_STATEMENT = ("Failed" & ChrW(10) & "SQL Statement: ")
            Me.f_SUCCESS_SQL_STATEMENT = ("Success" & ChrW(10) & "SQL Statement: ")
            Me.f_METHOD_EXECUTED_SQL_STATEMENT = "executedSQLStatement"
            Me.f_METHOD_CREATE = "create"
            Me.f_DATABASE_CREATED_LABEL = "Database Created: "
            Me.f_DATABASE_CREATION_FAILED_LABEL = "Database Creation Failed: "
            Me.f_SQL_CONNECTION_FAILED = "SQL Connection Failed"
            Me.f_SQL_CONNECTION_RETRYING = "SQL Connection Retrying"
            Me.f_SQL_CONNECTION_RETRY = "SQL Connection Retry"
            Me.f_METHOD_CREATE_CONNECTION = "createConnection()"
            Me.f_METHOD_INITIALIZE = "initialize"
            Me.f_LOAD_JDBC_DRIVER_FAILED_LABEL = "Load JDBC Driver Failed: "
        End Sub
    

        Public Sub New(ByVal databaseConnectionInfoInterface_ As DbConnectionInfo)
            Me.jfields_AbSqlBasic()
        Me.f_databaseConnectionInfoInterface = databaseConnectionInfoInterface_
        Me.f_connectAttemptCounter = 0
        Me.f_conn = Nothing
        End Sub
    

        Public Overridable Overloads Function executeSQLStatement(ByVal statement As String) As ResultSet
        Try
            Me.initialize()
            Dim stmt As Statement = Me.f_conn.createStatement()
            stmt.execute(statement)
            Dim rset As ResultSet = stmt.getResultSet()
            stmt.close()
            Dim tempConnection As Connection = Me.f_conn
            Me.f_conn = Nothing
            Me.f_sqlConnectionPool.add(Me.getDatabaseConnectionInfoInterface().getUrl(), tempConnection)
            Return rset
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is SQLException Then
                Dim e As SQLException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                Me.f_logUtil.put(JR.str(Me.f_FAILED_SQL_STATEMENT) & JR.str(statement), Me, Me.f_METHOD_EXECUTED_SQL_STATEMENT, e)
            End If
            Me.f_conn.close()
            Me.f_conn = Nothing
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function create(ByVal databaseName As String) As String
        Try
            Me.executeSQLStatement(JR.str(Me.f_sqlStrings.f_CREATE_DATABASE) & JR.str(databaseName))
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(JR.str(Me.f_DATABASE_CREATED_LABEL) & JR.str(databaseName), Me, Me.f_METHOD_CREATE)
            End If
            Return JR.str(databaseName) & JR.str(Me.f_sqlStrings.f_CREATE_RETURN)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                Me.f_logUtil.put(JR.str(Me.f_DATABASE_CREATION_FAILED_LABEL) & JR.str(databaseName), Me, Me.f_METHOD_CREATE, e)
            End If
            Return JR.str(Me.f_DATABASE_CREATION_FAILED_LABEL) & JR.str(databaseName)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Sub createConnection()
        Try
            Me.f_conn = Me.f_sqlConnectionPool.[get](Me.getDatabaseConnectionInfoInterface().getUrl())
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is SQLException Then
                Dim se As SQLException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                Me.f_logUtil.put(Me.f_SQL_CONNECTION_RETRYING, Me, Me.f_METHOD_CREATE_CONNECTION, se)
            End If
            Try
                Thread.currentThread().sleep(2000)
                If Me.f_connectAttemptCounter < 10 Then
                    Me.f_connectAttemptCounter += 1
                    Me.initialize()
                End If
            Catch jex4 As System.Exception
                Dim jt4 As Object = JR.throwable(jex4)
                If TypeOf jt4 Is JException Then
                    Dim e As JException = jt4
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                    Me.f_logUtil.put(JR.str(Me.f_SQL_CONNECTION_RETRY) & JR.str(se.getMessage()), Me, Me.f_METHOD_CREATE_CONNECTION, e)
                End If
                Else
                    Throw
                End If
            End Try
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub initialize()
        Try
            If True Then
                Try
                    Dim loader As ClassLoader = Thread.currentThread().getContextClassLoader()
                    Dim jdbcDriverClass As String = loader.loadClass(Me.getDatabaseConnectionInfoInterface().getJdbcDriver())
                    jdbcDriverClass.newInstance()
                Catch jex6 As System.Exception
                    Dim jt6 As Object = JR.throwable(jex6)
                    If TypeOf jt6 Is JException Then
                        Dim e As JException = jt6
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                        Me.f_logUtil.put(JR.str(Me.f_LOAD_JDBC_DRIVER_FAILED_LABEL) & JR.str(Me.getDatabaseConnectionInfoInterface().getJdbcDriver()), Me, Me.f_METHOD_INITIALIZE, e)
                    End If
                    Else
                        Throw
                    End If
                End Try
            End If
            Me.createConnection()
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim se As JException = jt5
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                Me.f_logUtil.put(Me.f_SQL_CONNECTION_FAILED, Me, Me.f_METHOD_INITIALIZE, se)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function getDatabaseConnectionInfoInterface() As DatabaseConnectionInfoInterface
        Return Me.f_databaseConnectionInfoInterface
        End Function
    

        Public Overridable Overloads Sub setDatabaseConnectionInfoInterface(ByVal databaseConnectionInfoInterface_ As DbConnectionInfo)
        Me.f_databaseConnectionInfoInterface = databaseConnectionInfoInterface_
        End Sub
    End Class

End Namespace

