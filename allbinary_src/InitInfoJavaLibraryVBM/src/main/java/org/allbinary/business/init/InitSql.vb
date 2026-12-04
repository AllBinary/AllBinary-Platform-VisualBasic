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

    Public Class InitSql
        Public f_stringUtil As StringUtil
        Public f_commonSeps As CommonSeps
        Public f_sqlTypeStrings As SqlTypeStrings
        Public f_sqlStrings As SqlStrings
        Public f_stdUtil As StdUtil
        Public f_INSERT As String
        Public f_UPDATE As String
        Public f_databaseConnectionInfoInterface As DbConnectionInfo
        Public f_userid As String
        Public f_password As String
        Public f_tableName As String
        Public f_conn As Connection
        Public f_useridAndPassword As Boolean
        Public f_SUCCESS_SQL_STATEMENT As String
        Public f_FAILED_SQL_STATEMENT As String
        Public f_INIT_SQL As String
        Public f_commonStrings As CommonStrings
        Public f_EQUAL_QUOTE As String
        Public f_METHOD_GET_ROW As String
        Public f_METHOD_UPDATE_WHERE As String
        Public f_ROW_VALUE_LABEL As String
        Public f_NO_RESULTS_IN_RESULT_SET As String
        Public f_INSERT_END As String

        Private Sub jfields_InitSql()
            Me.f_stringUtil = StringUtil.getInstance()
            Me.f_commonSeps = CommonSeps.getInstance()
            Me.f_sqlTypeStrings = SqlTypeStrings.getInstance()
            Me.f_sqlStrings = SqlStrings.getInstance()
            Me.f_stdUtil = StdUtil.getInstance()
            Me.f_INSERT = "insert"
            Me.f_UPDATE = "update"
            Me.f_SUCCESS_SQL_STATEMENT = ("Success" & ChrW(10) & "SQL Statement: ")
            Me.f_FAILED_SQL_STATEMENT = ("Failed" & ChrW(10) & "SQL Statement: ")
            Me.f_INIT_SQL = "InitSql"
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_EQUAL_QUOTE = ("=" & """" & "")
            Me.f_METHOD_GET_ROW = "getRow()"
            Me.f_METHOD_UPDATE_WHERE = "updateWhere()"
            Me.f_ROW_VALUE_LABEL = "Row Value: "
            Me.f_NO_RESULTS_IN_RESULT_SET = "No Results in ResultSet"
            Me.f_INSERT_END = "')"
        End Sub
    

        Public Sub New(ByVal databaseConnectionInfoInterface_ As DbConnectionInfo)
            Me.jfields_InitSql()
        Me.setDatabaseConnectionInfoInterface(databaseConnectionInfoInterface_)
        End Sub
    

        Public Overridable Overloads Sub setTable(ByVal tableName As String)
        Me.f_tableName = tableName
        End Sub
    

        Public Overridable Overloads Sub setDatabaseConnectionInfoInterface(ByVal databaseConnectionInfoInterface_ As DbConnectionInfo)
        Me.f_databaseConnectionInfoInterface = databaseConnectionInfoInterface_
        End Sub
    

        Public Overridable Overloads Function createTable(ByVal tableData As String) As Boolean
        Try
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("Creating Table: ")
            stringBuffer.append(tableData)
            PreLogUtil.put(JR.toString(stringBuffer), Me.f_INIT_SQL, "createTable()")
            Me.executeSQLStatement(tableData)
            Return True
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                PreLogUtil.putOE(Me.f_commonStrings.f_EXCEPTION, Me.f_INIT_SQL, "createTable()", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function dropTable() As Boolean
        Dim sqlStatement As String = JR.str(Me.f_sqlStrings.f_DROP_TABLE) & JR.str(Me.f_tableName)
        Try
            Me.executeSQLStatement(sqlStatement)
            Return True
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                PreLogUtil.putOE(Me.f_commonStrings.f_EXCEPTION, Me.f_INIT_SQL, "dropTables()", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getRow(ByVal keysAndValues As HashMap) As HashMap
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_SELECT_ALL_FROM)
        stringBuffer.append(Me.f_tableName)
        stringBuffer.append(Me.f_sqlStrings.f_WHERE)
        Try
            Dim result As HashMap = Nothing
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
            jcontinue1:
                i += 1
            Loop
            End If
            jbreak1:
            Dim sqlStatement As String = JR.toString(stringBuffer)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                PreLogUtil.put(JR.str(Me.f_sqlStrings.f_SQL_STATEMENT_LABEL) & JR.str(sqlStatement), Me.f_INIT_SQL, Me.f_METHOD_GET_ROW)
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
                jcontinue3:
                    index += 1
                Loop
                End If
                jbreak3:
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                    PreLogUtil.put(JR.str(Me.f_ROW_VALUE_LABEL) & JR.str(JR.toString(result)), Me.f_INIT_SQL, Me.f_METHOD_GET_ROW)
                End If
                Return result
            jcontinue2:
            Loop
            jbreak2:
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                PreLogUtil.put(Me.f_NO_RESULTS_IN_RESULT_SET, Me.f_INIT_SQL, Me.f_METHOD_GET_ROW)
            End If
            Return Nothing
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                PreLogUtil.putOE(JR.str(Me.f_FAILED_SQL_STATEMENT) & JR.str(stringBuffer), Me.f_INIT_SQL, Me.f_METHOD_GET_ROW, e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Sub updateWhere(ByVal key As String, ByVal value As String, ByVal updatedKeyValuePairs As HashMap)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_UPDATE)
        stringBuffer.append(Me.f_tableName)
        stringBuffer.append(Me.f_sqlStrings.f_SET)
        Try
            Dim columnArray As Object() = updatedKeyValuePairs.keySet().toArray()
            Dim size As Integer = columnArray.Length
            If True Then
            Dim i As Integer = 0
            Do While i < size
                Dim columnName As String = JR.toString(columnArray(i))
                stringBuffer.append(Me.f_commonSeps.f_SPACE)
                stringBuffer.append(columnName)
                stringBuffer.append(Me.f_EQUAL_QUOTE)
                Dim columnValue As String = CType(updatedKeyValuePairs.[get](columnName), String)
                If columnValue Is Nothing Then
                    columnValue = Me.f_stringUtil.f_EMPTY_STRING
                Else
                End If
                stringBuffer.append(Me.getValue(columnValue))
                stringBuffer.append(Me.f_sqlStrings.f_CLOSE_QUOTE)
                If i < (size - 1) Then
                    stringBuffer.append(Me.f_commonSeps.f_COMMA)
                End If
            jcontinue4:
                i += 1
            Loop
            End If
            jbreak4:
            stringBuffer.append(Me.f_sqlStrings.f_WHERE)
            stringBuffer.append(key)
            stringBuffer.append(Me.f_sqlStrings.f_EQUAL_QUOTE)
            stringBuffer.append(Me.getValue(value))
            stringBuffer.append(Me.f_sqlStrings.f_CLOSE_QUOTE)
            Dim sqlStatement As String = JR.toString(stringBuffer)
            Me.executeSQLStatement(sqlStatement)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                PreLogUtil.put(JR.str(Me.f_SUCCESS_SQL_STATEMENT) & JR.str(sqlStatement), Me.f_INIT_SQL, Me.f_METHOD_UPDATE_WHERE)
            End If
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                PreLogUtil.putOE(JR.str(Me.f_FAILED_SQL_STATEMENT) & JR.str(stringBuffer), Me.f_INIT_SQL, Me.f_METHOD_UPDATE_WHERE, e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub insert(ByVal values As BasicArrayList)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_INSERT_INTO)
        stringBuffer.append(Me.f_tableName)
        stringBuffer.append(Me.f_sqlStrings.f_VALUES)
        Try
            Dim size As Integer = values.size()
            If True Then
            Dim i As Integer = 0
            Do While i < (size - 1)
                Dim value As String = Me.getValue(CType(values.[get](i), String))
                stringBuffer.append(value)
                stringBuffer.append(Me.f_sqlStrings.f_SINGLE_QUOTE_COMMA_SEP)
            jcontinue5:
                i += 1
            Loop
            End If
            jbreak5:
            Dim value As String = Me.getValue(CType(values.[get](values.size() - 1), String))
            stringBuffer.append(value)
            stringBuffer.append(Me.f_INSERT_END)
            Dim sqlStatement As String = JR.toString(stringBuffer)
            Me.executeSQLStatement(sqlStatement)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                PreLogUtil.put(JR.str(Me.f_SUCCESS_SQL_STATEMENT) & JR.str(sqlStatement), Me.f_INIT_SQL, Me.f_INSERT)
            End If
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                PreLogUtil.putOE(JR.str(Me.f_FAILED_SQL_STATEMENT) & JR.str(JR.toString(stringBuffer)), Me.f_INIT_SQL, Me.f_INSERT, e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Function getValue(ByVal value As String) As String
        If StringValidationUtil.getInstance().isEmpty(value) Then
            Return Me.f_stringUtil.f_EMPTY_STRING
        Else
            Return value
        End If
        End Function
    

        Public Overridable Overloads Function executeSQLStatement(ByVal statement As String) As ResultSet
        Try
            If Me.f_conn Is Nothing Then
                Me.initialize()
            End If
            Dim stmt As Statement = Me.f_conn.createStatement()
            stmt.execute(statement)
            Dim rset As ResultSet = stmt.getResultSet()
            stmt.close()
            Return rset
        Catch jex6 As System.Exception
            Dim jt6 As Object = JR.throwable(jex6)
            If TypeOf jt6 Is SQLException Then
                Dim e As SQLException = jt6
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                PreLogUtil.putOE(Me.f_commonStrings.f_EXCEPTION, Me.f_INIT_SQL, "executeSQLStatement()", e)
            End If
            Throw JR.toThrow(e)
            ElseIf TypeOf jt6 Is JException Then
                Dim e As JException = jt6
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                PreLogUtil.putOE(Me.f_commonStrings.f_EXCEPTION, Me.f_INIT_SQL, "executeSQLStatement()", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Sub createConnection()
        Try
            If Me.f_useridAndPassword = True Then
                Me.f_conn = DriverManager.getConnection(Me.f_databaseConnectionInfoInterface.getUrl(), Me.f_userid, Me.f_password)
            Else
                Me.f_conn = DriverManager.getConnection(Me.f_databaseConnectionInfoInterface.getUrl())
            End If
        Catch jex7 As System.Exception
            Dim jt7 As Object = JR.throwable(jex7)
            If TypeOf jt7 Is SQLException Then
                Dim se As SQLException = jt7
            PreLogUtil.putOE(Me.f_commonStrings.f_EXCEPTION, Me.f_INIT_SQL, "createConnection()", se)
            Throw JR.toThrow(se)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub initialize()
        Try
            Try
                Dim jdbcDriver As String = Me.f_databaseConnectionInfoInterface.getJdbcDriver()
                PreLogUtil.put(JR.toString(New StringMaker().append("Loading DbConnnectionInfo: ").append(JR.getClass(Me.f_databaseConnectionInfoInterface)).append(" Driver: ").append(jdbcDriver)), Me.f_INIT_SQL, "initialize()")
                String.forName(jdbcDriver).newInstance()
            Catch jex9 As System.Exception
                Dim jt9 As Object = JR.throwable(jex9)
                If TypeOf jt9 Is JException Then
                    Dim e As JException = jt9
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                    PreLogUtil.putOE("LoadDriver Failed: " & JR.str(Me.f_databaseConnectionInfoInterface.getJdbcDriver()), Me.f_INIT_SQL, "initialize()", e)
                End If
                Throw JR.toThrow(e)
                Else
                    Throw
                End If
            End Try
            If (Me.f_userid Is Nothing) AndAlso (Me.f_password Is Nothing) Then
                Me.f_useridAndPassword = True
            End If
            Me.createConnection()
        Catch jex8 As System.Exception
            Dim jt8 As Object = JR.throwable(jex8)
            If TypeOf jt8 Is JException Then
                Dim se As JException = jt8
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                PreLogUtil.putOE(Me.f_commonStrings.f_EXCEPTION, Me.f_INIT_SQL, "initialize()", se)
            End If
            Throw JR.toThrow(se)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function getDatabaseConnectionInfoInterface() As DatabaseConnectionInfoInterface
        Return Me.f_databaseConnectionInfoInterface
        End Function
    End Class

End Namespace

