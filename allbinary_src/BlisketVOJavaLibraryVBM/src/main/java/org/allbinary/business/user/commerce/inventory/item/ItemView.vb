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

    Public Class ItemView
        Public f_itemInterface As OrderItemInterface
        Public f_vector As BasicArrayList
    

        Public Sub New(ByVal itemInterface As OrderItemInterface, ByVal vector As BasicArrayList)
        Me.f_itemInterface = itemInterface
        Me.f_vector = vector
        End Sub
    

        Public Overridable Overloads Function toXmlNode(ByVal document As Document) As Node
        Dim hashMap As HashMap = Me.f_itemInterface.toHashMap()
        Dim keySet As [Set] = hashMap.keySet()
        Dim node As Node = document.createElement(ItemData.f_ITEM)
        Dim basicItemView As BasicItemView = New BasicItemView(Me.f_itemInterface, Me.f_vector)
        node.appendChild(basicItemView.toXmlNode(document))
        Dim stringUtil As StringUtil = StringUtil.getInstance()
        Dim nameArray As Object() = keySet.toArray()
        Dim size As Integer = nameArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim name As String = CType(nameArray(index), String)
            Dim value As String = CType(hashMap.[get](name), String)
            value = stringUtil.getNonNull(value)
            node.appendChild(ModDomHelper.createNameValueNodes(document, name, value))
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Dim shippingAddressNode As Node = document.createElement(StreetAddressData.f_NAME)
        shippingAddressNode.appendChild(Me.f_itemInterface.getShippingAddress().toXmlNode(document))
        Return node
        End Function
    End Class

End Namespace

