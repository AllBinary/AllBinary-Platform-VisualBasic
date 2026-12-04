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

    Public Class LogTableEntity
        Inherits AbSqlBean
        Implements LogTableEntityInterface
        Public f_tableName As String

        Private Sub jfields_LogTableEntity()
            Me.f_tableName = "log"
        End Sub
    

        Public Sub New()
            MyBase.New(New LogDbInitInfo())
            Me.jfields_LogTableEntity()
        
        Me.setTableName(Me.f_tableName)
        End Sub
    

        Public Overloads Function createTableStatement() As String
        Dim abeHttpRequestInfoData_ As AbeHttpRequestInfoData = AbeHttpRequestInfoData.getInstance()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_CREATE_TABLE).append(Me.f_tableName).append(Me.f_sqlStrings.f_START).append(Me.f_sqlStrings.f_ID).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(abeHttpRequestInfoData_.f_HTTP_USER_AGENT).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(abeHttpRequestInfoData_.f_REMOTE_HOST).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN).append(abeHttpRequestInfoData_.f_REMOTE_ADDRESS).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(abeHttpRequestInfoData_.f_REQUEST_FILE_PATH).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(abeHttpRequestInfoData_.f_REMOTE_PORT).append(Me.f_sqlTypeStrings.f_MAX_INT_UNSIGNED_NOT_NULL).append(EntryData.getInstance().f_TIMECREATED).append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL).append(Me.f_sqlStrings.f_PRIMARY_KEY).append(Me.f_sqlStrings.f_ID).append(Me.f_sqlStrings.f_END)
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function createTable() As String
        Return MyBase.createTable(Me.createTableStatement())
        End Function
    

        Public Overloads Overrides Sub deleteWhere(ByVal key As String, ByVal value As String)
        MyBase.deleteWhere(key, value)
        End Sub
    

        Public Overloads Overrides Sub insert(ByVal values As BasicArrayList)
        MyBase.insert(values)
        End Sub
    

        Public Overloads Overrides Function dropTable() As String
        Return MyBase.dropTable()
        End Function

        Private Sub jimpl_LogTableEntityInterface_deleteWhere_1(ByVal jp0 As String, ByVal jp1 As String) Implements LogTableEntityInterface.deleteWhere
            Me.deleteWhere(jp0, jp1)
        End Sub

        Private Sub jimpl_LogTableEntityInterface_insert_2(ByVal jp0 As BasicArrayList) Implements LogTableEntityInterface.insert
            Me.insert(jp0)
        End Sub

        Private Function jimpl_BasicDataTableInterface_createTable_1() As String Implements BasicDataTableInterface.createTable
            Return Me.createTable()
        End Function

        Private Function jimpl_BasicDataTableInterface_dropTable_2() As String Implements BasicDataTableInterface.dropTable
            Return Me.dropTable()
        End Function
    End Class

End Namespace

