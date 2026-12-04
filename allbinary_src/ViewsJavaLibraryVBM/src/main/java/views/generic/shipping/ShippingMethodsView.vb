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

    Public Class ShippingMethodsView
        Inherits HttpStoreComponentView
        Implements DomNodeInterface
        Public f_logUtil As LogUtil
        Public f_shippingMethods As ShippingMethods
        Public f_storeFrontInterface As StoreFrontInterface

        Private Sub jfields_ShippingMethodsView()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            MyBase.New(transformInfoInterface_)
            Me.jfields_ShippingMethodsView()
        
        Me.f_storeFrontInterface = StoreFrontFactory.getInstance(Me.getTransformInfoInterface().getStoreName())
        Me.f_shippingMethods = New ShippingMethods(Me.f_abeClientInformation, Me.f_storeFrontInterface)
        End Sub
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Try
            Dim shippingMethodsNode As Node = document_.createElement(ShippingMethodsData.f_SHIPPINGMETHODSORDERSUMMARIES)
            Dim order As OrderInterface = Me.getWeblisketSession().getOrder()
            Dim basket As BasketInterface = Me.getWeblisketSession().getOrder().getBasket()
            Dim shippingAddressesEntityInterface As StreetAddressesEntityInterface = ShippingAddressesEntityFactory.getInstance().getInstance(Me.getWeblisketSession().getUserName())
            Dim streetAddress_ As StreetAddress = shippingAddressesEntityInterface.getDefault()
            Dim shippingVector As BasicArrayList = Me.f_shippingMethods.[get]()
            Dim size As Integer = shippingVector.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim shippingMethodNode As Node = document_.createElement(ShippingMethodsData.f_SHIPPINGMETHODORDERSUMMARY)
                Dim shipping As ShippingInterface = CType(shippingVector.[get](index), ShippingInterface)
                Dim shippingView As DomNodeInterface = CType(shipping, DomNodeInterface)
                shippingMethodNode.appendChild(shippingView.toXmlNode(document_))
                Dim shippingCost As Money = shipping.getCost(order)
                Dim subTotal As Money = basket.getSubTotal()
                Dim taxRate As Object = TaxFactory.getInstance().getInstance(Me.f_abeClientInformation, Me.f_storeFrontInterface).getTaxRate(streetAddress_, Me.f_storeFrontInterface)
                Dim tax As Money = New Money()
                Dim total As Money = New Money()
                total.add(JR.toString(shippingCost))
                total.add(JR.toString(subTotal))
                tax.add(JR.toString(total))
                tax.multiply(taxRate)
                total.add(JR.toString(tax))
                shippingMethodNode.appendChild(ModDomHelper.createNameValueNodes(document_, ShippingMethodsData.f_SHIPPINGCOST, JR.toString(shippingCost)))
                shippingMethodNode.appendChild(ModDomHelper.createNameValueNodes(document_, ShippingMethodsData.f_TAXRATE, JR.toString(taxRate)))
                shippingMethodNode.appendChild(ModDomHelper.createNameValueNodes(document_, ShippingMethodsData.f_SUBTOTAL, JR.toString(subTotal)))
                shippingMethodNode.appendChild(ModDomHelper.createNameValueNodes(document_, ShippingMethodsData.f_TAX, JR.toString(tax)))
                shippingMethodNode.appendChild(ModDomHelper.createNameValueNodes(document_, ShippingMethodsData.f_TOTAL, JR.toString(total)))
                shippingMethodNode.appendChild(ModDomHelper.createNameValueNodes(document_, EntryData.getInstance().f_DEFAULT, Me.f_shippingMethods.getDefault().getName()))
                shippingMethodsNode.appendChild(shippingMethodNode)
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            Return shippingMethodsNode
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
            Dim [error] As String = "Failed to view ShippingMethods"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "view()", e)
            End If
            Return [error]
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

