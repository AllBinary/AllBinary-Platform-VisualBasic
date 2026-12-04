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

    Public Class StreetAddressesEntity
        Inherits AbSqlBean
        Implements StreetAddressesEntityInterface
        Public f_logUtil As LogUtil
        Public f_userName As String

        Private Sub jfields_StreetAddressesEntity()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            MyBase.New(New UserDbInitInfo())
            Me.jfields_StreetAddressesEntity()
        
        End Sub
    

        Public Sub New(ByVal userName As String)
            MyBase.New(New UserDbInitInfo())
            Me.jfields_StreetAddressesEntity()
        
        Me.f_userName = userName
        End Sub
    

        Public Overridable Overloads Sub remove(ByVal index As Object)
        Try
            Dim whereHashMap As HashMap = StdUtil.getInstance().createHashMap()
            whereHashMap.put(UserData.f_USERNAME, Me.f_userName)
            whereHashMap.put(StreetAddressData.f_ID, CType(JR.toString(index), String))
            MyBase.deleteWhere(whereHashMap)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_SUCCESS, Me, "remove")
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "remove", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub add(ByVal address As StreetAddress)
        Me.add(address, TableDataFactory.getInstance().f_INTEGER_MAX_VALUE_STRING)
        End Sub
    

        Public Overloads Sub add(ByVal address As StreetAddress, ByVal index As String)
        Try
            Dim values As BasicArrayList = New BasicArrayListD()
            values.add(index)
            values.add(Me.f_userName)
            values.add(StringUtil.getInstance().f_EMPTY_STRING)
            values.add(address.getName())
            values.add(address.getStreet())
            values.add(address.getCity())
            values.add(address.getState())
            values.add(address.getCode())
            values.add(address.getCountry())
            Dim calendar_ As Calendar = Calendar.getInstance()
            Dim time As String = JString.newString(JR.toString(JR.boxLong(calendar_.getTimeInMillis())))
            values.add(time)
            MyBase.insert(values)
            Me.setDefault(Me.getLastId())
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_SUCCESS, Me, "add")
            End If
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "add", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub update(ByVal address As StreetAddress)
        Try
            Dim addressHashMap As HashMap = address.toHashMap()
            Dim whereKeyValuePairs As HashMap = StdUtil.getInstance().createHashMap()
            whereKeyValuePairs.put(StreetAddressData.f_ID, address.getId())
            whereKeyValuePairs.put(UserData.f_USERNAME, Me.f_userName)
            MyBase.updateWhere(whereKeyValuePairs, addressHashMap)
            Me.setDefault(address.getId())
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_SUCCESS, Me, "update")
            End If
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "add", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function getLastId() As String
        Return MyBase.getLargestIntegerInColumnWhere(StreetAddressData.f_ID, UserData.f_USERNAME, Me.f_userName)
        End Function
    

        Public Overridable Overloads Function [get]() As BasicArrayList
        Try
            Dim streetAddressVector As BasicArrayList = New BasicArrayListD()
            Dim keyAndValue As HashMap = StdUtil.getInstance().createHashMap()
            keyAndValue.put(UserData.f_USERNAME, Me.f_userName)
            Dim addressList As BasicArrayList = MyBase.getRows(keyAndValue)
            Dim size As Integer = addressList.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim addressHashMap As HashMap = CType(addressList.[get](index), HashMap)
                Dim streetAddress_ As StreetAddress = New StreetAddress(addressHashMap)
                If streetAddress_ IsNot Nothing Then
                    streetAddressVector.add(streetAddress_)
                End If
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            Return streetAddressVector
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, Me.f_commonStrings.f_GET, e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function [get](ByVal index As Object) As StreetAddress
        Try
            Dim keyAndValue As HashMap = StdUtil.getInstance().createHashMap()
            keyAndValue.put(UserData.f_USERNAME, Me.f_userName)
            keyAndValue.put(StreetAddressData.f_ID, JR.toString(index))
            Dim addressHashMap As HashMap = MyBase.getRow(keyAndValue)
            If addressHashMap IsNot Nothing Then
                Return New StreetAddress(addressHashMap)
            Else
                Return Nothing
            End If
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, Me.f_commonStrings.f_GET, e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getDefault() As StreetAddress
        Try
            Dim addressHashMap As HashMap = StdUtil.getInstance().createHashMap()
            Dim updateKeyAndValue As HashMap = StdUtil.getInstance().createHashMap()
            updateKeyAndValue.put(StreetAddressData.f_DEFAULT, StreetAddressData.f_DEFAULT)
            updateKeyAndValue.put(UserData.f_USERNAME, Me.f_userName)
            addressHashMap = MyBase.getRow(updateKeyAndValue)
            If addressHashMap IsNot Nothing Then
                Dim streetAddress_ As StreetAddress = New StreetAddress(addressHashMap)
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                    Me.f_logUtil.putF(Me.f_commonStrings.f_SUCCESS, Me, "getDefault")
                End If
                Return streetAddress_
            Else
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                    Me.f_logUtil.putF("No Default Address Found", Me, "getDefault")
                End If
                Return Nothing
            End If
        Catch jex6 As System.Exception
            Dim jt6 As Object = JR.throwable(jex6)
            If TypeOf jt6 Is JException Then
                Dim e As JException = jt6
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "getDefault", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Sub setDefault(ByVal value As String)
        Try
            Dim updateKeyAndValue As HashMap = StdUtil.getInstance().createHashMap()
            Dim whereKeyAndValue As HashMap = StdUtil.getInstance().createHashMap()
            whereKeyAndValue.put(UserData.f_USERNAME, Me.f_userName)
            Dim streetAddress_ As StreetAddress = Me.getDefault()
            If streetAddress_ IsNot Nothing Then
                updateKeyAndValue.put(StreetAddressData.f_DEFAULT, StringUtil.getInstance().f_EMPTY_STRING)
                whereKeyAndValue.put(StreetAddressData.f_ID, streetAddress_.getId())
                MyBase.updateWhere(whereKeyAndValue, updateKeyAndValue)
            End If
            whereKeyAndValue.put(StreetAddressData.f_ID, value)
            updateKeyAndValue.put(StreetAddressData.f_DEFAULT, StreetAddressData.f_DEFAULT)
            MyBase.updateWhere(whereKeyAndValue, updateKeyAndValue)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_SUCCESS, Me, "setDefault")
            End If
        Catch jex7 As System.Exception
            Dim jt7 As Object = JR.throwable(jex7)
            If TypeOf jt7 Is JException Then
                Dim e As JException = jt7
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "setShippingAddress", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function getUserName() As String
        Return Me.f_userName
        End Function
    

        Public Overloads Function createTableStatement() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_CREATE_TABLE).append(Me.getTableName()).append(Me.f_sqlStrings.f_START).append(StreetAddressData.f_ID).append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_AUTO_INCREMENT_NOT_NULL).append(UserData.f_USERNAME).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(StreetAddressData.f_DEFAULT).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(StreetAddressData.f_NAME).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(StreetAddressData.f_STREET).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN).append(StreetAddressData.f_CITY).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN).append(StreetAddressData.f_STATE).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN).append(StreetAddressData.f_CODE).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN).append(StreetAddressData.f_COUNTRY).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN).append(EntryData.getInstance().f_TIMECREATED).append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL).append(Me.f_sqlStrings.f_PRIMARY_KEY).append(StreetAddressData.f_ID).append(Me.f_sqlStrings.f_END)
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function createTable() As String
        Return MyBase.createTable(Me.createTableStatement())
        End Function
    

        Public Overridable Overloads Function drop() As String
        Return MyBase.dropTable()
        End Function
    

        Public Overloads Overrides Function dropTable() As String
        Return MyBase.dropTable()
        End Function

        Private Sub jimpl_StreetAddressesEntityInterface_remove_1(ByVal jp0 As Object) Implements StreetAddressesEntityInterface.remove
            Me.remove(jp0)
        End Sub

        Private Sub jimpl_StreetAddressesEntityInterface_add_2(ByVal jp0 As StreetAddress) Implements StreetAddressesEntityInterface.add
            Me.add(jp0)
        End Sub

        Private Sub jimpl_StreetAddressesEntityInterface_update_3(ByVal jp0 As StreetAddress) Implements StreetAddressesEntityInterface.update
            Me.update(jp0)
        End Sub

        Private Function jimpl_StreetAddressesEntityInterface_getLastId_4() As String Implements StreetAddressesEntityInterface.getLastId
            Return Me.getLastId()
        End Function

        Private Function jimpl_StreetAddressesEntityInterface_getDefault_5() As StreetAddress Implements StreetAddressesEntityInterface.getDefault
            Return Me.getDefault()
        End Function

        Private Sub jimpl_StreetAddressesEntityInterface_setDefault_6(ByVal jp0 As String) Implements StreetAddressesEntityInterface.setDefault
            Me.setDefault(jp0)
        End Sub

        Private Function jimpl_BasicDataTableInterface_createTable_1() As String Implements BasicDataTableInterface.createTable
            Return Me.createTable()
        End Function

        Private Function jimpl_BasicDataTableInterface_dropTable_2() As String Implements BasicDataTableInterface.dropTable
            Return Me.dropTable()
        End Function
    End Class

End Namespace

