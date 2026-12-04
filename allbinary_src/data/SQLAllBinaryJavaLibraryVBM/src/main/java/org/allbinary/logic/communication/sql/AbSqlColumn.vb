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

    Public Class AbSqlColumn
        Inherits AbSqlTable
        Public f_logUtil As LogUtil
        Public f_LARGEST_INT_VALUE_IN_COLUMN As String
        Public f_METHOD_GET_LARGETS_INTEGER_IN_COLUMN As String
        Public f_METHOD_GET_COLUMN As String
        Public f_METHOD_GET_COLUMN_WHERE As String
        Public f_INVALID_RESULT As String

        Private Sub jfields_AbSqlColumn()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_LARGEST_INT_VALUE_IN_COLUMN = ("" & ChrW(10) & "Largest Int Value in column: ")
            Me.f_METHOD_GET_LARGETS_INTEGER_IN_COLUMN = "getLargestIntegerInColumn"
            Me.f_METHOD_GET_COLUMN = "getColumn"
            Me.f_METHOD_GET_COLUMN_WHERE = "getColumnWhere"
            Me.f_INVALID_RESULT = "-1"
        End Sub
    

        Public Sub New(ByVal databaseConnectionInfoInterface_ As DbConnectionInfo)
            MyBase.New(databaseConnectionInfoInterface_)
            Me.jfields_AbSqlColumn()
        
        End Sub
    

        Public Overridable Overloads Function getLargestIntegerInColumnWhere(ByVal columnName As String, ByVal key As String, ByVal value As String) As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_SELECT)
        stringBuffer.append(columnName)
        stringBuffer.append(Me.f_sqlStrings.f_FROM)
        stringBuffer.append(Me.getTableName())
        stringBuffer.append(Me.f_sqlStrings.f_WHERE)
        stringBuffer.append(key)
        stringBuffer.append(Me.f_sqlStrings.f_EQUAL_QUOTE)
        stringBuffer.append(value)
        stringBuffer.append(Me.f_sqlStrings.f_CLOSE_QUOTE)
        Dim sqlStatement As String = JR.toString(stringBuffer)
        Try
            Dim largest As Integer = 0
            Dim rset As ResultSet = Me.executeSQLStatement(sqlStatement)
            Do While rset.[next]()
                Dim intValue As Integer = rset.getInt(columnName)
                If intValue > largest Then
                    largest = intValue
                End If
            jcontinue1:
            Loop
            jbreak1:
            Dim largestAsString As String = JR.toString(JR.boxInteger(largest))
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                stringBuffer.delete(0, stringBuffer.length())
                stringBuffer.append(Me.f_sqlStrings.f_SQL_STATEMENT_LABEL)
                stringBuffer.append(sqlStatement)
                stringBuffer.append(Me.f_LARGEST_INT_VALUE_IN_COLUMN)
                stringBuffer.append(largestAsString)
                Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_METHOD_GET_LARGETS_INTEGER_IN_COLUMN)
            End If
            Return largestAsString
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                Me.f_logUtil.put(JR.str(Me.f_FAILED_SQL_STATEMENT) & JR.str(sqlStatement), Me, Me.f_METHOD_GET_LARGETS_INTEGER_IN_COLUMN, e)
            End If
            Return Me.f_INVALID_RESULT
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getColumn(ByVal columnName As String) As BasicArrayList
        Dim column As BasicArrayList = New BasicArrayListD()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_SELECT)
        stringBuffer.append(columnName)
        stringBuffer.append(Me.f_sqlStrings.f_FROM)
        stringBuffer.append(Me.getTableName())
        Dim sqlStatement As String = JR.toString(stringBuffer)
        Try
            Dim rset As ResultSet = Me.executeSQLStatement(sqlStatement)
            Do While rset.[next]()
                Dim field As String = JR.toString(rset.getObject(columnName))
                column.add(field)
            jcontinue2:
            Loop
            jbreak2:
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                stringBuffer.delete(0, stringBuffer.length())
                stringBuffer.append(Me.f_sqlStrings.f_SQL_STATEMENT_LABEL)
                stringBuffer.append(sqlStatement)
                stringBuffer.append(Me.f_sqlStrings.f_COLUMN_VALUE)
                stringBuffer.append(JR.toString(column))
                Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_METHOD_GET_COLUMN)
            End If
            Return column
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                Me.f_logUtil.put(JR.str(Me.f_FAILED_SQL_STATEMENT) & JR.str(sqlStatement), Me, Me.f_METHOD_GET_COLUMN, e)
            End If
            Return column
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getColumnWhere(ByVal columnName As String, ByVal key As String, ByVal value As String) As BasicArrayList
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_SELECT)
        stringBuffer.append(columnName)
        stringBuffer.append(Me.f_sqlStrings.f_FROM)
        stringBuffer.append(Me.getTableName())
        stringBuffer.append(Me.f_sqlStrings.f_WHERE)
        stringBuffer.append(key)
        stringBuffer.append(Me.f_sqlStrings.f_EQUAL_QUOTE)
        stringBuffer.append(value)
        stringBuffer.append(Me.f_sqlStrings.f_CLOSE_QUOTE)
        Dim sqlStatement As String = JR.toString(stringBuffer)
        Dim column As BasicArrayList = New BasicArrayListD()
        Dim rset As ResultSet = Nothing
        Dim field As String = Nothing
        Try
            rset = Me.executeSQLStatement(sqlStatement)
            Do While rset.[next]()
                field = JR.toString(rset.getObject(columnName))
                column.add(field)
            jcontinue3:
            Loop
            jbreak3:
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                stringBuffer.delete(0, stringBuffer.length())
                stringBuffer.append(Me.f_sqlStrings.f_SQL_STATEMENT_LABEL)
                stringBuffer.append(sqlStatement)
                stringBuffer.append(Me.f_sqlStrings.f_COLUMN_VALUE)
                stringBuffer.append(JR.toString(column))
                Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_METHOD_GET_COLUMN_WHERE)
            End If
            Return column
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                Me.f_logUtil.put(JR.str(Me.f_FAILED_SQL_STATEMENT) & JR.str(sqlStatement), Me, Me.f_METHOD_GET_COLUMN_WHERE, e)
            End If
            Return column
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

