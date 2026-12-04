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

    Public Class InventoryView
        Inherits HttpStoreComponentView
        Implements DomNodeInterface
        Public f_logUtil As LogUtil

        Private Sub jfields_InventoryView()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            MyBase.New(transformInfoInterface_)
            Me.jfields_InventoryView()
        
        End Sub
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("Starting", Me, "toXmlNode")
            End If
            Dim inventoryEntityInterface_ As InventoryEntity = InventoryEntityFactory.getInstance().getInventoryEntityInstance()
            Dim inventoryNode As Node = document_.createElement(InventoryData.f_INVENTORY)
            Dim itemVector As BasicArrayList = inventoryEntityInterface_.getItems(StoreFrontFactory.getInstance(Me.getTransformInfoInterface().getStoreName()))
            inventoryNode.appendChild(ModDomHelper.createNameValueNodes(document_, SearchData.f_TOTAL_NUMBER_ITEMS_ON_THIS_PAGE, JR.toString(JR.boxInteger(itemVector.size()))))
            Dim size As Integer = itemVector.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim itemInterface_ As ItemInterface = CType(itemVector.[get](index), ItemInterface)
                If itemInterface_ IsNot Nothing Then
                    Dim node_ As Node = New BasicItemView(itemInterface_, New BasicArrayListD()).toXmlNode(document_)
                    inventoryNode.appendChild(node_)
                Else
                    Me.f_logUtil.putF("Inventory", Me, "toXmlNode")
                End If
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            Return inventoryNode
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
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
            Dim [error] As String = "Failed to view Inventory"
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

