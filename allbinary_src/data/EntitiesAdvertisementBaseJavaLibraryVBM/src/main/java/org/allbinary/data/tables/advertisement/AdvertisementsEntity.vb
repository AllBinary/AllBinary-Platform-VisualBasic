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

    Public Class AdvertisementsEntity
        Inherits AbSqlBean
        Implements AdvertisementsEntityInterface
        Public f_logUtil As LogUtil
        Public f_tableName As String
        Public f__INDEX As String

        Private Sub jfields_AdvertisementsEntity()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_tableName = "advertisements"
            Me.f__INDEX = "_index"
        End Sub
    

        Public Sub New()
            MyBase.New(New UserDbInitInfo())
            Me.jfields_AdvertisementsEntity()
        
        Me.setTableName(Me.f_tableName)
        End Sub
    

        Public Overridable Overloads Sub delete(ByVal value As String)
        Try
            MyBase.deleteWhere(EntryData.getInstance().f_ID, value)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_SUCCESS, Me, Me.f_commonStrings.f_delete_u0)
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, Me.f_commonStrings.f_delete_u0, e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function [get](ByVal storeName As String) As BasicArrayList
        Dim keysAndValues As HashMap = StdUtil.getInstance().createHashMap()
        keysAndValues.put(StoreFrontData.getInstance().f_NAME, storeName)
        Dim hashMapVector As BasicArrayList = MyBase.getRows(keysAndValues)
        Dim vector_ As BasicArrayList = New BasicArrayListD()
        Dim size As Integer = hashMapVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim hashMap As HashMap = CType(hashMapVector.[get](index), HashMap)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return vector_
        End Function
    

        Public Overridable Overloads Function [get](ByVal storeName As String, ByVal advertismentName As String) As AdvertisementInterface
        Dim keysAndValues As HashMap = StdUtil.getInstance().createHashMap()
        keysAndValues.put(StoreFrontData.getInstance().f_NAME, storeName)
        keysAndValues.put(AdvertisementData.getInstance().f_NAME, advertismentName)
        Dim hashMap As HashMap = MyBase.getRow(keysAndValues)
        Return Nothing
        End Function
    

        Public Overloads Function createTableStatement() As String
        Dim advertisementData_ As AdvertisementData = AdvertisementData.getInstance()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_CREATE_TABLE)
        stringBuffer.append(Me.getTableName()).append(Me.f_sqlStrings.f_START).append(advertisementData_.f_NAME).append(Me.f__INDEX).append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL).append(advertisementData_.f_NAME).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(StoreFrontData.getInstance().f_NAME).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(advertisementData_.f_DESCRIPTION).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(DynamicObjectData.f_NAME).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(EntryData.getInstance().f_TIMECREATED).append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL).append(EntryData.getInstance().f_LASTMODIFIED).append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL).append(Me.f_sqlStrings.f_PRIMARY_KEY).append(advertisementData_.f_NAME).append(Me.f_sqlStrings.f_END)
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function createTable() As String
        Dim returnStr As String = MyBase.createTable(Me.createTableStatement())
        Return returnStr
        End Function
    

        Public Overridable Overloads Sub update(ByVal updatedValues As HashMap)
        MyBase.updateWhere(EntryData.getInstance().f_ID, CType(updatedValues.[get](EntryData.getInstance().f_ID), String), updatedValues)
        End Sub
    

        Public Overloads Overrides Function dropTable() As String
        Return MyBase.dropTable()
        End Function
    

        Public Overloads Overrides Sub insert(ByVal values As BasicArrayList)
        MyBase.insert(values)
        End Sub

        Private Sub jimpl_AdvertisementsEntityInterface_delete_1(ByVal jp0 As String) Implements AdvertisementsEntityInterface.delete
            Me.delete(jp0)
        End Sub

        Private Sub jimpl_AdvertisementsEntityInterface_insert_2(ByVal jp0 As BasicArrayList) Implements AdvertisementsEntityInterface.insert
            Me.insert(jp0)
        End Sub

        Private Sub jimpl_AdvertisementsEntityInterface_update_3(ByVal jp0 As HashMap) Implements AdvertisementsEntityInterface.update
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

