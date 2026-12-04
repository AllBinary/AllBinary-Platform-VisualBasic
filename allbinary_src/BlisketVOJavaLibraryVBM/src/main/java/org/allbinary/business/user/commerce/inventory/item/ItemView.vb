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
    

        Public Sub New(ByVal itemInterface_ As OrderItemInterface, ByVal vector_ As BasicArrayList)
        Me.f_itemInterface = itemInterface_
        Me.f_vector = vector_
        End Sub
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim hashMap As HashMap = Me.f_itemInterface.toHashMap()
        Dim keySet As [Set] = hashMap.keySet()
        Dim node_ As Node = document_.createElement(ItemData.f_ITEM)
        Dim basicItemView_ As BasicItemView = New BasicItemView(Me.f_itemInterface, Me.f_vector)
        node_.appendChild(basicItemView_.toXmlNode(document_))
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        Dim nameArray As Object() = keySet.toArray()
        Dim size As Integer = nameArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim name As String = CType(nameArray(index), String)
            Dim value As String = CType(hashMap.[get](name), String)
            value = stringUtil_.getNonNull(value)
            node_.appendChild(ModDomHelper.createNameValueNodes(document_, name, value))
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Dim shippingAddressNode As Node = document_.createElement(StreetAddressData.f_NAME)
        shippingAddressNode.appendChild(Me.f_itemInterface.getShippingAddress().toXmlNode(document_))
        Return node_
        End Function
    End Class

End Namespace

