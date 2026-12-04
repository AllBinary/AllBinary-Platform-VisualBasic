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

    Public Class AdvertisementAreasEntity
        Inherits AbSqlBean
        Implements AdvertisementAreasEntityInterface
        Public f_logUtil As LogUtil
        Public f_tableName As String

        Private Sub jfields_AdvertisementAreasEntity()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_tableName = "advertisements"
        End Sub
    

        Public Sub New()
            MyBase.New(New UserDbInitInfo())
            Me.jfields_AdvertisementAreasEntity()
        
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
            If hashMap IsNot Nothing Then
                vector_.add(CType(New AdvertisementArea(hashMap), AdvertisementAreaInterface))
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return vector_
        End Function
    

        Public Overridable Overloads Function [get](ByVal storeName As String, ByVal advertisementAreaName As String) As AdvertisementAreaInterface
        Dim keysAndValues As HashMap = StdUtil.getInstance().createHashMap()
        keysAndValues.put(StoreFrontData.getInstance().f_NAME, storeName)
        keysAndValues.put(AdvertisementAreaData.getInstance().f_NAME, advertisementAreaName)
        Dim hashMap As HashMap = MyBase.getRow(keysAndValues)
        If hashMap IsNot Nothing Then
            Return CType(New AdvertisementArea(hashMap), AdvertisementAreaInterface)
        Else
            Return Nothing
        End If
        End Function
    

        Public Overloads Function createTableStatement() As String
        Dim advertisementAreaData_ As AdvertisementAreaData = AdvertisementAreaData.getInstance()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_CREATE_TABLE)
        stringBuffer.append(Me.getTableName())
        stringBuffer.append(Me.f_sqlStrings.f_START)
        stringBuffer.append(advertisementAreaData_.f_NAME).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(StoreFrontData.getInstance().f_NAME).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(advertisementAreaData_.f_DESCRIPTION).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(advertisementAreaData_.f_CONSTRAINTS).append(Me.f_sqlTypeStrings.f_BLOB_NOT_NULL).append(AdvertisementCampaignData.getInstance().f_NAME).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(EntryData.getInstance().f_TIMECREATED).append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL).append(EntryData.getInstance().f_LASTMODIFIED).append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL).append(Me.f_sqlStrings.f_PRIMARY_KEY).append(advertisementAreaData_.f_NAME).append(Me.f_sqlStrings.f_END)
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function createTable() As String
        Dim returnStr As String = MyBase.createTable(Me.createTableStatement())
        Return returnStr
        End Function
    

        Public Overridable Overloads Sub update(ByVal updatedValues As HashMap)
        MyBase.updateWhere(AdvertisementAreaData.getInstance().f_NAME, CType(updatedValues.[get](AdvertisementAreaData.getInstance().f_NAME), String), updatedValues)
        End Sub
    

        Public Overloads Overrides Function dropTable() As String
        Return MyBase.dropTable()
        End Function
    

        Public Overloads Overrides Sub insert(ByVal values As BasicArrayList)
        MyBase.insert(values)
        End Sub

        Private Function jimpl_AdvertisementAreasEntityInterface_get_1(ByVal jp0 As String) As BasicArrayList Implements AdvertisementAreasEntityInterface.[get]
            Return Me.[get](jp0)
        End Function

        Private Function jimpl_AdvertisementAreasEntityInterface_get_2(ByVal jp0 As String, ByVal jp1 As String) As AdvertisementAreaInterface Implements AdvertisementAreasEntityInterface.[get]
            Return Me.[get](jp0, jp1)
        End Function

        Private Sub jimpl_AdvertisementAreasEntityInterface_delete_3(ByVal jp0 As String) Implements AdvertisementAreasEntityInterface.delete
            Me.delete(jp0)
        End Sub

        Private Sub jimpl_AdvertisementAreasEntityInterface_insert_4(ByVal jp0 As BasicArrayList) Implements AdvertisementAreasEntityInterface.insert
            Me.insert(jp0)
        End Sub

        Private Sub jimpl_AdvertisementAreasEntityInterface_update_5(ByVal jp0 As HashMap) Implements AdvertisementAreasEntityInterface.update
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

