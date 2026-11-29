' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2002 AllBinary 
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

    Public Class IdGeneratorEntity
        Inherits AbSqlBean
        Implements IdGeneratorEntityInterface
        Public f_logUtil As LogUtil
        Public f_tableName As String
        Public f_tableData As String
        Public f_NAME As String
        Public f_VALUE As String

        Private Sub jfields_IdGeneratorEntity()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_tableName = "idgenerator"
            Me.f_NAME = "NAME"
            Me.f_VALUE = "VALUE"
        End Sub
    

        Public Sub New()
            MyBase.New(New UserDbInitInfo())
            Me.jfields_IdGeneratorEntity()
        
        Me.f_tableData = JR.toString(New StringMaker().append(Me.f_sqlStrings.f_CREATE_TABLE).append(Me.f_tableName).append(Me.f_sqlStrings.f_START).append(Me.f_NAME).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(Me.f_VALUE).append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL).append(Me.f_sqlStrings.f_PRIMARY_KEY).append(Me.f_NAME).append(Me.f_sqlStrings.f_END))
        MyBase.setTableName(Me.f_tableName)
        End Sub
    

        Public Overridable Overloads Function [get](ByVal name As String) As Object
        Dim keysAndValues As HashMap = StdUtil.getInstance().createHashMap()
        keysAndValues.put(Me.f_NAME, name)
        Dim hashMap As HashMap = MyBase.getRow(keysAndValues)
        If JString.compareTo((CType(hashMap.[get](Me.f_NAME), String)), name) <> 0 Then
            Throw JR.toThrow(New JException("results do not match"))
        End If
        Dim value As String = CType(hashMap.[get](Me.f_VALUE), String)
        Return JLong.parseLong(value)
        End Function
    

        Public Overloads Overrides Sub insert(ByVal values As BasicArrayList)
        Try
            MyBase.insert(values)
            Me.f_logUtil.putF(Me.f_commonStrings.f_SUCCESS, Me, Me.f_INSERT)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, Me.f_INSERT, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub delete(ByVal value As String)
        Try
            MyBase.deleteWhere(Me.f_NAME, value)
            Me.f_logUtil.putF(Me.f_commonStrings.f_SUCCESS, Me, Me.f_commonStrings.f_delete_u0)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, Me.f_commonStrings.f_delete_u0, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub update(ByVal name As String, ByVal value As Object)
        Dim map As HashMap = StdUtil.getInstance().createHashMap()
        map.put(Me.f_NAME, name)
        map.put(Me.f_VALUE, JR.toString(value))
        Me.update(map)
        End Sub
    

        Public Overridable Overloads Sub update(ByVal hashMap As HashMap)
        MyBase.updateWhere(Me.f_NAME, CType(hashMap.[get](Me.f_NAME), String), hashMap)
        End Sub
    

        Public Overridable Overloads Function createTable() As String
        Dim returnStr As String = MyBase.createTable(Me.f_tableData)
        Return returnStr
        End Function
    

        Public Overloads Overrides Function dropTable() As String
        Return MyBase.dropTable()
        End Function
    

        Public Overloads Overrides Sub deleteWhere(ByVal key As String, ByVal value As String)
        MyBase.deleteWhere(key, value)
        End Sub

        Private Function jimpl_IdGeneratorEntityInterface_get_1(ByVal jp0 As String) As Object Implements IdGeneratorEntityInterface.[get]
            Return Me.[get](jp0)
        End Function

        Private Sub jimpl_IdGeneratorEntityInterface_deleteWhere_2(ByVal jp0 As String, ByVal jp1 As String) Implements IdGeneratorEntityInterface.deleteWhere
            Me.deleteWhere(jp0, jp1)
        End Sub

        Private Sub jimpl_IdGeneratorEntityInterface_insert_3(ByVal jp0 As BasicArrayList) Implements IdGeneratorEntityInterface.insert
            Me.insert(jp0)
        End Sub

        Private Sub jimpl_IdGeneratorEntityInterface_update_4(ByVal jp0 As HashMap) Implements IdGeneratorEntityInterface.update
            Me.update(jp0)
        End Sub

        Private Function jimpl_BasicDataTableInterface_createTable_1() As String Implements BasicDataTableInterface.createTable
            Return Me.createTable()
        End Function

        Private Function jimpl_BasicDataTableInterface_dropTable_2() As String Implements BasicDataTableInterface.dropTable
            Return Me.dropTable()
        End Function
    End Class

End Namespace

