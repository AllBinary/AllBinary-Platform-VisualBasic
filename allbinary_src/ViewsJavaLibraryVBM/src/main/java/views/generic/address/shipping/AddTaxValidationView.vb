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

    Public Class AddTaxValidationView
        Inherits ShippingAddressView
        Implements ValidationComponentInterface
        Public f_logUtil As LogUtil

        Private Sub jfields_AddTaxValidationView()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            MyBase.New(transformInfoInterface_)
            Me.jfields_AddTaxValidationView()
        
        End Sub
    

        Public Overridable Overloads Function isValid() As Object
        Try
            Me.f_streetAddress = New StreetAddress(Me.getRequest())
            Dim storeFrontInterface_ As StoreFrontInterface = StoreFrontFactory.getInstance(Me.getTransformInfoInterface().getStoreName())
            Dim taxInterface As TaxModuleInterface = TaxFactory.getInstance().getInstance(Me.f_abeClientInformation, storeFrontInterface_)
            If taxInterface Is Nothing Then
                Return False
            End If
            If JR.same(taxInterface.isValid(Me.f_streetAddress, storeFrontInterface_), False) Then
                Return False
            End If
            Dim billingAddressesEntity As ShippingAddressesEntity = New ShippingAddressesEntity(Me.getWeblisketSession().getUserName())
            Dim streetAddressList As BasicArrayList = billingAddressesEntity.[get]()
            If streetAddressList Is Nothing Then
                Return False
            End If
            Dim size As Integer = streetAddressList.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim aStreetAddress As StreetAddress = CType(streetAddressList.[get](index), StreetAddress)
                If JString.compareTo(aStreetAddress.getName(), ShippingAddressData.f_TAX) = 0 Then
                    Return False
                End If
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            Return True
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                Me.f_logUtil.put("Failed to validate", Me, Me.f_commonStrings.f_IS_VALID, e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function validationInfo() As String
        Try
            Dim stringBuffer As StringMaker = New StringMaker()
            Dim storeFrontInterface_ As StoreFrontInterface = StoreFrontFactory.getInstance(Me.getTransformInfoInterface().getStoreName())
            Dim taxInterface As TaxModuleInterface = TaxFactory.getInstance().getInstance(Me.f_abeClientInformation, storeFrontInterface_)
            If taxInterface Is Nothing Then
                stringBuffer.append("Unable to Load Tax Component<br/>")
            Else
                If JR.same(taxInterface.isValid(Me.f_streetAddress, storeFrontInterface_), False) Then
                    stringBuffer.append("Unable to validate address with Tax Component<br/>")
                End If
            End If
            Dim billingAddressesEntity As ShippingAddressesEntity = New ShippingAddressesEntity(Me.getWeblisketSession().getUserName())
            Dim streetAddressList As BasicArrayList = billingAddressesEntity.[get]()
            Dim size As Integer = streetAddressList.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim aStreetAddress As StreetAddress = CType(streetAddressList.[get](index), StreetAddress)
                If JString.compareTo(aStreetAddress.getName(), ShippingAddressData.f_TAX) = 0 Then
                    stringBuffer.append("Not a valid tax location<br/>")
                End If
            jcontinue2:
                index += 1
            Loop
            End If
            jbreak2:
            Return JR.toString(stringBuffer)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                Me.f_logUtil.put("Failed to create validateInfo", Me, "validationInfo()", e)
            End If
            Return "Error Creating ValidationInfo"
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function toValidationInfoDoc() As Document
        Return Nothing
        End Function
    

        Public Overridable Overloads Function toValidationInfoNode(ByVal document_ As Document) As Node
        Return Nothing
        End Function
    

        Public Overloads Overrides Function getTransformInfoInterface() As TransformInfoInterface
        Return MyBase.getTransformInfoInterface()
        End Function

        Private Function jimpl_TransformInterface_getTypeId_1() As Integer Implements TransformInterface.getTypeId
            Return Me.getTypeId()
        End Function

        Private Sub jimpl_TransformInterface_setTransformDocumentInterface_2(ByVal jp0 As TransformDocumentInterface) Implements TransformInterface.setTransformDocumentInterface
            Me.setTransformDocumentInterface(jp0)
        End Sub

        Private Function jimpl_TransformInterface_getTransformDocumentInterface_3() As TransformDocumentInterface Implements TransformInterface.getTransformDocumentInterface
            Return Me.getTransformDocumentInterface()
        End Function

        Private Function jimpl_TransformInterface_view_4() As String Implements TransformInterface.view
            Return Me.view()
        End Function

        Private Function jimpl_ValidationInterface_isValid_1() As Object Implements ValidationInterface.isValid
            Return Me.isValid()
        End Function

        Private Function jimpl_ValidationInterface_toValidationInfoNode_2(ByVal jp0 As Document) As Node Implements ValidationInterface.toValidationInfoNode
            Return Me.toValidationInfoNode(jp0)
        End Function

        Private Function jimpl_ValidationInterface_toValidationInfoDoc_3() As Document Implements ValidationInterface.toValidationInfoDoc
            Return Me.toValidationInfoDoc()
        End Function

        Private Function jimpl_ValidationInterface_validationInfo_4() As String Implements ValidationInterface.validationInfo
            Return Me.validationInfo()
        End Function

        Private Function jimpl_DomDocumentMappingInterface_toXmlDoc_1() As Document Implements DomDocumentMappingInterface.toXmlDoc
            Return Me.toXmlDoc()
        End Function

        Private Function jimpl_CompositeTransformInfoInterface_getTransformInfoInterface_1() As TransformInfoInterface Implements CompositeTransformInfoInterface.getTransformInfoInterface
            Return Me.getTransformInfoInterface()
        End Function
    End Class

End Namespace

