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

    Public Class BillingAddressHelper
        Inherits Table
        Public f_logUtil As LogUtil
        Public f_stringUtil As StringUtil
        Public f_weblisketSession As WeblisketSession
        Public f_request As HttpServletRequest
        Public f_userName As String
        Public f_streetAddress As StreetAddress
        Public f_portion As Portion

        Private Sub jfields_BillingAddressHelper()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_stringUtil = StringUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap, ByVal pageContext As PageContext)
            Me.jfields_BillingAddressHelper()
        Me.f_request = CType(pageContext.getRequest(), HttpServletRequest)
        Me.f_weblisketSession = New WeblisketSession(hashMap, pageContext)
        Me.f_portion = New Portion(hashMap)
        Me.getAddressForm()
        End Sub
    

        Public Overloads Sub getAddressForm()
        Me.f_userName = Me.f_request.getParameter(UserData.f_USERNAME)
        If Me.f_userName Is Nothing Then
            Me.f_userName = Me.f_request.getParameter(WeblisketSessionData.f_REMOVABLEUSERNAME)
        End If
        Me.f_streetAddress = New StreetAddress(Me.f_request)
        End Sub
    

        Public Overloads Overrides Function drop() As String
        Try
            Dim success As String = New BillingAddressesEntity(Me.f_stringUtil.f_EMPTY_STRING).drop()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, Me.f_commonStrings.f_DROP)
            End If
            Return success
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim [error] As String = "Failed to drop Admin table"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_DROP, e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function create() As String
        Try
            Dim success As String = New BillingAddressesEntity(Me.f_stringUtil.f_EMPTY_STRING).createTable()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "create()")
            End If
            Return success
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Dim [error] As String = "Failed to create user table"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "create()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function restore() As String
        Try
            Dim success As String = "Restore Successful"
            Dim billingAddressesEntity_ As BillingAddressesEntity = New BillingAddressesEntity(StringUtil.getInstance().f_EMPTY_STRING)
            Dim result As String = AbSqlTableUtil.getInstance().restoreTable(billingAddressesEntity_, Me.f_portion)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "restore()")
            End If
            Return result
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Dim [error] As String = "Failed to restore backup"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "restore()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function backup() As String
        Try
            Dim success As String = "Backup Successful"
            Dim result As String = AbSqlTableUtil.getInstance().backupTable(New BillingAddressesEntity(StringUtil.getInstance().f_EMPTY_STRING))
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "backup()")
            End If
            Return result
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Dim [error] As String = "Failed to make backup"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "backup()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function insert() As String
        Try
            Dim success As String = "Successfully Added Billing Address"
            BillingAddressesEntityFactory.getInstance().getInstance(Me.f_weblisketSession.getUserName()).add(Me.f_streetAddress)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "add()")
            End If
            Return success
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            Dim [error] As String = "Failed to add Billing Address"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "add()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function update() As String
        Try
            Dim success As String = "Successfully Updated Billing Address"
            BillingAddressesEntityFactory.getInstance().getInstance(Me.f_weblisketSession.getUserName()).update(Me.f_streetAddress)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF("Successfull update of a user Billing Address table", Me, "update()")
            End If
            Return success
        Catch jex6 As System.Exception
            Dim jt6 As Object = JR.throwable(jex6)
            If TypeOf jt6 Is JException Then
                Dim e As JException = jt6
            Dim [error] As String = "Failed update of a User Billing Address Table"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "update()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function setToShippingAddress() As String
        Try
            Dim shippingAddressesEntityFactory_ As ShippingAddressesEntityFactory = ShippingAddressesEntityFactory.getInstance()
            Dim streetAddress_ As StreetAddress = shippingAddressesEntityFactory_.getInstance(Me.f_weblisketSession.getUserName()).getDefault()
            If streetAddress_ IsNot Nothing Then
                shippingAddressesEntityFactory_.getInstance(Me.f_weblisketSession.getUserName()).add(streetAddress_)
            Else
                Return "No Shipping Address"
            End If
            Return StringUtil.getInstance().f_EMPTY_STRING
        Catch jex7 As System.Exception
            Dim jt7 As Object = JR.throwable(jex7)
            If TypeOf jt7 Is JException Then
                Dim e As JException = jt7
            Dim [error] As String = "Failed to Set Billing address to Shipping Address"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "setToShippingAddress()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function delete() As String
        Try
            Dim success As String = "Successfully Removed Billing Address"
            BillingAddressesEntityFactory.getInstance().getInstance(Me.f_weblisketSession.getUserName()).remove(JR.boxInteger(Me.f_streetAddress.getId()))
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "delete()")
            End If
            Return success
        Catch jex8 As System.Exception
            Dim jt8 As Object = JR.throwable(jex8)
            If TypeOf jt8 Is JException Then
                Dim e As JException = jt8
            Dim [error] As String = "Failed to remove Billing Address"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "delete()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function [set]() As String
        Try
            Dim success As String = "Successfully Set Billing Address"
            BillingAddressesEntityFactory.getInstance().getInstance(Me.f_weblisketSession.getUserName()).setDefault(Me.f_streetAddress.getId())
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "set()")
            End If
            Return success
        Catch jex9 As System.Exception
            Dim jt9 As Object = JR.throwable(jex9)
            If TypeOf jt9 Is JException Then
                Dim e As JException = jt9
            Dim [error] As String = "Failed to set billing Address"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "set()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

