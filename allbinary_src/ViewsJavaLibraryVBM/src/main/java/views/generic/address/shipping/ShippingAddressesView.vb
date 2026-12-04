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

    Public Class ShippingAddressesView
        Inherits HttpStoreComponentView
        Implements DomNodeInterface
        Public f_logUtil As LogUtil
        Public f_request As HttpServletRequest
        Public f_streetAddressList As BasicArrayList

        Private Sub jfields_ShippingAddressesView()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            MyBase.New(transformInfoInterface_)
            Me.jfields_ShippingAddressesView()
        
        Dim httpTransformInfoInterface As TransformInfoHttpInterface = CType(Me.getTransformInfoInterface(), TransformInfoHttpInterface)
        Me.f_request = CType(httpTransformInfoInterface.getPageContext().getRequest(), HttpServletRequest)
        End Sub
    

        Public Overridable Overloads Function getRequest() As HttpServletRequest
        Return Me.f_request
        End Function
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Try
            Dim billingAddressesNode As Node = document_.createElement(ShippingAddressData.f_MULTIPLE)
            Dim size As Integer = Me.f_streetAddressList.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim streetAddress_ As StreetAddress = CType(Me.f_streetAddressList.[get](index), StreetAddress)
                billingAddressesNode.appendChild(streetAddress_.toXmlNode(document_))
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            billingAddressesNode.appendChild(ModDomHelper.createNameValueNodes(document_, StreetAddressData.f_NUMBEROFADDRESSES, JR.toString(JR.boxInteger(Me.f_streetAddressList.size()))))
            Return billingAddressesNode
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_XSLLOGGINGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "toXmlNode", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Sub addDomNodeInterfaces()
        Me.addDomNodeInterface(CType(Me, DomNodeInterface))
        End Sub
    

        Public Overloads Overrides Function view() As String
        Try
            Me.addDomNodeInterfaces()
            Return MyBase.view()
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "view()", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

