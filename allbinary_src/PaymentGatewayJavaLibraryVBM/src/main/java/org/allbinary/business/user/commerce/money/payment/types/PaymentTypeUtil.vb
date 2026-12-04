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

    Public Class PaymentTypeUtil
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_PAYMENTGATEWAYFILEPATHSTRING As String
        Public f_SHIPPINGMETHODSFILENAME As String
        Public f_defaultName As String
        Public f_paymentTypeVector As BasicArrayList
        Public Shared f_instance As PaymentTypeUtil

        Shared Sub New()
            PaymentTypeUtil.f_instance = New PaymentTypeUtil()
        End Sub

        Private Sub jfields_PaymentTypeUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_SHIPPINGMETHODSFILENAME = "paymentGatewayTypes.xml"
            Me.f_defaultName = Nothing
            Me.f_paymentTypeVector = New BasicArrayListD()
        End Sub
    
    

        Public Shared Overloads Function getInstance() As PaymentTypeUtil
        Return PaymentTypeUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_PaymentTypeUtil()
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim sep As String = AbPathData.getInstance().f_SEPARATOR
        stringBuffer.append(sep)
        stringBuffer.append("generic")
        stringBuffer.append(sep)
        stringBuffer.append("user")
        stringBuffer.append(sep)
        stringBuffer.append("commerce")
        stringBuffer.append(sep)
        stringBuffer.append("money")
        stringBuffer.append(sep)
        stringBuffer.append("payment")
        stringBuffer.append(sep)
        stringBuffer.append("gateway")
        stringBuffer.append(sep)
        Me.f_PAYMENTGATEWAYFILEPATHSTRING = JR.toString(stringBuffer)
        End Sub
    

        Public Overridable Overloads Sub add(ByVal paymentType_ As PaymentType)
        Me.f_paymentTypeVector.add(paymentType_)
        End Sub
    

        Public Overridable Overloads Function [get](ByVal paymentTypeString As String) As PaymentType
        Dim size As Integer = Me.f_paymentTypeVector.size()
        If True Then
        Dim i As Integer = 0
        Do While i < size
            Dim paymentType_ As PaymentType = CType(Me.f_paymentTypeVector.[get](i), PaymentType)
            If JString.compareTo(paymentType_.getBasicPaymentType().getName(), paymentTypeString) = 0 Then
                Return paymentType_
            End If
        jcontinue1:
            i += 1
        Loop
        End If
        jbreak1:
        Throw JR.toThrow(New JException("Unknown PaymentType: " & JR.str(paymentTypeString)))
        End Function
    

        Public Overridable Overloads Sub initDefault(ByVal storeName As String)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PAYMENT) Then
            Me.f_logUtil.putF("initDefault Payment: " & JR.str(Me.f_defaultName), Me, "initDefault")
        End If
        If StringValidationUtil.getInstance().isEmpty(Me.f_defaultName) Then
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append(URLGLOBALS.getMainPath())
            stringBuffer.append(FREEBLISKET_PATH_GLOBALS.getInstance().f_XSLPATH)
            stringBuffer.append(storeName)
            stringBuffer.append(AbPathData.getInstance().f_SEPARATOR)
            stringBuffer.append(Me.f_PAYMENTGATEWAYFILEPATHSTRING)
            Dim abPath_ As AbPath = CType(New AbPath(JR.toString(stringBuffer), Me.f_SHIPPINGMETHODSFILENAME), AbPath)
            Dim data As String = New CryptFileReader(TransformInfoObjectConfigData.getInstance().f_UNCRYPTED_EXTENSION, TransformInfoObjectConfigData.getInstance().f_ENCRYPTED_EXTENSION).[get](abPath_)
            Dim document_ As Document = DomDocumentHelper.create(data)
            Dim nodeList As NodeList = document_.getElementsByTagName(PaymentGatewaysData.f_NAME)
            If True Then
            Dim index As Integer = 0
            Do While index < nodeList.getLength()
                Dim node_ As Node = nodeList.item(index)
                Dim defaultPaymentGatewayNode As Node = DomSearchHelper.getNode(EntryData.getInstance().f_DEFAULT, node_.getChildNodes())
                Dim defaultPaymentGatewayNodeValue As String = DomNodeHelper.getTextNodeValue(defaultPaymentGatewayNode)
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PAYMENT) Then
                    Me.f_logUtil.putF("DefaultPaymentGatewayNodeValue: " & JR.str(defaultPaymentGatewayNodeValue), Me, "initDefault")
                End If
                If Not (StringValidationUtil.getInstance().isEmpty(defaultPaymentGatewayNodeValue)) Then
                    Me.f_defaultName = defaultPaymentGatewayNodeValue
                End If
            jcontinue2:
                index += 1
            Loop
            End If
            jbreak2:
        End If
        End Sub
    

        Public Overridable Overloads Function getDefault(ByVal storeName As String) As PaymentType
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PAYMENT) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "getDefault")
        End If
        Me.initDefault(storeName)
        If Not (StringValidationUtil.getInstance().isEmpty(Me.f_defaultName)) Then
            Return Me.[get](Me.f_defaultName)
        End If
        Throw JR.toThrow(New JException("No Default: " & JR.str(Me.f_defaultName)))
        End Function
    

        Public Overridable Overloads Function isContain(ByVal paymentType_ As PaymentType) As Boolean
        Return Me.f_paymentTypeVector.contains(paymentType_)
        End Function
    

        Public Overridable Overloads Function difference(ByVal a_PaymentTypeVector As BasicArrayList) As BasicArrayList
        Dim diff As BasicArrayList = New BasicArrayListD()
        Dim size As Integer = Me.f_paymentTypeVector.size()
        If True Then
        Dim i As Integer = 0
        Do While i < size
            Dim paymentType_ As PaymentType = CType(Me.f_paymentTypeVector.[get](i), PaymentType)
            If Not (a_PaymentTypeVector.contains(paymentType_)) Then
            diff.add(paymentType_)
            End If
        jcontinue3:
            i += 1
        Loop
        End If
        jbreak3:
        Return diff
        End Function
    End Class

End Namespace

