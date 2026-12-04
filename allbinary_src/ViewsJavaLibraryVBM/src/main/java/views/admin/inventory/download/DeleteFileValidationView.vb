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

    Public Class DeleteFileValidationView
        Inherits DownloadableInventoryItemView
        Implements ValidationComponentInterface
        Public f_downloadItemId As String
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            MyBase.New(transformInfoInterface_, StringUtil.getInstance().f_EMPTY_STRING)
        
        Me.getFormData()
        End Sub
    

        Public Overloads Overrides Sub getFormData()
        Dim hashMap As HashMap = New RequestParams(Me.f_request).toHashMap()
        If hashMap Is Nothing Then
            Throw JR.toThrow(New JException("No Request Params Found"))
        End If
        Me.f_id = CType(hashMap.[get](Me.f_basicItemData.f_ID), String)
        Me.f_downloadItemId = CType(hashMap.[get](DownloadItemData.f_ID), String)
        End Sub
    

        Public Overridable Overloads Function isValid() As Object
        Try
            If (Me.f_id Is Nothing) OrElse (Not (StringValidationUtil.getInstance().isNumber(Me.f_id))) Then
                Return False
            End If
            Dim inventoryEntity_ As InventoryEntity = InventoryEntityFactory.getInstance().getInventoryEntityInstance()
            Me.f_itemInterface = inventoryEntity_.getItem(Me.f_id)
            If Me.f_itemInterface Is Nothing Then
                Return False
            End If
            Dim downloadItemsEntity_ As DownloadItemsEntity = DownloadItemsEntityFactory.getInstance().getDownloadItemsEntityInstance()
            Dim vector_ As BasicArrayList = downloadItemsEntity_.getForItem(Me.f_id, Me.f_downloadItemId)
            If vector_.size() <> 1 Then
                Return False
            End If
            Return True
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Return False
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
    

        Public Overridable Overloads Function validationInfo() As String
        Try
            Dim stringBuffer As StringMaker = New StringMaker()
            If (Me.f_id Is Nothing) OrElse (Not (StringValidationUtil.getInstance().isNumber(Me.f_id))) Then
                stringBuffer.append("Id is not valid.<br />")
            End If
            If InventoryEntityFactory.getInstance().getInventoryEntityInstance().getItem(Me.f_id) Is Nothing Then
                stringBuffer.append("Item does not exist.<br />")
            End If
            Dim downloadItemsEntity_ As DownloadItemsEntity = DownloadItemsEntityFactory.getInstance().getDownloadItemsEntityInstance()
            Dim vector_ As BasicArrayList = downloadItemsEntity_.getForItem(Me.f_id, Me.f_downloadItemId)
            If vector_.size() = 0 Then
                stringBuffer.append("DownloadItem does not exist.<br />")
            End If
            If vector_.size() > 1 Then
                stringBuffer.append("To Many DownloadItems exist.<br />")
            End If
            Return JR.toString(stringBuffer)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Return "Unkown Validation Error.<br />"
            Else
                Throw
            End If
        End Try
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

