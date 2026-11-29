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

    Public Class OrderItemsEntity
        Inherits AbSqlBean
        Implements OrderItemsEntityInterface
        Public f_logUtil As LogUtil
        Public f_basicItemData As BasicItemData
        Public f_tableName As String

        Private Sub jfields_OrderItemsEntity()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_basicItemData = BasicItemData.getInstance()
            Me.f_tableName = "orderitems"
        End Sub
    

        Public Sub New()
            MyBase.New(New HistoryDbInitInfo())
            Me.jfields_OrderItemsEntity()
        
        Me.setTableName(Me.f_tableName)
        End Sub
    

        Public Overridable Overloads Sub insert(ByVal userName As String, ByVal order As OrderInterface)
        Dim vector As BasicArrayList = New BasicArrayListD()
        Try
            Dim basket As BasketInterface = order.getBasket()
            Dim items As [Set] = basket.getIds()
            Dim ZERO_STRING As String = TableDataFactory.getInstance().f_ZERO_STRING
            Dim EMPTY_STRING As String = StringUtil.getInstance().f_EMPTY_STRING
            Dim inventoryEntity As InventoryEntity = InventoryEntityFactory.getInstance().getInventoryEntityInstance()
            Dim itemsArray As Object() = items.toArray()
            Dim itemsSize As Integer = itemsArray.Length
            If True Then
            Dim i As Integer = 0
            Do While i < itemsSize
                Dim item As String = CType(itemsArray(i), String)
                Dim itemInterface As ItemInterface = inventoryEntity.getItem(item)
                vector = New BasicArrayListD()
                vector.add(New OrderItemIdGenerator().getNext())
                vector.add(order.getId())
                vector.add(TableDataFactory.getInstance().f_INTEGER_MAX_VALUE_STRING)
                vector.add(userName)
                vector.add(order.getStoreName())
                vector.add(itemInterface.getId())
                vector.add(JR.toString(basket.getNumberOf(item)))
                vector.add(itemInterface.getNewOrUsed())
                vector.add(itemInterface.getSummary())
                vector.add(itemInterface.getDistributor())
                vector.add(itemInterface.getIdUsedByDistributor())
                vector.add(itemInterface.getProducedBy())
                vector.add(itemInterface.getProductionDate())
                vector.add(itemInterface.getStartProductionDate())
                vector.add(itemInterface.getDescription())
                vector.add(itemInterface.getKeywords())
                vector.add(itemInterface.getCategory())
                vector.add(itemInterface.[getType]())
                vector.add(itemInterface.getSmallImage())
                vector.add(itemInterface.getMediumImage())
                vector.add(itemInterface.getLargeImage())
                vector.add(itemInterface.getWeight())
                vector.add(JR.toString(itemInterface.getPrice()))
                vector.add(itemInterface.getComment())
                vector.add(itemInterface.getCustoms())
                vector.add(itemInterface.getDownloads())
                vector.add(EMPTY_STRING)
                vector.add(EMPTY_STRING)
                vector.add(EMPTY_STRING)
                vector.add(EMPTY_STRING)
                vector.add(EMPTY_STRING)
                vector.add(EMPTY_STRING)
                vector.add(EMPTY_STRING)
                vector.add(EMPTY_STRING)
                vector.add(EMPTY_STRING)
                vector.add(EMPTY_STRING)
                vector.add(EMPTY_STRING)
                vector.add(EMPTY_STRING)
                vector.add(EMPTY_STRING)
                vector.add(ZERO_STRING)
                vector.add(ZERO_STRING)
                vector.add(ZERO_STRING)
                vector.add(ZERO_STRING)
                Me.insert(vector)
            jcontinue1:
                i += 1
            Loop
            End If
            jbreak1:
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF("Command Success Added: " & JR.str(items.size()), Me, Me.f_INSERT)
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put("Command Failed: " & JR.str(JR.toString(vector)), Me, Me.f_INSERT, e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub setStatus(ByVal orderId As String, ByVal groupId As String, ByVal status As String)
        Try
            Dim whereHashMap As HashMap = StdUtil.getInstance().createHashMap()
            Dim updateHashMap As HashMap = StdUtil.getInstance().createHashMap()
            whereHashMap.put(OrderData.f_ID, orderId)
            whereHashMap.put(ShippingMethodData.f_GROUP, groupId)
            updateHashMap.put(OrderHistoryData.f_STATUS, status)
            MyBase.updateWhere(whereHashMap, updateHashMap)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "setStatus", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function isEverythingShipped(ByVal orderId As String) As Boolean
        Try
            Dim itemStatusVector As BasicArrayList = MyBase.getColumnWhere(OrderHistoryData.f_STATUS, OrderData.f_ID, orderId)
            Dim size As Integer = itemStatusVector.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim status As String = CType(itemStatusVector.[get](index), String)
                If JString.compareTo(status, OrderHistoryData.f_SHIPPED) <> 0 Then
                    Return False
                End If
            jcontinue2:
                index += 1
            Loop
            End If
            jbreak2:
            Return True
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "isEverythingShipped", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getBasketReview(ByVal orderId As String) As BasketReview
        Try
            Dim basketReview As BasketReview = New BasketReview()
            Dim keyValues As HashMap = StdUtil.getInstance().createHashMap()
            keyValues.put(OrderData.f_ID, orderId)
            Dim items As BasicArrayList = MyBase.getRows(keyValues)
            Dim entryData As EntryData = EntryData.getInstance()
            If (items IsNot Nothing) AndAlso (items.size() > 0) Then
                Dim EMPTY_STRING As String = StringUtil.getInstance().f_EMPTY_STRING
                Dim itemsArray As Object() = items.toArray()
                Dim itemsSize As Integer = itemsArray.Length
                If True Then
                Dim i As Integer = 0
                Do While i < itemsSize
                    Dim itemHashMap As HashMap = CType(itemsArray(i), HashMap)
                    itemHashMap.put(Me.f_basicItemData.f_INBASKETS, EMPTY_STRING)
                    itemHashMap.put(entryData.f_ENABLE, EMPTY_STRING)
                    itemHashMap.put(entryData.f_TIMECREATED, EMPTY_STRING)
                    itemHashMap.put(entryData.f_LASTMODIFIED, EMPTY_STRING)
                    itemHashMap.put(Me.f_basicItemData.f_GROUPS, EMPTY_STRING)
                    itemHashMap.put(Me.f_basicItemData.f_OPTIONS, EMPTY_STRING)
                    itemHashMap.put(Me.f_basicItemData.f_PERMISSIONS, EMPTY_STRING)
                    itemHashMap.put(Me.f_basicItemData.f_SPECIALS, EMPTY_STRING)
                    Dim item As Item = New Item(itemHashMap)
                    basketReview.addItem(item)
                jcontinue3:
                    i += 1
                Loop
                End If
                jbreak3:
                Return basketReview
            Else
                Return Nothing
            End If
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "getBasketReview", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function createTableStatement() As String
        Dim entryData As EntryData = EntryData.getInstance()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("CREATE TABLE ")
        stringBuffer.append(Me.f_tableName)
        stringBuffer.append(" (")
        stringBuffer.append(entryData.f_ID)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL)
        stringBuffer.append(OrderData.f_ID)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL)
        stringBuffer.append(ShippingMethodData.f_GROUP)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL)
        stringBuffer.append(UserData.f_USERNAME)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(StoreFrontData.getInstance().f_NAME)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(Me.f_basicItemData.f_ID)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(Me.f_basicItemData.f_NUMBER)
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
        stringBuffer.append(Me.f_basicItemData.f_WEIGHT)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(Me.f_basicItemData.f_PRICE)
        stringBuffer.append(" VARCHAR(20) NOT NULL,")
        stringBuffer.append(Me.f_basicItemData.f_COMMENT)
        stringBuffer.append(Me.f_sqlTypeStrings.f_BLOB_NOT_NULL)
        stringBuffer.append(Me.f_basicItemData.f_CUSTOMS)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL)
        stringBuffer.append(Me.f_basicItemData.f_DOWNLOADS)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL)
        stringBuffer.append(ShippingMethodData.f_COST)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(OrderHistoryData.f_TAX)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(ShippingAddressData.f_NAME)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(ShippingAddressData.f_STREET)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(ShippingAddressData.f_CITY)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(ShippingAddressData.f_STATE)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(ShippingAddressData.f_CODE)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(ShippingAddressData.f_COUNTRY)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(ShippingMethodData.f_NAME)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(entryData.f_SPECIAL)
        stringBuffer.append(" VARCHAR(255) ,")
        stringBuffer.append(OrderHistoryData.f_STATUS)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(OrderHistoryData.f_CANCELINFO)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(OrderHistoryData.f_CANCELTYPE)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(OrderHistoryData.f_SHIPPEDDATE)
        stringBuffer.append(" BIGINT(19) UNSIGNED ,")
        stringBuffer.append(OrderHistoryData.f_ORDERDATE)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL)
        stringBuffer.append(OrderHistoryData.f_TRANSDATE)
        stringBuffer.append(" BIGINT(19) UNSIGNED ,")
        stringBuffer.append(OrderHistoryData.f_CANCELDATE)
        stringBuffer.append(" BIGINT(19) UNSIGNED ,")
        stringBuffer.append("PRIMARY KEY(")
        stringBuffer.append(entryData.f_ID)
        stringBuffer.append(") )")
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function createTable() As String
        Return MyBase.createTable(Me.createTableStatement())
        End Function
    

        Public Overloads Overrides Function dropTable() As String
        Return MyBase.dropTable()
        End Function
    

        Public Overloads Overrides Sub insert(ByVal values As BasicArrayList)
        MyBase.insert(values)
        End Sub

        Private Sub jimpl_OrderItemsEntityInterface_setStatus_1(ByVal jp0 As String, ByVal jp1 As String, ByVal jp2 As String) Implements OrderItemsEntityInterface.setStatus
            Me.setStatus(jp0, jp1, jp2)
        End Sub

        Private Function jimpl_OrderItemsEntityInterface_isEverythingShipped_2(ByVal jp0 As String) As Boolean Implements OrderItemsEntityInterface.isEverythingShipped
            Return Me.isEverythingShipped(jp0)
        End Function

        Private Function jimpl_OrderItemsEntityInterface_getBasketReview_3(ByVal jp0 As String) As BasketReview Implements OrderItemsEntityInterface.getBasketReview
            Return Me.getBasketReview(jp0)
        End Function

        Private Sub jimpl_OrderItemsEntityInterface_insert_4(ByVal jp0 As String, ByVal jp1 As OrderInterface) Implements OrderItemsEntityInterface.insert
            Me.insert(jp0, jp1)
        End Sub

        Private Sub jimpl_OrderItemsEntityInterface_insert_5(ByVal jp0 As BasicArrayList) Implements OrderItemsEntityInterface.insert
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

