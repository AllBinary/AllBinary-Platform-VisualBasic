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

    Public Class QuoteRequestEntity
        Inherits AbSqlBean
        Implements QuoteRequestEntityInterface
        Public f_logUtil As LogUtil
        Public f_tableName As String

        Private Sub jfields_QuoteRequestEntity()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_tableName = "quoterequest"
        End Sub
    

        Public Sub New()
            MyBase.New(New UserDbInitInfo())
            Me.jfields_QuoteRequestEntity()
        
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
    

        Public Overridable Overloads Function [get](ByVal userName As String, ByVal id_ As Integer) As QuoteRequest
        Dim row As HashMap = StdUtil.getInstance().createHashMap()
        row.put(UserData.f_USERNAME, userName)
        row.put(QuoteRequestData.getInstance().f_ID, JInteger.toString(id_))
        Dim quoteRequestHashMap As HashMap = MyBase.getRow(row)
        If quoteRequestHashMap IsNot Nothing Then
            Return New QuoteRequest(quoteRequestHashMap)
        Else
            Return Nothing
        End If
        End Function
    

        Public Overridable Overloads Function getIds(ByVal userName As String) As BasicArrayList
        Return MyBase.getColumnWhere(QuoteRequestData.getInstance().f_ID, UserData.f_USERNAME, userName)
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
    

        Public Overloads Function createTableStatement() As String
        Dim quoteRequestData_ As QuoteRequestData = QuoteRequestData.getInstance()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_CREATE_TABLE).append(Me.f_tableName).append(Me.f_sqlStrings.f_START)
        stringBuffer.append(quoteRequestData_.f_ID).append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL)
        stringBuffer.append(UserData.f_USERNAME)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(quoteRequestData_.f_PROJECT_INFO)
        stringBuffer.append(Me.f_sqlTypeStrings.f_BLOB_NOT_NULL)
        stringBuffer.append(quoteRequestData_.f_CUSTOMER_COMMENTS)
        stringBuffer.append(Me.f_sqlTypeStrings.f_BLOB_NOT_NULL)
        stringBuffer.append(quoteRequestData_.f_BUDGET)
        stringBuffer.append(Me.f_sqlTypeStrings.f_BLOB_NOT_NULL)
        stringBuffer.append(quoteRequestData_.f_TIMEFRAME)
        stringBuffer.append(Me.f_sqlTypeStrings.f_BLOB_NOT_NULL)
        stringBuffer.append(quoteRequestData_.f_COMMENTS)
        stringBuffer.append(Me.f_sqlTypeStrings.f_BLOB_NOT_NULL)
        stringBuffer.append(EntryData.getInstance().f_TIMECREATED)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL)
        stringBuffer.append(EntryData.getInstance().f_LASTMODIFIED)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL)
        stringBuffer.append(Me.f_sqlStrings.f_PRIMARY_KEY)
        stringBuffer.append(quoteRequestData_.f_ID)
        stringBuffer.append(Me.f_sqlStrings.f_END)
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function createTable() As String
        Return MyBase.createTable(Me.createTableStatement())
        End Function
    

        Public Overloads Overrides Function dropTable() As String
        Dim result As String = JString.newString(MyBase.dropTable())
        Return result
        End Function
    

        Public Overridable Overloads Sub update(ByVal userName As String, ByVal updatedValues As HashMap)
        MyBase.updateWhere(UserData.f_USERNAME, userName, updatedValues)
        End Sub

        Private Function jimpl_QuoteRequestEntityInterface_get_1(ByVal jp0 As String, ByVal jp1 As Integer) As QuoteRequest Implements QuoteRequestEntityInterface.[get]
            Return Me.[get](jp0, jp1)
        End Function

        Private Function jimpl_QuoteRequestEntityInterface_getIds_2(ByVal jp0 As String) As BasicArrayList Implements QuoteRequestEntityInterface.getIds
            Return Me.getIds(jp0)
        End Function

        Private Sub jimpl_QuoteRequestEntityInterface_deleteWhere_3(ByVal jp0 As String, ByVal jp1 As String) Implements QuoteRequestEntityInterface.deleteWhere
            Me.deleteWhere(jp0, jp1)
        End Sub

        Private Sub jimpl_QuoteRequestEntityInterface_insert_4(ByVal jp0 As BasicArrayList) Implements QuoteRequestEntityInterface.insert
            Me.insert(jp0)
        End Sub

        Private Sub jimpl_QuoteRequestEntityInterface_update_5(ByVal jp0 As String, ByVal jp1 As HashMap) Implements QuoteRequestEntityInterface.update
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

