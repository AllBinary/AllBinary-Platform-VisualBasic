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

    Public Class InventoryColumnUtil
        Public f_logUtil As LogUtil
        Public f_basicItemData As BasicItemData
        Public Shared f_instance As InventoryColumnUtil

        Shared Sub New()
            InventoryColumnUtil.f_instance = New InventoryColumnUtil()
        End Sub

        Public Sub New()
            Me.jfields_InventoryColumnUtil()
        End Sub

        Private Sub jfields_InventoryColumnUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_basicItemData = BasicItemData.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As InventoryColumnUtil
        Return InventoryColumnUtil.f_instance
        End Function
    

        Public Overridable Overloads Function getColumnWhereLike(ByVal inventoryEntity_ As InventoryEntity, ByVal category As String, ByVal column As String) As BasicArrayList
        Me.f_logUtil.putF("Start Category: " & JR.str(category), Me, "getKeywords")
        Dim keywords As BasicArrayList = New BasicArrayListD()
        Dim vectorOfHashMaps As BasicArrayList = inventoryEntity_.getAllRows()
        Dim size As Integer = vectorOfHashMaps.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim hashMap As HashMap = CType(vectorOfHashMaps.[get](index), HashMap)
            Dim categoryName As String = CType(hashMap.[get](Me.f_basicItemData.f_CATEGORY), String)
            If (Not (StringValidationUtil.getInstance().isEmpty(categoryName))) AndAlso JString.startsWith(categoryName, category) Then
                keywords.add(hashMap.[get](column))
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return keywords
        End Function
    End Class

End Namespace

