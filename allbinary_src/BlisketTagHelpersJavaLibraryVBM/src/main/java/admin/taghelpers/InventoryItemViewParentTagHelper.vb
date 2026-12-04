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

    Public Class InventoryItemViewParentTagHelper
        Public Shared f_instance As InventoryItemViewParentTagHelper

        Shared Sub New()
            InventoryItemViewParentTagHelper.f_instance = New InventoryItemViewParentTagHelper()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As InventoryItemViewParentTagHelper
        Return InventoryItemViewParentTagHelper.f_instance
        End Function
    

        Public Overridable Overloads Function getInventoryItemView(ByVal inventoryTag As HelperTag) As InventoryItemView
        If inventoryTag IsNot Nothing Then
            Me.checkForValidationViewHelper(inventoryTag.getHelper())
            Dim validationViewHelper_ As ValidationViewHelper = CType(inventoryTag.getHelper(), ValidationViewHelper)
            Dim viewObject As TransformInterface = validationViewHelper_.getViewObject()
            If viewObject.getTypeId() <> InventoryItemView.f_TYPE_ID Then
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Must have ")
                stringBuffer.append("InventoryItemView and not: ")
                stringBuffer.append(JR.getClass(inventoryTag.getHelper()))
                Throw JR.toThrow(New JException(JR.toString(stringBuffer)))
            End If
            Return CType(viewObject, InventoryItemView)
        Else
            Throw JR.toThrow(New JException("Must have parent tag."))
        End If
        End Function
    

        Public Overridable Overloads Function getDownloadableInventoryItemView(ByVal inventoryTag As HelperTag) As DownloadableInventoryItemView
        If inventoryTag IsNot Nothing Then
            Me.checkForValidationViewHelper(inventoryTag.getHelper())
            Dim validationViewHelper_ As ValidationViewHelper = CType(inventoryTag.getHelper(), ValidationViewHelper)
            Dim viewObject As TransformInterface = validationViewHelper_.getViewObject()
            If viewObject.getTypeId() <> DownloadableInventoryItemView.f_TYPE_ID Then
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Must have ")
                stringBuffer.append("DownloadableInventoryItemView and not: ")
                stringBuffer.append(JR.getClass(inventoryTag.getHelper()))
                Throw JR.toThrow(New JException(JR.toString(stringBuffer)))
            End If
            Return CType(viewObject, DownloadableInventoryItemView)
        Else
            Throw JR.toThrow(New JException("Must have parent tag."))
        End If
        End Function
    

        Public Overridable Overloads Function getRequestMapInterface(ByVal inventoryTag As HelperTag) As RequestMapInterface
        If inventoryTag IsNot Nothing Then
            Me.checkForValidationViewHelper(inventoryTag.getHelper())
            Dim validationViewHelper_ As ValidationViewHelper = CType(inventoryTag.getHelper(), ValidationViewHelper)
            Dim viewObject As TransformInterface = validationViewHelper_.getViewObject()
            If (viewObject.getTypeId() <> InventoryItemView.f_TYPE_ID) AndAlso (viewObject.getTypeId() <> DownloadableInventoryItemView.f_TYPE_ID) Then
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Must have ")
                stringBuffer.append("specific TYPE_ID and not: ")
                stringBuffer.append(JR.getClass(inventoryTag.getHelper()))
                Throw JR.toThrow(New JException(JR.toString(stringBuffer)))
            End If
            Return CType(viewObject, RequestMapInterface)
        Else
            Throw JR.toThrow(New JException("Must have parent tag."))
        End If
        End Function
    

        Public Overridable Overloads Sub checkForValidationViewHelper(ByVal helperObject As Object)
        If Not ((TypeOf helperObject Is ValidationViewHelper)) Then
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("Must have ")
            stringBuffer.append("ValidationViewHelper")
            stringBuffer.append("and not: ")
            stringBuffer.append(JR.getClass(helperObject))
            Throw JR.toThrow(New JException(JR.toString(stringBuffer)))
        End If
        End Sub
    End Class

End Namespace

