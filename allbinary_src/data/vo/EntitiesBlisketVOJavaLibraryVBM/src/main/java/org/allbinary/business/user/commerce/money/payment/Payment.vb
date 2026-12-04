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

    Public Class Payment
        Implements PaymentInterface, DomNodeInterface
        Public f_name As String
        Public f_expiration As String
        Public f_encryption As String
        Public f_number As String
        Public f_id As String
        Public f_type As String
        Public f_tenderType As String
        Public f_transactionType As String
        Public f_aba As String
        Public f_account As String
        Public f_accountType As String
        Public f_authorizationCode As String
        Public f_checkNumber As String
        Public f_checkType As String
        Public f_driversLicense As String
        Public f_magneticInkCheckReader As String
        Public f_isDefault As Boolean

        Private Sub jfields_Payment()
            Me.f_isDefault = False
        End Sub
    

        Public Sub New(ByVal payment_ As HashMap)
            Me.jfields_Payment()
        Me.f_name = CType(payment_.[get](PaymentData.f_NAME), String)
        Me.f_type = CType(payment_.[get](PaymentData.f_TYPE), String)
        Me.f_expiration = CType(payment_.[get](PaymentData.f_EXPIRATION), String)
        Me.f_encryption = CType(payment_.[get](EntryData.getInstance().f_ENCRYPTION), String)
        Me.f_number = CType(New SuperCrypt(JR.intValue(JR.boxInteger(Me.f_encryption))).decrypt(CType(payment_.[get](PaymentData.f_NUMBER), String)), String)
        Me.f_id = CType(payment_.[get](PaymentData.f_ID), String)
        Dim def As String = CType(payment_.[get](EntryData.getInstance().f_DEFAULT), String)
        If (def IsNot Nothing) AndAlso (JString.compareTo(def, EntryData.getInstance().f_DEFAULT) = 0) Then
            Me.f_isDefault = True
        Else
            Me.f_isDefault = False
        End If
        Me.f_tenderType = CType(payment_.[get](PaymentData.f_TENDERTYPE), String)
        Me.f_transactionType = CType(payment_.[get](PaymentData.f_TRANSACTIONTYPE), String)
        Me.f_aba = CType(payment_.[get](PaymentData.f_ABA), String)
        Me.f_account = CType(payment_.[get](PaymentData.f_ACCOUNT), String)
        Me.f_accountType = CType(payment_.[get](PaymentData.f_ACCOUNTTYPE), String)
        Me.f_authorizationCode = CType(payment_.[get](PaymentData.f_AUTHORIZATIONCODE), String)
        Me.f_checkNumber = CType(payment_.[get](PaymentData.f_CHECKNUMBER), String)
        Me.f_checkType = CType(payment_.[get](PaymentData.f_CHECKTYPE), String)
        Me.f_driversLicense = CType(payment_.[get](PaymentData.f_DRIVERSLICENSE), String)
        Me.f_magneticInkCheckReader = CType(payment_.[get](PaymentData.f_MAGNETICINKCHECKREADER), String)
        End Sub
    

        Public Sub New(ByVal request As ServletRequest)
            Me.jfields_Payment()
        Me.f_name = request.getParameter(PaymentData.f_NAME)
        Me.f_type = request.getParameter(PaymentData.f_TYPE)
        Me.f_expiration = request.getParameter(PaymentData.f_EXPIRATION)
        Me.f_number = request.getParameter(PaymentData.f_NUMBER)
        Me.f_tenderType = request.getParameter(PaymentData.f_TENDERTYPE)
        Me.f_transactionType = request.getParameter(PaymentData.f_TRANSACTIONTYPE)
        Me.f_aba = request.getParameter(PaymentData.f_ABA)
        Me.f_account = request.getParameter(PaymentData.f_ACCOUNT)
        Me.f_accountType = request.getParameter(PaymentData.f_ACCOUNTTYPE)
        Me.f_authorizationCode = request.getParameter(PaymentData.f_AUTHORIZATIONCODE)
        Me.f_checkNumber = request.getParameter(PaymentData.f_CHECKNUMBER)
        Me.f_checkType = request.getParameter(PaymentData.f_CHECKTYPE)
        Me.f_driversLicense = request.getParameter(PaymentData.f_DRIVERSLICENSE)
        Me.f_magneticInkCheckReader = request.getParameter(PaymentData.f_MAGNETICINKCHECKREADER)
        End Sub
    

        Public Sub New()
            Me.jfields_Payment()
        End Sub
    

        Public Overridable Overloads Function isValid() As Object
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        Dim aFalse As Object = False
        If (Me.f_name Is Nothing) OrElse (JString.compareTo(Me.f_name, stringUtil_.f_EMPTY_STRING) = 0) Then
            Return aFalse
        End If
        If (Me.f_type Is Nothing) OrElse (JString.compareTo(Me.f_type, stringUtil_.f_EMPTY_STRING) = 0) Then
            Return aFalse
        End If
        If (Me.f_expiration Is Nothing) OrElse (JString.compareTo(Me.f_expiration, stringUtil_.f_EMPTY_STRING) = 0) Then
            Return aFalse
        End If
        If (Me.f_number Is Nothing) OrElse (JString.compareTo(Me.f_number, stringUtil_.f_EMPTY_STRING) = 0) Then
            Return aFalse
        End If
        If JString.length(Me.f_number) > CreditCardType.f_MAXLEN Then
            Return aFalse
        End If
        Return True
        End Function
    

        Public Overridable Overloads Sub setTenderType(ByVal value As String)
        Me.f_tenderType = value
        End Sub
    

        Public Overridable Overloads Sub setTransactionType(ByVal value As String)
        Me.f_transactionType = value
        End Sub
    

        Public Overridable Overloads Sub setAuthorizationCode(ByVal value As String)
        Me.f_authorizationCode = value
        End Sub
    

        Public Overridable Overloads Sub setCheckType(ByVal value As String)
        Me.f_checkType = value
        End Sub
    

        Public Overridable Overloads Sub setCheckNumber(ByVal value As String)
        Me.f_checkNumber = value
        End Sub
    

        Public Overridable Overloads Sub setDriversLicense(ByVal value As String)
        Me.f_driversLicense = value
        End Sub
    

        Public Overridable Overloads Sub setMagneticInkCheckReader(ByVal value As String)
        Me.f_magneticInkCheckReader = value
        End Sub
    

        Public Overridable Overloads Sub setAba(ByVal value As String)
        Me.f_aba = value
        End Sub
    

        Public Overridable Overloads Sub setAccountType(ByVal value As String)
        Me.f_accountType = value
        End Sub
    

        Public Overridable Overloads Sub setName(ByVal value As String)
        Me.f_name = value
        End Sub
    

        Public Overridable Overloads Sub setType(ByVal value As String)
        Me.f_type = value
        End Sub
    

        Public Overridable Overloads Sub setExpiration(ByVal value As String)
        Me.f_expiration = value
        End Sub
    

        Public Overridable Overloads Sub setNumber(ByVal value As String)
        Me.f_number = value
        End Sub
    

        Public Overridable Overloads Function getId() As String
        Return Me.f_id
        End Function
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Function [getType]() As String
        Return Me.f_type
        End Function
    

        Public Overridable Overloads Function getExpiration() As String
        Return Me.f_expiration
        End Function
    

        Public Overridable Overloads Function getEncryption() As String
        Return Me.f_encryption
        End Function
    

        Public Overridable Overloads Function getNumber() As String
        Return Me.f_number
        End Function
    

        Public Overridable Overloads Function getTenderType() As String
        Return Me.f_tenderType
        End Function
    

        Public Overridable Overloads Function getTransactionType() As String
        Return Me.f_transactionType
        End Function
    

        Public Overridable Overloads Function getAba() As String
        Return Me.f_aba
        End Function
    

        Public Overridable Overloads Function getAccount() As String
        Return Me.f_account
        End Function
    

        Public Overridable Overloads Function getAccountType() As String
        Return Me.f_accountType
        End Function
    

        Public Overridable Overloads Function getAuthorizationCode() As String
        Return Me.f_authorizationCode
        End Function
    

        Public Overridable Overloads Function getCheckNumber() As String
        Return Me.f_checkNumber
        End Function
    

        Public Overridable Overloads Function getCheckType() As String
        Return Me.f_checkType
        End Function
    

        Public Overridable Overloads Function getDriversLicense() As String
        Return Me.f_driversLicense
        End Function
    

        Public Overridable Overloads Function getMagneticInkCheckReader() As String
        Return Me.f_magneticInkCheckReader
        End Function
    

        Public Overridable Overloads Function getLastFour() As String
        If (JString.length(Me.f_number) > PaymentData.f_MIN) AndAlso (JString.length(Me.f_number) <= PaymentData.f_MAX) Then
            Return JString.substring(Me.f_number, JString.length(Me.f_number) - 4)
        Else
            Return "Invalid #"
        End If
        End Function
    

        Public Overridable Overloads Function isDefault() As Boolean
        Return Me.f_isDefault
        End Function
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        hashMap.put(PaymentData.f_NAME, Me.f_name)
        hashMap.put(PaymentData.f_TYPE, Me.f_type)
        hashMap.put(PaymentData.f_EXPIRATION, Me.f_expiration)
        hashMap.put(PaymentData.f_NUMBER, Me.getLastFour())
        hashMap.put(PaymentData.f_TENDERTYPE, Me.f_tenderType)
        hashMap.put(PaymentData.f_TRANSACTIONTYPE, Me.f_transactionType)
        hashMap.put(PaymentData.f_ABA, Me.f_aba)
        hashMap.put(PaymentData.f_ACCOUNT, Me.f_account)
        hashMap.put(PaymentData.f_ACCOUNTTYPE, Me.f_accountType)
        hashMap.put(PaymentData.f_AUTHORIZATIONCODE, Me.f_authorizationCode)
        hashMap.put(PaymentData.f_CHECKNUMBER, Me.f_checkNumber)
        hashMap.put(PaymentData.f_DRIVERSLICENSE, Me.f_driversLicense)
        hashMap.put(PaymentData.f_MAGNETICINKCHECKREADER, Me.f_magneticInkCheckReader)
        If Me.f_isDefault Then
            hashMap.put(EntryData.getInstance().f_DEFAULT, EntryData.getInstance().f_DEFAULT)
        Else
            hashMap.put(EntryData.getInstance().f_DEFAULT, StringUtil.getInstance().f_EMPTY_STRING)
        End If
        Return hashMap
        End Function
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim hashMap As HashMap = Me.toHashMap()
        Dim node_ As Node = ModDomHelper.createNameValueNodes(document_, PaymentData.f_PAYMENT, hashMap)
        Return node_
        End Function
    

        Public Overridable Overloads Function toXmlDoc() As Document
        Return Nothing
        End Function
    

        Public Overridable Overloads Function view() As String
        Return Nothing
        End Function
    

        Public Overridable Overloads Function toValidationInfoDoc() As Document
        Return Nothing
        End Function
    

        Public Overridable Overloads Function toValidationInfoNode(ByVal document_ As Document) As Node
        Return Nothing
        End Function
    

        Public Overridable Overloads Function validationInfo() As String
        Return Nothing
        End Function

        Private Sub jimpl_PaymentInterface_setName_1(ByVal jp0 As String) Implements PaymentInterface.setName
            Me.setName(jp0)
        End Sub

        Private Sub jimpl_PaymentInterface_setType_2(ByVal jp0 As String) Implements PaymentInterface.setType
            Me.setType(jp0)
        End Sub

        Private Sub jimpl_PaymentInterface_setExpiration_3(ByVal jp0 As String) Implements PaymentInterface.setExpiration
            Me.setExpiration(jp0)
        End Sub

        Private Sub jimpl_PaymentInterface_setNumber_4(ByVal jp0 As String) Implements PaymentInterface.setNumber
            Me.setNumber(jp0)
        End Sub

        Private Function jimpl_PaymentInterface_getId_5() As String Implements PaymentInterface.getId
            Return Me.getId()
        End Function

        Private Function jimpl_PaymentInterface_getName_6() As String Implements PaymentInterface.getName
            Return Me.getName()
        End Function

        Private Function jimpl_PaymentInterface_getType_7() As String Implements PaymentInterface.[getType]
            Return Me.[getType]()
        End Function

        Private Function jimpl_PaymentInterface_getExpiration_8() As String Implements PaymentInterface.getExpiration
            Return Me.getExpiration()
        End Function

        Private Function jimpl_PaymentInterface_getEncryption_9() As String Implements PaymentInterface.getEncryption
            Return Me.getEncryption()
        End Function

        Private Function jimpl_PaymentInterface_getNumber_10() As String Implements PaymentInterface.getNumber
            Return Me.getNumber()
        End Function

        Private Function jimpl_PaymentInterface_getLastFour_11() As String Implements PaymentInterface.getLastFour
            Return Me.getLastFour()
        End Function

        Private Function jimpl_PaymentInterface_isDefault_12() As Boolean Implements PaymentInterface.isDefault
            Return Me.isDefault()
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

