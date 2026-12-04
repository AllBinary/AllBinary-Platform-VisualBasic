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

    Public Class BasketView
        Inherits HttpStoreComponentView
        Implements DomNodeInterface
        Public f_logUtil As LogUtil
        Public f_request As HttpServletRequest

        Private Sub jfields_BasketView()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            MyBase.New(transformInfoInterface_)
            Me.jfields_BasketView()
        
        Me.f_request = CType(Me.getPageContext().getRequest(), HttpServletRequest)
        End Sub
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Try
            Dim inventoryEntity_ As InventoryEntity = InventoryEntityFactory.getInstance().getInventoryEntityInstance()
            Dim basketInterface_ As BasketInterface = Me.getWeblisketSession().getOrder().getBasket()
            Dim basketNode As Node = document_.createElement(BasketData.f_BASKET)
            Dim itemsAndNumberInBasket As HashMap = basketInterface_.getItems()
            Dim numberOfResults As Integer = 1
            Dim items As [Set] = itemsAndNumberInBasket.keySet()
            Dim productArray As Object() = items.toArray()
            Dim size As Integer = productArray.Length
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim product As String = JString.newString(CType(productArray(index), String))
                Dim itemInterface_ As ItemInterface = inventoryEntity_.getItem(product)
                If itemInterface_ IsNot Nothing Then
                    Dim basicItemView_ As BasicItemView = New BasicItemView(itemInterface_, New BasicArrayListD())
                    Dim node_ As Node = basicItemView_.toXmlNode(document_)
                    Dim numberInBasket As String = JR.toString(basketInterface_.getNumberOf(product))
                    node_.appendChild(ModDomHelper.createNameValueNodes(document_, BasketData.f_ITEMTOTALINBASKET, numberInBasket))
                    Dim itemPrice As Money = itemInterface_.getPrice()
                    Dim itemTotal As Money = New Money(itemPrice)
                    itemTotal.multiply(basketInterface_.getNumberOf(product).intValue())
                    node_.appendChild(ModDomHelper.createNameValueNodes(document_, BasketData.f_ITEMTOTAL, JR.toString(itemTotal)))
                    basketNode.appendChild(node_)
                Else
                    Me.f_logUtil.putF("Product Failed: " & JR.str(product), Me, "toXmlNode")
                End If
                numberOfResults += 1
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            Dim totalNumberNode As Node = document_.createElement(SearchData.f_TOTAL_NUMBER_ITEMS)
            Dim totalNumberTextNode As Node = document_.createTextNode(JR.toString(basketInterface_.getNumberOfItems()))
            totalNumberNode.appendChild(totalNumberTextNode)
            Dim totalWeightNode As Node = document_.createElement(BasketData.f_TOTALWEIGHT)
            Dim totalWeightTextNode As Node = document_.createTextNode(JString.toString(basketInterface_.getTotalWeight()))
            totalWeightNode.appendChild(totalWeightTextNode)
            Dim subTotalNode As Node = document_.createElement(BasketData.f_SUBTOTAL)
            Dim subTotalTextNode As Node = document_.createTextNode(JR.toString(basketInterface_.getSubTotal()))
            subTotalNode.appendChild(subTotalTextNode)
            basketNode.appendChild(totalNumberNode)
            basketNode.appendChild(totalWeightNode)
            basketNode.appendChild(subTotalNode)
            Return basketNode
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

