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

    Public Class OrderHistoryEntity
        Inherits AbSqlBean
        Implements OrderHistoryEntityInterface
        Public f_logUtil As LogUtil
        Public f_tableName As String

        Private Sub jfields_OrderHistoryEntity()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_tableName = "orderhistory"
        End Sub
    

        Public Sub New()
            MyBase.New(New HistoryDbInitInfo())
            Me.jfields_OrderHistoryEntity()
        
        Me.setTableName(Me.f_tableName)
        End Sub
    

        Public Overridable Overloads Sub insert(ByVal userName As String, ByVal order_ As Order)
        Dim vector_ As BasicArrayList = New BasicArrayListD()
        Try
            Dim paymentInterface_ As PaymentInterface = New PaymentEntity().getDefault(userName)
            Dim billingAddress As StreetAddress = New BillingAddressesEntity(userName).getDefault()
            Dim shippingAddress As StreetAddress = New ShippingAddressesEntity(userName).getDefault()
            Dim abeClientInformation_ As AbeClientInformationInterface = ServiceClientInformationInterfaceFactory.getInstance()
            Dim storeFrontInterface_ As StoreFrontInterface = StoreFrontFactory.getInstance(order_.getStoreName())
            Dim shippingInterface_ As ShippingInterface = New ShippingMethods(abeClientInformation_, storeFrontInterface_).getShippingInterface(order_.getShippingMethod())
            Dim shippingCost As Money = shippingInterface_.getCost(order_)
            Dim basketInterface_ As BasketInterface = order_.getBasket()
            Dim subTotal As Money = basketInterface_.getSubTotal()
            Dim taxRate As Object = TaxFactory.getInstance().getInstance(abeClientInformation_, storeFrontInterface_).getTaxRate(shippingAddress, storeFrontInterface_)
            Dim tax As Money = New Money()
            Dim total As Money = New Money()
            total.add(JR.toString(shippingCost))
            total.add(JR.toString(subTotal))
            tax.add(JR.toString(total))
            tax.multiply(taxRate)
            total.add(JR.toString(tax))
            Dim empty As String = StringUtil.getInstance().f_EMPTY_STRING
            vector_.add(New OrderHistoryIdGenerator().getNext())
            Dim ZERO As String = TableDataFactory.getInstance().f_ZERO_STRING
            vector_.add(order_.getId())
            vector_.add(userName)
            vector_.add(order_.getStoreName())
            Dim calendar_ As Calendar = Calendar.getInstance()
            Dim time As String = JString.newString(JR.toString(JR.boxLong(calendar_.getTimeInMillis())))
            vector_.add(ZERO)
            vector_.add(time)
            vector_.add(ZERO)
            vector_.add(ZERO)
            vector_.add(OrderHistoryData.f_PREPROCESSING)
            vector_.add(order_.getPaymentMethod())
            If paymentInterface_ IsNot Nothing Then
                vector_.add(paymentInterface_.getName())
                vector_.add(paymentInterface_.[getType]())
                vector_.add(paymentInterface_.getExpiration())
                Dim random_ As Integer = New Random().nextInt(SuperCrypt.f_KEYMAX)
                vector_.add(New SuperCrypt(random_).encrypt(paymentInterface_.getNumber()))
                vector_.add(JR.toString(JR.boxInteger(random_)))
            Else
                vector_.add(empty)
                vector_.add(empty)
                vector_.add(empty)
                vector_.add(empty)
                vector_.add(ZERO)
            End If
            If billingAddress IsNot Nothing Then
                vector_.add(billingAddress.getName())
                vector_.add(billingAddress.getStreet())
                vector_.add(billingAddress.getCity())
                vector_.add(billingAddress.getState())
                vector_.add(billingAddress.getCode())
                vector_.add(billingAddress.getCountry())
            Else
                vector_.add(empty)
                vector_.add(empty)
                vector_.add(empty)
                vector_.add(empty)
                vector_.add(empty)
                vector_.add(empty)
            End If
            If shippingAddress IsNot Nothing Then
                vector_.add(shippingAddress.getName())
                vector_.add(shippingAddress.getStreet())
                vector_.add(shippingAddress.getCity())
                vector_.add(shippingAddress.getState())
                vector_.add(shippingAddress.getCode())
                vector_.add(shippingAddress.getCountry())
            Else
                vector_.add(empty)
                vector_.add(empty)
                vector_.add(empty)
                vector_.add(empty)
                vector_.add(empty)
                vector_.add(empty)
            End If
            vector_.add(order_.getShippingMethod())
            vector_.add(JR.toString(subTotal))
            vector_.add(JR.toString(shippingCost))
            vector_.add(JR.toString(tax))
            vector_.add(JR.toString(total))
            vector_.add(order_.getSpecial())
            vector_.add(order_.getUserComments())
            vector_.add(order_.getUserCancelComments())
            vector_.add(order_.getStoreComments())
            vector_.add(order_.getStoreCancelComments())
            Me.insert(vector_)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_SUCCESS, Me, Me.f_INSERT)
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put("Command Failed: " & JR.str(vector_), Me, Me.f_INSERT, e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Sub insert(ByVal values As BasicArrayList)
        Try
            MyBase.insert(values)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_SUCCESS, Me, Me.f_INSERT)
            End If
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, Me.f_INSERT, e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub setStatus(ByVal orderId As String, ByVal status As String)
        Try
            Dim calendar_ As Calendar = Calendar.getInstance()
            Dim time As String = JString.newString(JR.toString(JR.boxLong(calendar_.getTimeInMillis())))
            Dim updateHashMap As HashMap = StdUtil.getInstance().createHashMap()
            updateHashMap.put(OrderHistoryData.f_STATUS, status)
            If JString.compareTo(status, OrderHistoryData.f_CANCELLED) = 0 Then
                updateHashMap.put(OrderHistoryData.f_CANCELDATE, time)
            ElseIf JString.compareTo(status, OrderHistoryData.f_SHIPPED) = 0 Then
                updateHashMap.put(OrderHistoryData.f_SHIPPEDDATE, time)
            End If
            MyBase.updateWhere(OrderData.f_ID, orderId, updateHashMap)
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "setStatus", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub setPaymentMethod(ByVal orderId As String, ByVal paymentMethod As String)
        Try
            Dim calendar_ As Calendar = Calendar.getInstance()
            Dim time As String = JString.newString(JR.toString(JR.boxLong(calendar_.getTimeInMillis())))
            Dim updateHashMap As HashMap = StdUtil.getInstance().createHashMap()
            updateHashMap.put(PaymentData.f_METHOD, paymentMethod)
            updateHashMap.put(OrderHistoryData.f_TRANSDATE, time)
            MyBase.updateWhere(OrderData.f_ID, orderId, updateHashMap)
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "setPaymentMethod", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function getStoreOrders(ByVal storeFrontInterface_ As StoreFrontInterface) As BasicArrayList
        Dim orderReviewVector As BasicArrayList = New BasicArrayListD()
        Dim whereHashMap As HashMap = StdUtil.getInstance().createHashMap()
        whereHashMap.put(StoreFrontData.getInstance().f_NAME, storeFrontInterface_.getName())
        Dim orderHashMapVector As BasicArrayList = MyBase.getRows(whereHashMap)
        Dim size As Integer = orderHashMapVector.size()
        If True Then
        Dim i As Integer = 0
        Do While i < size
            Dim orderReviewHashMap As HashMap = CType(orderHashMapVector.[get](i), HashMap)
            Dim orderReview As OrderHistory = New OrderHistory(New Basket(), orderReviewHashMap)
            orderReviewVector.add(orderReview)
        jcontinue1:
            i += 1
        Loop
        End If
        jbreak1:
        Return orderReviewVector
        End Function
    

        Public Overridable Overloads Function getOrders(ByVal userName As String) As BasicArrayList
        Dim orderReviewVector As BasicArrayList = New BasicArrayListD()
        Dim whereHashMap As HashMap = StdUtil.getInstance().createHashMap()
        whereHashMap.put(UserData.f_USERNAME, userName)
        Dim orderHashMapVector As BasicArrayList = MyBase.getRows(whereHashMap)
        Dim size As Integer = orderHashMapVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim orderReviewHashMap As HashMap = CType(orderHashMapVector.[get](index), HashMap)
            Dim orderReview As OrderHistory = New OrderHistory(New Basket(), orderReviewHashMap)
            orderReviewVector.add(orderReview)
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return orderReviewVector
        End Function
    

        Public Overridable Overloads Function getOrders(ByVal status As String, ByVal fromDate As String, ByVal toDate As String) As BasicArrayList
        Dim orderReviewVector As BasicArrayList = New BasicArrayListD()
        Dim whereHashMap As HashMap = StdUtil.getInstance().createHashMap()
        whereHashMap.put(OrderHistoryData.f_STATUS, status)
        Dim orderHashMapVector As BasicArrayList = MyBase.getRowsWhereBetween(whereHashMap, OrderHistoryData.f_ORDERDATE, fromDate, toDate)
        Dim size As Integer = orderHashMapVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim orderReviewHashMap As HashMap = CType(orderHashMapVector.[get](index), HashMap)
            Dim orderReview As OrderHistory = New OrderHistory(New Basket(), orderReviewHashMap)
            orderReviewVector.add(orderReview)
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Return orderReviewVector
        End Function
    

        Public Overridable Overloads Function getOrders(ByVal fromDate As String, ByVal toDate As String) As BasicArrayList
        Dim orderReviewVector As BasicArrayList = New BasicArrayListD()
        Dim orderHashMapVector As BasicArrayList = MyBase.getRowsWhereBetween(OrderHistoryData.f_ORDERDATE, fromDate, toDate)
        Dim size As Integer = orderHashMapVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim orderReviewHashMap As HashMap = CType(orderHashMapVector.[get](index), HashMap)
            Dim orderReview As OrderHistory = New OrderHistory(New Basket(), orderReviewHashMap)
            orderReviewVector.add(orderReview)
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        Return orderReviewVector
        End Function
    

        Public Overridable Overloads Function getOrder(ByVal id_ As String) As OrderHistory
        Dim whereHashMap As HashMap = StdUtil.getInstance().createHashMap()
        whereHashMap.put(OrderData.f_ID, id_)
        Dim orderReviewHashMap As HashMap = MyBase.getRow(whereHashMap)
        If orderReviewHashMap IsNot Nothing Then
            Dim orderHistory_ As OrderHistory = New OrderHistory(New Basket(), orderReviewHashMap)
            Return orderHistory_
        Else
            Return Nothing
        End If
        End Function
    

        Public Overloads Function createTableStatement() As String
        Dim entryData_ As EntryData = EntryData.getInstance()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("CREATE TABLE ")
        stringBuffer.append(Me.f_tableName)
        stringBuffer.append(" (")
        stringBuffer.append(entryData_.f_ID)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL)
        stringBuffer.append(OrderData.f_ID)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL)
        stringBuffer.append(UserData.f_USERNAME)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(StoreFrontData.getInstance().f_NAME)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(OrderHistoryData.f_SHIPPEDDATE)
        stringBuffer.append(" BIGINT(19) UNSIGNED ,")
        stringBuffer.append(OrderHistoryData.f_ORDERDATE)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL)
        stringBuffer.append(OrderHistoryData.f_TRANSDATE)
        stringBuffer.append(" BIGINT(19) UNSIGNED ,")
        stringBuffer.append(OrderHistoryData.f_CANCELDATE)
        stringBuffer.append(" BIGINT(19) UNSIGNED ,")
        stringBuffer.append(OrderHistoryData.f_STATUS)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(PaymentData.f_METHOD)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(PaymentData.f_NAME)
        stringBuffer.append(" VARCHAR(255) ,")
        stringBuffer.append(PaymentData.f_TYPE)
        stringBuffer.append(" VARCHAR(255) ,")
        stringBuffer.append(PaymentData.f_EXPIRATION)
        stringBuffer.append(" VARCHAR(255) ,")
        stringBuffer.append(PaymentData.f_NUMBER)
        stringBuffer.append(" VARCHAR(255) ,")
        stringBuffer.append(entryData_.f_ENCRYPTION)
        stringBuffer.append(" BIGINT(19) UNSIGNED ,")
        stringBuffer.append(BillingAddressData.f_NAME)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(BillingAddressData.f_STREET)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(BillingAddressData.f_CITY)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(BillingAddressData.f_STATE)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(BillingAddressData.f_CODE)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(BillingAddressData.f_COUNTRY)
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
        stringBuffer.append(OrderHistoryData.f_SUBTOTAL)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(OrderHistoryData.f_SHIPPINGCOST)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(OrderHistoryData.f_TAX)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(OrderHistoryData.f_TOTAL)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(entryData_.f_SPECIAL)
        stringBuffer.append(" VARCHAR(255) ,")
        stringBuffer.append(OrderData.f_CUSTOMERCOMMENT)
        stringBuffer.append(Me.f_sqlTypeStrings.f_BLOB_NOT_NULL)
        stringBuffer.append(OrderData.f_CUSTOMERCANCELCOMMENT)
        stringBuffer.append(Me.f_sqlTypeStrings.f_BLOB_NOT_NULL)
        stringBuffer.append(OrderData.f_STORECOMMENT)
        stringBuffer.append(Me.f_sqlTypeStrings.f_BLOB_NOT_NULL)
        stringBuffer.append(OrderData.f_STORECANCELCOMMENT)
        stringBuffer.append(Me.f_sqlTypeStrings.f_BLOB_NOT_NULL)
        stringBuffer.append("PRIMARY KEY(")
        stringBuffer.append(entryData_.f_ID)
        stringBuffer.append(") )")
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function createTable() As String
        Return MyBase.createTable(Me.createTableStatement())
        End Function
    

        Public Overloads Overrides Function dropTable() As String
        Return MyBase.dropTable()
        End Function
    

        Public Overridable Overloads Sub update(ByVal whereHashMap As HashMap, ByVal orderHashMap As HashMap)
        Try
            Me.updateWhere(whereHashMap, orderHashMap)
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Sub

        Private Sub jimpl_OrderHistoryEntityInterface_insert_1(ByVal jp0 As String, ByVal jp1 As Order) Implements OrderHistoryEntityInterface.insert
            Me.insert(jp0, jp1)
        End Sub

        Private Sub jimpl_OrderHistoryEntityInterface_setStatus_2(ByVal jp0 As String, ByVal jp1 As String) Implements OrderHistoryEntityInterface.setStatus
            Me.setStatus(jp0, jp1)
        End Sub

        Private Sub jimpl_OrderHistoryEntityInterface_setPaymentMethod_3(ByVal jp0 As String, ByVal jp1 As String) Implements OrderHistoryEntityInterface.setPaymentMethod
            Me.setPaymentMethod(jp0, jp1)
        End Sub

        Private Function jimpl_OrderHistoryEntityInterface_getStoreOrders_4(ByVal jp0 As StoreFrontInterface) As BasicArrayList Implements OrderHistoryEntityInterface.getStoreOrders
            Return Me.getStoreOrders(jp0)
        End Function

        Private Function jimpl_OrderHistoryEntityInterface_getOrders_5(ByVal jp0 As String) As BasicArrayList Implements OrderHistoryEntityInterface.getOrders
            Return Me.getOrders(jp0)
        End Function

        Private Function jimpl_OrderHistoryEntityInterface_getOrders_6(ByVal jp0 As String, ByVal jp1 As String, ByVal jp2 As String) As BasicArrayList Implements OrderHistoryEntityInterface.getOrders
            Return Me.getOrders(jp0, jp1, jp2)
        End Function

        Private Function jimpl_OrderHistoryEntityInterface_getOrder_7(ByVal jp0 As String) As OrderHistory Implements OrderHistoryEntityInterface.getOrder
            Return Me.getOrder(jp0)
        End Function

        Private Sub jimpl_OrderHistoryEntityInterface_update_8(ByVal jp0 As HashMap, ByVal jp1 As HashMap) Implements OrderHistoryEntityInterface.update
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

