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

    Public Class AbSqlRow
        Inherits AbSqlColumn
        Public f_logUtil As LogUtil
        Public f_EQUAL_QUOTE As String
        Public f_ESCAPE_QUOTES As String
        Public f_GET_ROW As String
        Public f_METHOD_GET_ROW As String
        Public f_METHOD_GET_ROWS As String
        Public f_METHOD_GET_ALL_ROWS As String
        Public f_METHOD_UPDATE_WHERE As String
        Public f_METHOD_GET_ROWS_WHERE_BETWEEN As String
        Public f_METHOD_DELETE_WHERE As String
        Public f_ROW_VALUE_LABEL As String
        Public f_ROW_VALUES_LABEL As String
        Public f_NO_RESULTS_IN_RESULT_SET As String
        Public f_COLUMN_NAME_LABEL As String
        Public f_INSERT_END As String

        Private Sub jfields_AbSqlRow()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_EQUAL_QUOTE = ("=" & """" & "")
            Me.f_ESCAPE_QUOTES = ("" & "\" & "" & """" & "")
            Me.f_GET_ROW = "Row Value: "
            Me.f_METHOD_GET_ROW = "getRow()"
            Me.f_METHOD_GET_ROWS = "getRows()"
            Me.f_METHOD_GET_ALL_ROWS = "getAllRows()"
            Me.f_METHOD_UPDATE_WHERE = "updateWhere()"
            Me.f_METHOD_GET_ROWS_WHERE_BETWEEN = "getRowsWhereBetween()"
            Me.f_METHOD_DELETE_WHERE = "deleteWhere()"
            Me.f_ROW_VALUE_LABEL = "Row Value: "
            Me.f_ROW_VALUES_LABEL = "Row Values: "
            Me.f_NO_RESULTS_IN_RESULT_SET = "No Results in ResultSet"
            Me.f_COLUMN_NAME_LABEL = "columnName: "
            Me.f_INSERT_END = "')"
        End Sub
    

        Public Sub New(ByVal databaseConnectionInfoInterface_ As DbConnectionInfo)
            MyBase.New(databaseConnectionInfoInterface_)
            Me.jfields_AbSqlRow()
        
        End Sub
    

        Public Overloads Function getValue(ByVal value As String) As String
        If StringValidationUtil.getInstance().isEmpty(value) Then
            Return Me.f_stringUtil.f_EMPTY_STRING
        Else
            Return value
        End If
        End Function
    

        Public Overridable Overloads Sub updateWhere(ByVal key As String, ByVal value As String, ByVal updatedKeyValuePairs As HashMap)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_UPDATE)
        stringBuffer.append(Me.getTableName())
        stringBuffer.append(Me.f_sqlStrings.f_SET)
        Try
            Dim keyArray As Object() = updatedKeyValuePairs.keySet().toArray()
            Dim size As Integer = keyArray.Length
            If True Then
            Dim i As Integer = 0
            Do While i < size
                Dim columnName As String = JR.toString(keyArray(i))
                stringBuffer.append(Me.f_commonSeps.f_SPACE)
                stringBuffer.append(columnName)
                stringBuffer.append(Me.f_EQUAL_QUOTE)
                Dim columnValue As String = CType(updatedKeyValuePairs.[get](columnName), String)
                If columnValue Is Nothing Then
                    columnValue = Me.f_stringUtil.f_EMPTY_STRING
                Else
                    columnValue = New Replace(Me.f_sqlStrings.f_CLOSE_QUOTE, Me.f_ESCAPE_QUOTES).all(columnValue)
                End If
                stringBuffer.append(Me.getValue(columnValue))
                stringBuffer.append(Me.f_sqlStrings.f_CLOSE_QUOTE)
                If i < (size - 1) Then
                    stringBuffer.append(Me.f_commonSeps.f_COMMA)
                End If
            jcontinue1:
                i += 1
            Loop
            End If
            jbreak1:
            stringBuffer.append(Me.f_sqlStrings.f_WHERE)
            stringBuffer.append(key)
            stringBuffer.append(Me.f_sqlStrings.f_EQUAL_QUOTE)
            stringBuffer.append(Me.getValue(value))
            stringBuffer.append(Me.f_sqlStrings.f_CLOSE_QUOTE)
            Dim sqlStatement As String = JR.toString(stringBuffer)
            Me.executeSQLStatement(sqlStatement)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(JR.str(Me.f_SUCCESS_SQL_STATEMENT) & JR.str(sqlStatement), Me, Me.f_METHOD_UPDATE_WHERE)
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                Me.f_logUtil.put(JR.str(Me.f_FAILED_SQL_STATEMENT) & JR.str(stringBuffer), Me, Me.f_METHOD_UPDATE_WHERE, e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub updateWhere(ByVal whereKeyValuePairs As HashMap, ByVal updatedKeyValuePairs As HashMap)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_UPDATE)
        stringBuffer.append(Me.getTableName())
        stringBuffer.append(Me.f_sqlStrings.f_SET)
        Try
            Dim keyArray As Object() = updatedKeyValuePairs.keySet().toArray()
            Dim size As Integer = keyArray.Length
            If True Then
            Dim i As Integer = 0
            Do While i < size
                Dim columnName As String = JR.toString(keyArray(i))
                stringBuffer.append(Me.f_commonSeps.f_SPACE)
                stringBuffer.append(columnName)
                stringBuffer.append(Me.f_EQUAL_QUOTE)
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                    Me.f_logUtil.putF(JR.str(Me.f_COLUMN_NAME_LABEL) & JR.str(columnName), Me, Me.f_METHOD_UPDATE_WHERE)
                End If
                Dim columnValue As String = CType(updatedKeyValuePairs.[get](columnName), String)
                If columnValue Is Nothing Then
                    columnValue = Me.f_stringUtil.f_EMPTY_STRING
                Else
                    columnValue = New Replace(Me.f_sqlStrings.f_CLOSE_QUOTE, Me.f_ESCAPE_QUOTES).all(columnValue)
                End If
                stringBuffer.append(Me.getValue(columnValue))
                stringBuffer.append(Me.f_sqlStrings.f_CLOSE_QUOTE)
                If i < (size - 1) Then
                    stringBuffer.append(Me.f_commonSeps.f_COMMA)
                End If
            jcontinue2:
                i += 1
            Loop
            End If
            jbreak2:
            stringBuffer.append(Me.f_sqlStrings.f_WHERE)
            Dim [set] As [Set] = whereKeyValuePairs.keySet()
            Dim keyArray2 As Object() = [set].toArray()
            Dim size2 As Integer = keyArray2.Length
            If True Then
            Dim i As Integer = 0
            Do While i < size2
                Dim key As String = CType(keyArray2(i), String)
                Dim value As String = CType(whereKeyValuePairs.[get](key), String)
                If True Then
                    stringBuffer.append(key)
                    stringBuffer.append(Me.f_sqlStrings.f_EQUAL_QUOTE)
                    stringBuffer.append(Me.getValue(value))
                    stringBuffer.append(Me.f_sqlStrings.f_CLOSE_QUOTE)
                    If i < (size2 - 1) Then
                        stringBuffer.append(Me.f_sqlStrings.f_AND)
                    End If
                End If
            jcontinue3:
                i += 1
            Loop
            End If
            jbreak3:
            Dim sqlStatement As String = JR.toString(stringBuffer)
            Me.executeSQLStatement(sqlStatement)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(JR.str(Me.f_SUCCESS_SQL_STATEMENT) & JR.str(sqlStatement), Me, Me.f_METHOD_UPDATE_WHERE)
            End If
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                Me.f_logUtil.put(JR.str(Me.f_FAILED_SQL_STATEMENT) & JR.str(stringBuffer), Me, Me.f_METHOD_UPDATE_WHERE, e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub deleteWhere(ByVal key As String, ByVal value As String)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_DELETE_u6)
        stringBuffer.append(Me.f_sqlStrings.f_FROM)
        stringBuffer.append(Me.getTableName())
        stringBuffer.append(Me.f_sqlStrings.f_WHERE)
        stringBuffer.append(key)
        stringBuffer.append(Me.f_sqlStrings.f_EQUAL_QUOTE)
        stringBuffer.append(value)
        stringBuffer.append(Me.f_sqlStrings.f_CLOSE_QUOTE)
        Try
            Dim sqlStatement As String = JR.toString(stringBuffer)
            Me.executeSQLStatement(sqlStatement)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(JR.str(Me.f_SUCCESS_SQL_STATEMENT) & JR.str(sqlStatement), Me, Me.f_METHOD_DELETE_WHERE)
            End If
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                Me.f_logUtil.put(JR.str(Me.f_FAILED_SQL_STATEMENT) & JR.str(JR.toString(stringBuffer)), Me, Me.f_METHOD_DELETE_WHERE, e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub deleteWhere(ByVal keysAndValues As HashMap)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_DELETE_u6)
        stringBuffer.append(Me.f_sqlStrings.f_FROM)
        stringBuffer.append(Me.getTableName())
        stringBuffer.append(Me.f_sqlStrings.f_WHERE)
        Try
            Dim [set] As [Set] = keysAndValues.keySet()
            Dim keyArray As Object() = [set].toArray()
            Dim size As Integer = keyArray.Length
            If True Then
            Dim i As Integer = 0
            Do While i < size
                Dim key As String = CType(keyArray(i), String)
                Dim value As String = JString.newString(CType(keysAndValues.[get](key), String))
                stringBuffer.append(key)
                stringBuffer.append(Me.f_sqlStrings.f_EQUAL_QUOTE)
                stringBuffer.append(Me.getValue(value))
                stringBuffer.append(Me.f_sqlStrings.f_CLOSE_QUOTE)
                If i < (size - 1) Then
                    stringBuffer.append(Me.f_sqlStrings.f_AND)
                End If
            jcontinue4:
                i += 1
            Loop
            End If
            jbreak4:
            Dim sqlStatement As String = JR.toString(stringBuffer)
            Me.executeSQLStatement(sqlStatement)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(JR.str(Me.f_SUCCESS_SQL_STATEMENT) & JR.str(sqlStatement), Me, Me.f_METHOD_DELETE_WHERE)
            End If
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                Me.f_logUtil.put(JR.str(Me.f_FAILED_SQL_STATEMENT) & JR.str(JR.toString(stringBuffer)), Me, Me.f_METHOD_DELETE_WHERE, e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub insert(ByVal values As BasicArrayList)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_INSERT_INTO)
        stringBuffer.append(Me.getTableName())
        stringBuffer.append(Me.f_sqlStrings.f_VALUES)
        Try
            If True Then
            Dim i As Integer = 0
            Do While i < (values.size() - 1)
                Dim value As String = Me.getValue(CType(values.[get](i), String))
                value = New Replace(Me.f_sqlStrings.f_ESCAPE, Me.f_sqlStrings.f_DOUBLE_ESCAPE).all(value)
                stringBuffer.append(value)
                stringBuffer.append(Me.f_sqlStrings.f_SINGLE_QUOTE_COMMA_SEP)
            jcontinue5:
                i += 1
            Loop
            End If
            jbreak5:
            Dim value As String = Me.getValue(CType(values.[get](values.size() - 1), String))
            value = New Replace(Me.f_sqlStrings.f_ESCAPE, Me.f_sqlStrings.f_DOUBLE_ESCAPE).all(value)
            stringBuffer.append(value)
            stringBuffer.append(Me.f_INSERT_END)
            Dim sqlStatement As String = JR.toString(stringBuffer)
            Me.executeSQLStatement(sqlStatement)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(JR.str(Me.f_SUCCESS_SQL_STATEMENT) & JR.str(sqlStatement), Me, Me.f_INSERT)
            End If
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                Me.f_logUtil.put(JR.str(Me.f_FAILED_SQL_STATEMENT) & JR.str(JR.toString(stringBuffer)), Me, Me.f_INSERT, e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function getRow(ByVal keysAndValues As HashMap) As HashMap
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_SELECT_ALL_FROM)
        stringBuffer.append(Me.getTableName())
        stringBuffer.append(Me.f_sqlStrings.f_WHERE)
        Try
            Dim result As HashMap = Nothing
            Dim [set] As [Set] = keysAndValues.keySet()
            Dim keyArray As Object() = [set].toArray()
            Dim size As Integer = keyArray.Length
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim key As String = CType(keyArray(index), String)
                Dim value As String = JString.newString(CType(keysAndValues.[get](key), String))
                stringBuffer.append(key)
                stringBuffer.append(Me.f_sqlStrings.f_EQUAL_QUOTE)
                stringBuffer.append(Me.getValue(value))
                stringBuffer.append(Me.f_sqlStrings.f_CLOSE_QUOTE)
                If index < (size - 1) Then
                    stringBuffer.append(Me.f_sqlStrings.f_AND)
                End If
            jcontinue6:
                index += 1
            Loop
            End If
            jbreak6:
            Dim sqlStatement As String = JR.toString(stringBuffer)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(JR.str(Me.f_sqlStrings.f_SQL_STATEMENT_LABEL) & JR.str(sqlStatement), Me, Me.f_METHOD_GET_ROW)
            End If
            Dim rset As ResultSet = Me.executeSQLStatement(sqlStatement)
            Dim resultSetMetaData As ResultSetMetaData = rset.getMetaData()
            Do While rset.[next]()
                result = Me.f_stdUtil.createHashMap()
                Dim columnCount As Integer = resultSetMetaData.getColumnCount()
                If True Then
                Dim index As Integer = 1
                Do While index <= columnCount
                    Dim columnName As String = resultSetMetaData.getColumnName(index)
                    Dim field As String = rset.getString(columnName)
                    result.put(columnName, field)
                jcontinue8:
                    index += 1
                Loop
                End If
                jbreak8:
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                    Me.f_logUtil.putF(JR.str(Me.f_ROW_VALUE_LABEL) & JR.str(JR.toString(result)), Me, Me.f_METHOD_GET_ROW)
                End If
                Return result
            jcontinue7:
            Loop
            jbreak7:
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                Me.f_logUtil.putF(Me.f_NO_RESULTS_IN_RESULT_SET, Me, Me.f_METHOD_GET_ROW)
            End If
            Return Nothing
        Catch jex6 As System.Exception
            Dim jt6 As Object = JR.throwable(jex6)
            If TypeOf jt6 Is JException Then
                Dim e As JException = jt6
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                Me.f_logUtil.put(JR.str(Me.f_FAILED_SQL_STATEMENT) & JR.str(stringBuffer), Me, Me.f_METHOD_GET_ROW, e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getRows(ByVal keysAndValues As HashMap) As BasicArrayList
        Return Me.getRows(keysAndValues, StringUtil.getInstance().f_EMPTY_STRING)
        End Function
    

        Public Overridable Overloads Function getRows(ByVal keysAndValues As HashMap, ByVal more As String) As BasicArrayList
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_SELECT_ALL_FROM)
        stringBuffer.append(Me.getTableName())
        stringBuffer.append(Me.f_sqlStrings.f_WHERE)
        Try
            Dim rows As BasicArrayList = New BasicArrayListD()
            Dim [set] As [Set] = keysAndValues.keySet()
            Dim keyArray As Object() = [set].toArray()
            Dim size As Integer = keyArray.Length
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim key As String = CType(keyArray(index), String)
                Dim value As String = JString.newString(CType(keysAndValues.[get](key), String))
                stringBuffer.append(key)
                stringBuffer.append(Me.f_sqlStrings.f_EQUAL_QUOTE)
                stringBuffer.append(Me.getValue(value))
                stringBuffer.append(Me.f_sqlStrings.f_CLOSE_QUOTE)
                If index < (size - 1) Then
                    stringBuffer.append(Me.f_sqlStrings.f_AND)
                End If
            jcontinue9:
                index += 1
            Loop
            End If
            jbreak9:
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(JR.str(Me.f_sqlStrings.f_SQL_STATEMENT_LABEL) & JR.str(stringBuffer), Me, Me.f_METHOD_GET_ROWS)
            End If
            stringBuffer.append(more)
            Dim sqlStatement As String = JR.toString(stringBuffer)
            Dim rset As ResultSet = Me.executeSQLStatement(sqlStatement)
            Dim resultSetMetaData As ResultSetMetaData = rset.getMetaData()
            Do While rset.[next]()
                Dim result As HashMap = Me.f_stdUtil.createHashMap()
                Dim columnCount As Integer = resultSetMetaData.getColumnCount()
                If True Then
                Dim index As Integer = 1
                Do While index <= columnCount
                    Dim columnName As String = resultSetMetaData.getColumnName(index)
                    Dim field As String = rset.getString(columnName)
                    result.put(columnName, field)
                jcontinue11:
                    index += 1
                Loop
                End If
                jbreak11:
                Dim resultAsString As String = JR.toString(result)
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                    Me.f_logUtil.putF(JR.str(Me.f_GET_ROW) & JR.str(resultAsString), Me, Me.f_METHOD_GET_ROWS)
                End If
                rows.add(result)
            jcontinue10:
            Loop
            jbreak10:
            Return rows
        Catch jex7 As System.Exception
            Dim jt7 As Object = JR.throwable(jex7)
            If TypeOf jt7 Is JException Then
                Dim e As JException = jt7
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                Me.f_logUtil.put(JR.str(Me.f_FAILED_SQL_STATEMENT) & JR.str(stringBuffer), Me, Me.f_METHOD_GET_ROWS, e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getAllRows() As BasicArrayList
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_SELECT_ALL_FROM)
        stringBuffer.append(Me.getTableName())
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(JR.str(Me.f_sqlStrings.f_SQL_STATEMENT_LABEL) & JR.str(stringBuffer), Me, Me.f_METHOD_GET_ALL_ROWS)
            End If
            Dim rows As BasicArrayList = New BasicArrayListD()
            Dim sqlStatement As String = JR.toString(stringBuffer)
            Dim rset As ResultSet = Me.executeSQLStatement(sqlStatement)
            Dim resultSetMetaData As ResultSetMetaData = rset.getMetaData()
            Do While rset.[next]()
                Dim result As HashMap = Me.f_stdUtil.createHashMap()
                Dim columnCount As Integer = resultSetMetaData.getColumnCount()
                If True Then
                Dim index As Integer = 1
                Do While index <= columnCount
                    Dim columnName As String = resultSetMetaData.getColumnName(index)
                    Dim field As String = rset.getString(columnName)
                    result.put(columnName, field)
                jcontinue13:
                    index += 1
                Loop
                End If
                jbreak13:
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                    Me.f_logUtil.putF(JR.str(Me.f_ROW_VALUES_LABEL) & JR.str(JR.toString(result)), Me, Me.f_METHOD_GET_ALL_ROWS)
                End If
                rows.add(result)
            jcontinue12:
            Loop
            jbreak12:
            Return rows
        Catch jex8 As System.Exception
            Dim jt8 As Object = JR.throwable(jex8)
            If TypeOf jt8 Is JException Then
                Dim e As JException = jt8
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                Me.f_logUtil.put(JR.str(Me.f_FAILED_SQL_STATEMENT) & JR.str(stringBuffer), Me, Me.f_METHOD_GET_ALL_ROWS, e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getRowsWhereBetween(ByVal whereKeyValuePairs As HashMap, ByVal betweenColumn As String, ByVal smallest As String, ByVal largest As String) As BasicArrayList
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_SELECT_ALL_FROM)
        stringBuffer.append(Me.getTableName())
        Try
            Dim rows As BasicArrayList = New BasicArrayListD()
            stringBuffer.append(Me.f_sqlStrings.f_WHERE)
            Dim [set] As [Set] = whereKeyValuePairs.keySet()
            Dim key As String = Nothing
            Dim value As String = Nothing
            Dim keyArray As Object() = [set].toArray()
            Dim size As Integer = keyArray.Length
            If True Then
            Dim index As Integer = 0
            Do While index < size
                key = CType(keyArray(index), String)
                value = CType(whereKeyValuePairs.[get](key), String)
                stringBuffer.append(key)
                stringBuffer.append(Me.f_sqlStrings.f_EQUAL_QUOTE)
                stringBuffer.append(Me.getValue(value))
                stringBuffer.append(Me.f_sqlStrings.f_CLOSE_QUOTE)
                stringBuffer.append(Me.f_sqlStrings.f_AND)
            jcontinue14:
                index += 1
            Loop
            End If
            jbreak14:
            stringBuffer.append(betweenColumn)
            stringBuffer.append(Me.f_sqlStrings.f_MORE_THAN_QUOTE)
            stringBuffer.append(smallest)
            stringBuffer.append(Me.f_sqlStrings.f_CLOSE_QUOTE)
            stringBuffer.append(Me.f_sqlStrings.f_AND)
            stringBuffer.append(betweenColumn)
            stringBuffer.append(Me.f_sqlStrings.f_LESS_THAN_QUOTE)
            stringBuffer.append(largest)
            stringBuffer.append(Me.f_sqlStrings.f_CLOSE_QUOTE)
            Dim sqlStatement As String = JR.toString(stringBuffer)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(JR.str(Me.f_sqlStrings.f_SQL_STATEMENT_LABEL) & JR.str(sqlStatement), Me, Me.f_METHOD_GET_ROWS_WHERE_BETWEEN)
            End If
            Dim rset As ResultSet = Me.executeSQLStatement(sqlStatement)
            Dim resultSetMetaData As ResultSetMetaData = rset.getMetaData()
            Dim result As HashMap = Nothing
            Dim columnNames As BasicArrayList = Nothing
            Dim columnCount As Integer = 0
            Dim columnName As String = Nothing
            Dim field As String = Nothing
            Do While rset.[next]()
                result = Me.f_stdUtil.createHashMap()
                columnNames = New BasicArrayListD()
                columnCount = resultSetMetaData.getColumnCount()
                If True Then
                Dim index As Integer = 1
                Do While index <= columnCount
                    columnName = resultSetMetaData.getColumnName(index)
                    field = rset.getString(columnName)
                    result.put(columnName, field)
                jcontinue16:
                    index += 1
                Loop
                End If
                jbreak16:
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                    Me.f_logUtil.putF(JR.str(Me.f_ROW_VALUE_LABEL) & JR.str(JR.toString(result)), Me, Me.f_METHOD_GET_ROWS_WHERE_BETWEEN)
                End If
                rows.add(result)
            jcontinue15:
            Loop
            jbreak15:
            Return rows
        Catch jex9 As System.Exception
            Dim jt9 As Object = JR.throwable(jex9)
            If TypeOf jt9 Is JException Then
                Dim e As JException = jt9
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                Me.f_logUtil.put(JR.str(Me.f_FAILED_SQL_STATEMENT) & JR.str(stringBuffer), Me, Me.f_METHOD_GET_ROWS_WHERE_BETWEEN, e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getRowsWhereBetween(ByVal betweenColumn As String, ByVal smallest As String, ByVal largest As String) As BasicArrayList
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_SELECT_ALL_FROM)
        stringBuffer.append(Me.getTableName())
        Try
            Dim rows As BasicArrayList = New BasicArrayListD()
            stringBuffer.append(Me.f_sqlStrings.f_WHERE)
            stringBuffer.append(betweenColumn)
            stringBuffer.append(Me.f_sqlStrings.f_MORE_THAN_QUOTE)
            stringBuffer.append(smallest)
            stringBuffer.append(Me.f_sqlStrings.f_CLOSE_QUOTE)
            stringBuffer.append(Me.f_sqlStrings.f_AND)
            stringBuffer.append(betweenColumn)
            stringBuffer.append(Me.f_sqlStrings.f_LESS_THAN_QUOTE)
            stringBuffer.append(largest)
            stringBuffer.append(Me.f_sqlStrings.f_CLOSE_QUOTE)
            Dim sqlStatement As String = JR.toString(stringBuffer)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(JR.str(Me.f_sqlStrings.f_SQL_STATEMENT_LABEL) & JR.str(sqlStatement), Me, Me.f_METHOD_GET_ROWS_WHERE_BETWEEN)
            End If
            Dim rset As ResultSet = Me.executeSQLStatement(sqlStatement)
            Dim resultSetMetaData As ResultSetMetaData = rset.getMetaData()
            Dim columnName As String = Nothing
            Dim field As String = Nothing
            Dim result As HashMap = Nothing
            Dim columnNames As BasicArrayList = Nothing
            Dim columnCount As Integer = 0
            Do While rset.[next]()
                result = Me.f_stdUtil.createHashMap()
                columnNames = New BasicArrayListD()
                columnCount = resultSetMetaData.getColumnCount()
                If True Then
                Dim index As Integer = 1
                Do While index <= columnCount
                    columnName = resultSetMetaData.getColumnName(index)
                    field = rset.getString(columnName)
                    result.put(columnName, field)
                jcontinue18:
                    index += 1
                Loop
                End If
                jbreak18:
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                    Me.f_logUtil.putF(JR.str(Me.f_ROW_VALUE_LABEL) & JR.str(JR.toString(result)), Me, Me.f_METHOD_GET_ROWS_WHERE_BETWEEN)
                End If
                rows.add(result)
            jcontinue17:
            Loop
            jbreak17:
            Return rows
        Catch jex10 As System.Exception
            Dim jt10 As Object = JR.throwable(jex10)
            If TypeOf jt10 Is JException Then
                Dim e As JException = jt10
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                Me.f_logUtil.put(JR.str(Me.f_FAILED_SQL_STATEMENT) & JR.str(stringBuffer), Me, Me.f_METHOD_GET_ROWS_WHERE_BETWEEN, e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

