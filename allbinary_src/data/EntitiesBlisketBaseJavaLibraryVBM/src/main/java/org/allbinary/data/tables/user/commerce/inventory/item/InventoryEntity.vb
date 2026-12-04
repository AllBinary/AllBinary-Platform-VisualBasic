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

    Public Class InventoryEntity
        Inherits AbSqlBean
        Implements InventoryEntityInterface
        Public f_logUtil As LogUtil
        Public f_basicItemData As BasicItemData
        Public f_tableName As String

        Private Sub jfields_InventoryEntity()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_basicItemData = BasicItemData.getInstance()
            Me.f_tableName = "basicinventory"
        End Sub
    

        Public Sub New()
            MyBase.New(New InventoryDbInitInfo())
            Me.jfields_InventoryEntity()
        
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
    

        Public Overridable Overloads Sub delete(ByVal value As String)
        Try
            MyBase.deleteWhere(Me.f_basicItemData.f_ID, value)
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
    

        Public Overridable Overloads Function getItems(ByVal storeFrontInterface_ As StoreFrontInterface) As BasicArrayList
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
            Me.f_logUtil.putF("Getting Items For: " & JR.str(storeFrontInterface_.getName()), Me, "getItems")
        End If
        Dim itemVector As BasicArrayList = New BasicArrayListD()
        Dim keysAndValues As HashMap = StdUtil.getInstance().createHashMap()
        Dim itemHashMapVector As BasicArrayList = MyBase.getRows(keysAndValues)
        Dim size As Integer = itemHashMapVector.size()
        If True Then
        Dim i As Integer = 0
        Do While i < size
            Dim itemHashMap As HashMap = CType(itemHashMapVector.[get](i), HashMap)
            If itemHashMap IsNot Nothing Then
                Dim category As String = CType(itemHashMap.[get](Me.f_basicItemData.f_CATEGORY), String)
                If (Not (StringValidationUtil.getInstance().isEmpty(category))) AndAlso JString.startsWith(category, storeFrontInterface_.getCategoryPath()) Then
                    itemVector.add(New BasicItem(itemHashMap))
                End If
            End If
        jcontinue1:
            i += 1
        Loop
        End If
        jbreak1:
        Return itemVector
        End Function
    

        Public Overridable Overloads Function getItem(ByVal id_ As String) As ItemInterface
        Dim keysAndValues As HashMap = StdUtil.getInstance().createHashMap()
        keysAndValues.put(Me.f_basicItemData.f_ID, id_)
        Dim itemHashMap As HashMap = MyBase.getRow(keysAndValues)
        If itemHashMap IsNot Nothing Then
            Return New BasicItem(itemHashMap)
        Else
            Return Nothing
        End If
        End Function
    

        Public Overridable Overloads Function getWeight(ByVal id_ As String) As String
        Return MyBase.getField(Me.f_basicItemData.f_ID, id_, Me.f_basicItemData.f_WEIGHT)
        End Function
    

        Public Overloads Function createTableStatement() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_CREATE_TABLE)
        stringBuffer.append(Me.f_tableName)
        stringBuffer.append(Me.f_sqlStrings.f_START)
        stringBuffer.append(Me.f_basicItemData.f_ID)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL)
        stringBuffer.append(Me.f_basicItemData.f_NUMBER)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL)
        stringBuffer.append(Me.f_basicItemData.f_INBASKETS)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL)
        stringBuffer.append(Me.f_basicItemData.f_WEIGHT)
        stringBuffer.append(" VARCHAR(20) NOT NULL,")
        stringBuffer.append(EntryData.getInstance().f_ENABLE)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(Me.f_basicItemData.f_NEWORUSED)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(Me.f_basicItemData.f_SUMMARY)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(Me.f_basicItemData.f_DISTRIBUTOR)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(Me.f_basicItemData.f_IDUSEDBYDISTRIBUTOR)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(Me.f_basicItemData.f_PRODUCEDBY)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(Me.f_basicItemData.f_PRODUCTIONDATE)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(Me.f_basicItemData.f_STARTPRODUCTIONDATE)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(Me.f_basicItemData.f_DESCRIPTION)
        stringBuffer.append(Me.f_sqlTypeStrings.f_BLOB_NOT_NULL)
        stringBuffer.append(Me.f_basicItemData.f_KEYWORDS)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(Me.f_basicItemData.f_CATEGORY)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(Me.f_basicItemData.f_TYPE)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(Me.f_basicItemData.f_SMALLIMAGE)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(Me.f_basicItemData.f_MEDIUMIMAGE)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(Me.f_basicItemData.f_LARGEIMAGE)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(EntryData.getInstance().f_LASTMODIFIED)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL)
        stringBuffer.append(EntryData.getInstance().f_TIMECREATED)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL)
        stringBuffer.append(Me.f_basicItemData.f_PRICE)
        stringBuffer.append(" VARCHAR(20) NOT NULL,")
        stringBuffer.append(Me.f_basicItemData.f_COMMENT)
        stringBuffer.append(Me.f_sqlTypeStrings.f_BLOB_NOT_NULL)
        stringBuffer.append(Me.f_basicItemData.f_CUSTOMS)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL)
        stringBuffer.append(Me.f_basicItemData.f_DOWNLOADS)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL)
        stringBuffer.append(Me.f_basicItemData.f_GROUPS)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL)
        stringBuffer.append(Me.f_basicItemData.f_OPTIONS)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL)
        stringBuffer.append(Me.f_basicItemData.f_PERMISSIONS)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL)
        stringBuffer.append(Me.f_basicItemData.f_SPECIALS)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL)
        stringBuffer.append(Me.f_sqlStrings.f_PRIMARY_KEY)
        stringBuffer.append(Me.f_basicItemData.f_ID)
        stringBuffer.append(Me.f_sqlStrings.f_END)
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function createTable() As String
        Return MyBase.createTable(Me.createTableStatement())
        End Function
    

        Public Overridable Overloads Sub update(ByVal updatedValues As HashMap)
        MyBase.updateWhere(Me.f_basicItemData.f_ID, CType(updatedValues.[get](Me.f_basicItemData.f_ID), String), updatedValues)
        End Sub
    

        Public Overloads Overrides Function dropTable() As String
        Return MyBase.dropTable()
        End Function
    

        Public Overloads Overrides Sub deleteWhere(ByVal key As String, ByVal value As String)
        MyBase.deleteWhere(key, value)
        End Sub

        Private Function jimpl_InventoryEntityInterface_getItem_1(ByVal jp0 As String) As ItemInterface Implements InventoryEntityInterface.getItem
            Return Me.getItem(jp0)
        End Function

        Private Function jimpl_InventoryEntityInterface_getItems_2(ByVal jp0 As StoreFrontInterface) As BasicArrayList Implements InventoryEntityInterface.getItems
            Return Me.getItems(jp0)
        End Function

        Private Function jimpl_InventoryEntityInterface_getWeight_3(ByVal jp0 As String) As String Implements InventoryEntityInterface.getWeight
            Return Me.getWeight(jp0)
        End Function

        Private Sub jimpl_InventoryEntityInterface_deleteWhere_4(ByVal jp0 As String, ByVal jp1 As String) Implements InventoryEntityInterface.deleteWhere
            Me.deleteWhere(jp0, jp1)
        End Sub

        Private Sub jimpl_InventoryEntityInterface_insert_5(ByVal jp0 As BasicArrayList) Implements InventoryEntityInterface.insert
            Me.insert(jp0)
        End Sub

        Private Sub jimpl_InventoryEntityInterface_update_6(ByVal jp0 As HashMap) Implements InventoryEntityInterface.update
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

