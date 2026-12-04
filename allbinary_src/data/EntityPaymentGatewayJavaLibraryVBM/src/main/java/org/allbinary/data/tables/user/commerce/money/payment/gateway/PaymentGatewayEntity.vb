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

    Public Class PaymentGatewayEntity
        Inherits AbSqlBean
        Implements PaymentGatewayEntityInterface
        Public f_logUtil As LogUtil
        Public f_tableName As String

        Private Sub jfields_PaymentGatewayEntity()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_tableName = "paymentgateways"
        End Sub
    

        Public Sub New()
            MyBase.New(New UserDbInitInfo())
            Me.jfields_PaymentGatewayEntity()
        
        Me.setTableName(Me.f_tableName)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_CONSTRUCTOR, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        End Sub
    

        Public Overridable Overloads Sub add(ByVal paymentGatewayInterface_ As PaymentGatewayInterface)
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "add")
            End If
            Dim vector_ As BasicArrayList = New BasicArrayListD()
            vector_.add(New PaymentGatewayIdGenerator().getNext())
            vector_.addAllList(New PaymentGatewayEncryptedMapping(paymentGatewayInterface_).toVector())
            Dim calendar_ As Calendar = Calendar.getInstance()
            Dim time As String = JString.newString(JR.toString(JR.boxLong(calendar_.getTimeInMillis())))
            vector_.add(time)
            vector_.add(time)
            MyBase.insert(vector_)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_END, Me, "add")
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "add", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub update(ByVal paymentGatewayInterface_ As PaymentGatewayInterface)
        Try
            Dim calendar_ As Calendar = Calendar.getInstance()
            Dim time As String = JString.newString(JR.toString(JR.boxLong(calendar_.getTimeInMillis())))
            paymentGatewayInterface_.setLastModified(time)
            Dim whereKeyValuePairs As HashMap = StdUtil.getInstance().createHashMap()
            whereKeyValuePairs.put(JR.toString(StoreFrontData.getInstance().f_NAME), paymentGatewayInterface_.getStoreName())
            whereKeyValuePairs.put(JR.toString(PaymentGatewayData.f_NAME), paymentGatewayInterface_.getName())
            If whereKeyValuePairs.[get](EntryData.getInstance().f_TIMECREATED) IsNot Nothing Then
                Throw JR.toThrow(New JException("Don't update TimeCreated for update"))
            End If
            Dim updateHashMap As HashMap = New PaymentGatewayEncryptedMapping(paymentGatewayInterface_).toHashMap()
            MyBase.updateWhere(whereKeyValuePairs, updateHashMap)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_SUCCESS, Me, "update")
            End If
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "update", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function getPaymentGatewayInterface(ByVal storeName As String, ByVal paymentType As BasicPaymentType) As PaymentGatewayInterface
        Try
            Dim paymentGatewayHashMap As HashMap = StdUtil.getInstance().createHashMap()
            Dim whereKeyAndValue As HashMap = StdUtil.getInstance().createHashMap()
            whereKeyAndValue.put(JR.toString(StoreFrontData.getInstance().f_NAME), storeName)
            whereKeyAndValue.put(JR.toString(PaymentGatewayData.f_NAME), paymentType.getName())
            paymentGatewayHashMap = MyBase.getRow(whereKeyAndValue)
            If paymentGatewayHashMap IsNot Nothing Then
                Dim userName As String = CType(paymentGatewayHashMap.[get](JString.toString(UserData.f_USERNAME)), String)
                Dim password As String = CType(paymentGatewayHashMap.[get](JString.toString(UserData.f_PASSWORD)), String)
                Dim special1 As String = CType(paymentGatewayHashMap.[get](JR.toString(PaymentGatewayData.f_SPECIAL1)), String)
                Dim special2 As String = CType(paymentGatewayHashMap.[get](JR.toString(PaymentGatewayData.f_SPECIAL2)), String)
                Dim special3 As String = CType(paymentGatewayHashMap.[get](JR.toString(PaymentGatewayData.f_SPECIAL3)), String)
                Dim special4 As String = CType(paymentGatewayHashMap.[get](JR.toString(PaymentGatewayData.f_SPECIAL4)), String)
                Dim special5 As String = CType(paymentGatewayHashMap.[get](JR.toString(PaymentGatewayData.f_SPECIAL5)), String)
                Dim special6 As String = CType(paymentGatewayHashMap.[get](JR.toString(PaymentGatewayData.f_SPECIAL6)), String)
                Dim special7 As String = CType(paymentGatewayHashMap.[get](JR.toString(PaymentGatewayData.f_SPECIAL7)), String)
                Dim special8 As String = CType(paymentGatewayHashMap.[get](JR.toString(PaymentGatewayData.f_SPECIAL8)), String)
                Dim special9 As String = CType(paymentGatewayHashMap.[get](JR.toString(PaymentGatewayData.f_SPECIAL9)), String)
                Dim superCrypt_ As SuperCrypt = New SuperCrypt(PaymentGatewayData.f_CRYPTNUM)
                paymentGatewayHashMap.put(JString.toString(UserData.f_USERNAME), superCrypt_.decrypt(userName))
                paymentGatewayHashMap.put(JString.toString(UserData.f_PASSWORD), superCrypt_.decrypt(password))
                paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_SPECIAL1), superCrypt_.decrypt(special1))
                paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_SPECIAL2), superCrypt_.decrypt(special2))
                paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_SPECIAL3), superCrypt_.decrypt(special3))
                paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_SPECIAL4), superCrypt_.decrypt(special4))
                paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_SPECIAL5), superCrypt_.decrypt(special5))
                paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_SPECIAL6), superCrypt_.decrypt(special6))
                paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_SPECIAL7), superCrypt_.decrypt(special7))
                paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_SPECIAL8), superCrypt_.decrypt(special8))
                paymentGatewayHashMap.put(JR.toString(PaymentGatewayData.f_SPECIAL9), superCrypt_.decrypt(special9))
                Dim paymentGatewayInterface_ As PaymentGatewayInterface = New PaymentGatewayInterfaceFactory().getInstance(paymentGatewayHashMap)
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                    Me.f_logUtil.putF(Me.f_commonStrings.f_SUCCESS, Me, "getPaymentGatewayInterface()")
                End If
                Return paymentGatewayInterface_
            Else
                Return New PaymentGatewayInterfaceFactory().getInstance(paymentType)
            End If
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put("Command Failed for paymentType: " & JR.str(paymentType.getName()), Me, "getPaymentGatewayInterface", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function findPaymentTypeVectorByStore(ByVal storeName As String) As BasicArrayList
        Try
            Dim paymentGatewayNameVector As BasicArrayList = New BasicArrayListD()
            paymentGatewayNameVector = MyBase.getColumnWhere(JR.toString(PaymentGatewayData.f_NAME), JR.toString(StoreFrontData.getInstance().f_NAME), storeName)
            If paymentGatewayNameVector IsNot Nothing Then
                Dim paymentGatewayVector As BasicArrayList = New BasicArrayListD()
                Dim size As Integer = paymentGatewayNameVector.size()
                If True Then
                Dim i As Integer = 0
                Do While i < size
                    Dim paymentTypeString As String = CType(paymentGatewayNameVector.[get](i), String)
                    Dim paymentType As BasicPaymentType = BasicPaymentTypeUtil.getInstance().[get](paymentTypeString)
                    paymentGatewayVector.add(paymentType)
                jcontinue1:
                    i += 1
                Loop
                End If
                jbreak1:
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                    Me.f_logUtil.putF(Me.f_commonStrings.f_SUCCESS, Me, "findPaymentTypeVectorByStore()")
                End If
                Return paymentGatewayVector
            Else
                Return New BasicArrayListD()
            End If
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "findPaymentTypeVectorByStore", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Sub remove(ByVal storeName As String, ByVal paymentType As BasicPaymentType)
        Try
            Dim whereHashMap As HashMap = StdUtil.getInstance().createHashMap()
            whereHashMap.put(JR.toString(StoreFrontData.getInstance().f_NAME), storeName)
            whereHashMap.put(JR.toString(PaymentGatewayData.f_NAME), paymentType.getName())
            MyBase.deleteWhere(whereHashMap)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_SUCCESS, Me, "remove")
            End If
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "remove", e)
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
        stringBuffer.append(JR.toString(PaymentGatewayData.f_ID))
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_AUTO_INCREMENT_NOT_NULL)
        stringBuffer.append(EntryData.getInstance().f_ENABLE)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(StoreFrontData.getInstance().f_NAME)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(JR.toString(PaymentGatewayData.f_NAME))
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(PaymentData.f_METHOD)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(JR.toString(PaymentGatewayData.f_MODE))
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(JR.toString(PaymentGatewayData.f_TESTPROTOCOL))
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(JR.toString(PaymentGatewayData.f_TESTSERVER))
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(JR.toString(PaymentGatewayData.f_TESTPORT))
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(JR.toString(PaymentGatewayData.f_TESTPATH))
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(JR.toString(PaymentGatewayData.f_SERVERPROTOCOL))
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(JR.toString(PaymentGatewayData.f_SERVER))
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(JR.toString(PaymentGatewayData.f_SERVERPORT))
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(JR.toString(PaymentGatewayData.f_SERVERPATH))
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(UserData.f_USERNAME)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(UserData.f_PASSWORD)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(JR.toString(PaymentGatewayData.f_TIMEOUT))
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(JR.toString(PaymentGatewayData.f_PROXYPROTOCOL))
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(JR.toString(PaymentGatewayData.f_PROXYSERVER))
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(JR.toString(PaymentGatewayData.f_PROXYPORT))
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(JR.toString(PaymentGatewayData.f_PROXYPATH))
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(JR.toString(PaymentGatewayData.f_PROXYUSERNAME))
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(JR.toString(PaymentGatewayData.f_PROXYPASSWORD))
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(JR.toString(PaymentGatewayData.f_PROXYTIMEOUT))
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(JR.toString(PaymentGatewayData.f_SPECIAL1))
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(JR.toString(PaymentGatewayData.f_SPECIAL2))
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(JR.toString(PaymentGatewayData.f_SPECIAL3))
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(JR.toString(PaymentGatewayData.f_SPECIAL4))
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(JR.toString(PaymentGatewayData.f_SPECIAL5))
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(JR.toString(PaymentGatewayData.f_SPECIAL6))
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(JR.toString(PaymentGatewayData.f_SPECIAL7))
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(JR.toString(PaymentGatewayData.f_SPECIAL8))
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(JR.toString(PaymentGatewayData.f_SPECIAL9))
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(EntryData.getInstance().f_LASTMODIFIED)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL)
        stringBuffer.append(EntryData.getInstance().f_TIMECREATED)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL)
        stringBuffer.append(Me.f_sqlStrings.f_PRIMARY_KEY)
        stringBuffer.append(JR.toString(PaymentGatewayData.f_ID))
        stringBuffer.append(Me.f_sqlStrings.f_END)
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function createTable() As String
        Return MyBase.createTable(Me.createTableStatement())
        End Function
    

        Public Overloads Overrides Function dropTable() As String
        Return MyBase.dropTable()
        End Function

        Private Function jimpl_PaymentGatewayEntityInterface_getPaymentGatewayInterface_1(ByVal jp0 As String, ByVal jp1 As BasicPaymentType) As PaymentGatewayInterface Implements PaymentGatewayEntityInterface.getPaymentGatewayInterface
            Return Me.getPaymentGatewayInterface(jp0, jp1)
        End Function

        Private Function jimpl_PaymentGatewayEntityInterface_findPaymentTypeVectorByStore_2(ByVal jp0 As String) As BasicArrayList Implements PaymentGatewayEntityInterface.findPaymentTypeVectorByStore
            Return Me.findPaymentTypeVectorByStore(jp0)
        End Function

        Private Sub jimpl_PaymentGatewayEntityInterface_remove_3(ByVal jp0 As String, ByVal jp1 As BasicPaymentType) Implements PaymentGatewayEntityInterface.remove
            Me.remove(jp0, jp1)
        End Sub

        Private Sub jimpl_PaymentGatewayEntityInterface_add_4(ByVal jp0 As PaymentGatewayInterface) Implements PaymentGatewayEntityInterface.add
            Me.add(jp0)
        End Sub

        Private Sub jimpl_PaymentGatewayEntityInterface_update_5(ByVal jp0 As PaymentGatewayInterface) Implements PaymentGatewayEntityInterface.update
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

