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

    Public Class InventorySearchProductUtil
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_ITEM_NOT_FOUND As String
        Public Shared f_instance As InventorySearchProductUtil

        Shared Sub New()
            InventorySearchProductUtil.f_instance = New InventorySearchProductUtil()
        End Sub

        Public Sub New()
            Me.jfields_InventorySearchProductUtil()
        End Sub

        Private Sub jfields_InventorySearchProductUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_ITEM_NOT_FOUND = "Item Not Found."
        End Sub
    

        Public Shared Overloads Function getInstance() As InventorySearchProductUtil
        Return InventorySearchProductUtil.f_instance
        End Function
    

        Public Overridable Overloads Function getProduct(ByVal abeClientInformation As AbeClientInformationInterface, ByVal searchRequest As SearchRequest, ByVal product As String) As String
        Try
            Dim inventoryEntityInterface As InventoryEntity = InventoryEntityFactory.getInstance().getInventoryEntityInstance()
            Dim itemInterface As ItemInterface = inventoryEntityInterface.getItem(product)
            If itemInterface IsNot Nothing Then
                Dim viewDocumentInterface As TransformDocumentInterface = TransformStoreDocumentFactory.getInstance(searchRequest)
                viewDocumentInterface.getBaseNode().appendChild(New BasicItemView(itemInterface, New BasicArrayListD()).toXmlNode(viewDocumentInterface.getDoc()))
                Dim success As String = XmlDocumentHelper.toString(viewDocumentInterface.getDoc())
                Dim outputStr As String = New StoreTransformer(abeClientInformation, CType(New TransformInfoHttpSearch(searchRequest), TransformInfoInterface)).translate(success)
                Return outputStr
            Else
                Return Me.f_ITEM_NOT_FOUND
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRODUCTSEARCHLOGGINGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "getProduct", e)
            End If
            Throw JR.toThrow(New JException("Failed to getProduct"))
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

