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

    Public Class AbSqlTable
        Inherits AbSqlBasic
        Public f_logUtil As LogUtil
        Public f_tableName As String
        Public f_METHOD_CREATED_TABLE As String
        Public f_METHOD_DROP_TABLE As String
        Public f_TABLE_CREATION_SUCCESS As String
        Public f_DROPPED_SUCCESS As String

        Private Sub jfields_AbSqlTable()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_METHOD_CREATED_TABLE = "createTable()"
            Me.f_METHOD_DROP_TABLE = "dropTable()"
            Me.f_TABLE_CREATION_SUCCESS = "Table Creation Successful: "
            Me.f_DROPPED_SUCCESS = " Dropped Successfully"
        End Sub
    

        Public Sub New(ByVal databaseConnectionInfoInterface_ As DbConnectionInfo)
            MyBase.New(databaseConnectionInfoInterface_)
            Me.jfields_AbSqlTable()
        
        End Sub
    

        Public Overridable Overloads Sub setTableName(ByVal tableName As String)
        Me.f_tableName = tableName
        End Sub
    

        Public Overridable Overloads Function getTableName() As String
        Return Me.f_tableName
        End Function
    

        Public Overridable Overloads Function createTable(ByVal data As String) As String
        Try
            Me.executeSQLStatement(data)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(JR.str(Me.f_TABLE_CREATION_SUCCESS) & JR.str(Me.f_tableName) & " with statement: " & JR.str(data), Me, Me.f_METHOD_CREATED_TABLE)
            End If
            Return JR.str(Me.f_tableName) & JR.str(Me.f_sqlStrings.f_CREATE_RETURN)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                Me.f_logUtil.put("Table Creation Failed: " & JR.str(Me.f_tableName) & " with statement: " & JR.str(data), Me, Me.f_METHOD_CREATED_TABLE, e)
            End If
            Return "Failed to Create " & JR.str(Me.f_tableName) & " table."
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function dropTable() As String
        Dim sqlStatement As String = JR.str(Me.f_sqlStrings.f_DROP_TABLE) & JR.str(Me.f_tableName)
        Try
            Me.executeSQLStatement(sqlStatement)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(JR.str(Me.f_SUCCESS_SQL_STATEMENT) & JR.str(sqlStatement), Me, Me.f_METHOD_DROP_TABLE)
            End If
            Return JR.str(Me.f_tableName) & JR.str(Me.f_DROPPED_SUCCESS)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                Me.f_logUtil.put(JR.str(Me.f_FAILED_SQL_STATEMENT) & JR.str(sqlStatement), Me, Me.f_METHOD_DROP_TABLE, e)
            End If
            Return "Failed to Drop " & JR.str(Me.f_tableName) & " table."
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

