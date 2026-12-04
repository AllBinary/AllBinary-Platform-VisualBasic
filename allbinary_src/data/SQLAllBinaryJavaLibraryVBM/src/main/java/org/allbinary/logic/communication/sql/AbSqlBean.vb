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

    Public Class AbSqlBean
        Inherits AbSqlRow
        Public f_logUtil As LogUtil
        Public f_METHOD_GET_FIELD As String
        Public f_METHOD_IS_SUBSET_OF_ENTRY As String

        Private Sub jfields_AbSqlBean()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_METHOD_GET_FIELD = "getField"
            Me.f_METHOD_IS_SUBSET_OF_ENTRY = "isSubsetOfEntry"
        End Sub
    

        Public Sub New(ByVal databaseConnectionInfoInterface_ As DbConnectionInfo)
            MyBase.New(databaseConnectionInfoInterface_)
            Me.jfields_AbSqlBean()
        
        End Sub
    

        Public Overridable Overloads Function getField(ByVal key As String, ByVal value As String, ByVal requestedField As String) As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_SELECT)
        stringBuffer.append(requestedField)
        stringBuffer.append(Me.f_sqlStrings.f_FROM)
        stringBuffer.append(Me.getTableName())
        stringBuffer.append(Me.f_sqlStrings.f_WHERE)
        stringBuffer.append(key)
        stringBuffer.append(Me.f_sqlStrings.f_EQUAL_QUOTE)
        stringBuffer.append(value)
        stringBuffer.append(Me.f_sqlStrings.f_CLOSE_QUOTE)
        Dim sqlStatement As String = JR.toString(stringBuffer)
        Try
            Dim field As String = Me.f_stringUtil.f_EMPTY_STRING
            Dim rset As ResultSet = Me.executeSQLStatement(sqlStatement)
            Do While rset.[next]()
                field = rset.getString(requestedField)
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                    stringBuffer.delete(0, stringBuffer.length())
                    stringBuffer.append(Me.f_sqlStrings.f_SQL_STATEMENT_LABEL)
                    stringBuffer.append(sqlStatement)
                    stringBuffer.append(Me.f_sqlStrings.f_FIELD_VALUE)
                    stringBuffer.append(field)
                    Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_METHOD_GET_FIELD)
                End If
                Return field
            jcontinue1:
            Loop
            jbreak1:
            Return Nothing
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                Me.f_logUtil.put(JR.str(Me.f_FAILED_SQL_STATEMENT) & JR.str(sqlStatement), Me, Me.f_METHOD_GET_FIELD, e)
            End If
            Return JR.str(Me.f_FAILED_SQL_STATEMENT) & JR.str(sqlStatement)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getField(ByVal keysAndValues As HashMap, ByVal requestedField As String) As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_SELECT)
        stringBuffer.append(requestedField)
        stringBuffer.append(Me.f_sqlStrings.f_FROM)
        stringBuffer.append(Me.getTableName())
        stringBuffer.append(Me.f_sqlStrings.f_WHERE)
        Try
            Dim field As String = Me.f_stringUtil.f_EMPTY_STRING
            Dim [set] As [Set] = keysAndValues.keySet()
            Dim keyArray As Object() = [set].toArray()
            Dim size As Integer = keyArray.Length
            Dim key As String = Nothing
            Dim value As String = Nothing
            If True Then
            Dim i As Integer = 0
            Do While i < size
                key = CType(keyArray(i), String)
                value = JString.newString(CType(keysAndValues.[get](key), String))
                stringBuffer.append(key)
                stringBuffer.append(Me.f_sqlStrings.f_EQUAL_QUOTE)
                stringBuffer.append(value)
                stringBuffer.append(Me.f_sqlStrings.f_CLOSE_QUOTE)
                If i < (size - 1) Then
                    stringBuffer.append(Me.f_sqlStrings.f_AND)
                End If
            jcontinue2:
                i += 1
            Loop
            End If
            jbreak2:
            Dim sqlStatement As String = JR.toString(stringBuffer)
            Dim rset As ResultSet = Me.executeSQLStatement(sqlStatement)
            Do While rset.[next]()
                field = rset.getString(requestedField)
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                    stringBuffer.delete(0, stringBuffer.length())
                    stringBuffer.append(Me.f_sqlStrings.f_SQL_STATEMENT_LABEL)
                    stringBuffer.append(sqlStatement)
                    stringBuffer.append(Me.f_sqlStrings.f_FIELD_VALUE)
                    stringBuffer.append(field)
                    Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_METHOD_GET_FIELD)
                End If
                Return field
            jcontinue3:
            Loop
            jbreak3:
            Return Nothing
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Dim sqlStatement As String = JR.toString(stringBuffer)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                Me.f_logUtil.put(JR.str(Me.f_FAILED_SQL_STATEMENT) & JR.str(sqlStatement), Me, Me.f_METHOD_GET_FIELD, e)
            End If
            Return JR.str(Me.f_FAILED_SQL_STATEMENT) & JR.str(sqlStatement)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function isSubsetOfEntry(ByVal key As String, ByVal value As String, ByVal columnsAndValues As HashMap) As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_SELECT)
        Try
            Dim keyArray As Object() = columnsAndValues.keySet().toArray()
            Dim size As Integer = keyArray.Length
            stringBuffer.append(Me.f_commonSeps.f_SPACE)
            stringBuffer.append(key)
            If True Then
            Dim i As Integer = 0
            Do While i < size
                stringBuffer.append(Me.f_commonSeps.f_SPACE)
                stringBuffer.append(JR.toString(keyArray(i)))
            jcontinue4:
                i += 1
            Loop
            End If
            jbreak4:
            stringBuffer.append(Me.f_sqlStrings.f_FROM)
            stringBuffer.append(Me.getTableName())
            stringBuffer.append(Me.f_sqlStrings.f_WHERE)
            stringBuffer.append(key)
            stringBuffer.append(Me.f_sqlStrings.f_EQUAL_QUOTE)
            stringBuffer.append(value)
            stringBuffer.append(Me.f_sqlStrings.f_CLOSE_QUOTE)
            Dim sqlStatement As String = JR.toString(stringBuffer)
            Dim rset As ResultSet = Me.executeSQLStatement(sqlStatement)
            Dim columnName As String = Nothing
            Dim field As String = Nothing
            Do While rset.[next]()
                Dim keyArray2 As Object() = columnsAndValues.keySet().toArray()
                Dim size2 As Integer = keyArray2.Length
                If True Then
                Dim i As Integer = 0
                Do While i < size2
                    columnName = JR.toString(keyArray2(i))
                    field = JR.toString(rset.getObject(columnName))
                    If JString.compareTo(field, CType(columnsAndValues.[get](columnName), String)) <> 0 Then
                        Return GLOBALS2.f_NOTASUBSET
                    End If
                jcontinue6:
                    i += 1
                Loop
                End If
                jbreak6:
            jcontinue5:
            Loop
            jbreak5:
            If rset.getRow() <> 1 Then
                Return GLOBALS2.f_NOTASUBSET
            Else
                Return GLOBALS2.f_ISASUBSET
            End If
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Dim sqlStatement As String = JR.toString(stringBuffer)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                Me.f_logUtil.put(JR.str(Me.f_FAILED_SQL_STATEMENT) & JR.str(sqlStatement), Me, Me.f_METHOD_IS_SUBSET_OF_ENTRY, e)
            End If
            Return JR.str(Me.f_FAILED_SQL_STATEMENT) & JR.str(sqlStatement)
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

