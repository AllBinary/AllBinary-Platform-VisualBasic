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

    Public Class CategoryEntity
        Inherits AbSqlBean
        Implements CategoryEntityInterface
        Public f_logUtil As LogUtil
        Public f_tableName As String

        Private Sub jfields_CategoryEntity()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_tableName = "categories"
        End Sub
    

        Public Sub New(ByVal categoryFactoryInterface_ As CategoryFactoryInterface)
            MyBase.New(New InventoryDbInitInfo())
            Me.jfields_CategoryEntity()
        
        Me.setTableName(Me.f_tableName)
        End Sub
    

        Public Sub New()
            MyBase.New(New InventoryDbInitInfo())
            Me.jfields_CategoryEntity()
        
        Me.setTableName(Me.f_tableName)
        End Sub
    

        Public Overloads Overrides Sub insert(ByVal category_ As Category)
        Try
            Dim categoryVector As BasicArrayList = category_.toVector()
            Dim values As BasicArrayList = New BasicArrayListD()
            values.add(categoryVector.[get](0))
            values.add(categoryVector.[get](1))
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
    

        Public Overridable Overloads Sub delete(ByVal value As String)
        Try
            MyBase.deleteWhere(CategoryData.getInstance().f_NAME, value)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_SUCCESS, Me, Me.f_commonStrings.f_delete_u0)
            End If
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, Me.f_commonStrings.f_delete_u0, e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Function createTableStatement() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_CREATE_TABLE)
        stringBuffer.append(Me.f_tableName)
        stringBuffer.append(Me.f_sqlStrings.f_START)
        stringBuffer.append(CategoryData.getInstance().f_NAME)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(CategoryData.getInstance().f_LEVEL)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL)
        stringBuffer.append(Me.f_sqlStrings.f_PRIMARY_KEY)
        stringBuffer.append(CategoryData.getInstance().f_NAME)
        stringBuffer.append(Me.f_sqlStrings.f_END)
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function createTable() As String
        Return MyBase.createTable(Me.createTableStatement())
        End Function
    

        Public Overridable Overloads Sub update(ByVal updatedValues As HashMap)
        MyBase.updateWhere(CategoryData.getInstance().f_NAME, CType(updatedValues.[get](CategoryData.getInstance().f_NAME), String), updatedValues)
        End Sub
    

        Public Overloads Overrides Function dropTable() As String
        Return MyBase.dropTable()
        End Function
    

        Public Overloads Overrides Sub insert(ByVal values As BasicArrayList)
        MyBase.insert(values)
        End Sub

        Private Sub jimpl_CategoryEntityInterface_delete_1(ByVal jp0 As String) Implements CategoryEntityInterface.delete
            Me.delete(jp0)
        End Sub

        Private Sub jimpl_CategoryEntityInterface_insert_2(ByVal jp0 As BasicArrayList) Implements CategoryEntityInterface.insert
            Me.insert(jp0)
        End Sub

        Private Sub jimpl_CategoryEntityInterface_update_3(ByVal jp0 As HashMap) Implements CategoryEntityInterface.update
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

