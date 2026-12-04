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

    Public Class UpdateTaxValidationView
        Inherits ShippingAddressView
        Implements ValidationComponentInterface
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            MyBase.New(transformInfoInterface_)
        
        End Sub
    

        Public Overridable Overloads Function isValid() As Object
        Me.f_streetAddress = New StreetAddress(Me.getRequest())
        Dim storeFrontInterface_ As StoreFrontInterface = StoreFrontFactory.getInstance(Me.getTransformInfoInterface().getStoreName())
        If JR.same(TaxFactory.getInstance().getInstance(Me.f_abeClientInformation, storeFrontInterface_).isValid(Me.f_streetAddress, storeFrontInterface_), False) Then
            Return False
        End If
        Dim billingAddressesEntity As ShippingAddressesEntity = New ShippingAddressesEntity(Me.getWeblisketSession().getUserName())
        Dim streetAddressList As BasicArrayList = billingAddressesEntity.[get]()
        If streetAddressList Is Nothing Then
            Return False
        End If
        Dim count As Integer = 0
        Dim size As Integer = streetAddressList.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim aStreetAddress As StreetAddress = CType(streetAddressList.[get](index), StreetAddress)
            If JString.compareTo(aStreetAddress.getName(), ShippingAddressData.f_TAX) = 0 Then
                count += 1
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        If count <> 1 Then
        Return False
        End If
        Return True
        End Function
    

        Public Overridable Overloads Function validationInfo() As String
        Return "Unable to update tax location."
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

