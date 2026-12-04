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

    Public Class BasicItemView
        Implements DomNodeInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_basicItemData As BasicItemData
        Public f_itemInterface As ItemInterface
        Public f_vector As BasicArrayList

        Private Sub jfields_BasicItemView()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_basicItemData = BasicItemData.getInstance()
        End Sub
    

        Public Sub New(ByVal itemInterface_ As ItemInterface, ByVal vector_ As BasicArrayList)
            Me.jfields_BasicItemView()
        Me.f_itemInterface = itemInterface_
        Me.f_vector = vector_
        End Sub
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRODUCTSEARCHLOGGING) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "toXmlNode")
        End If
        Dim hashMap As HashMap = Me.f_itemInterface.toHashMap()
        Dim EMPTY_STRING As String = StringUtil.getInstance().f_EMPTY_STRING
        hashMap.put(Me.f_basicItemData.f_IMAGE, EMPTY_STRING)
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        Dim keySet As [Set] = hashMap.keySet()
        Dim node_ As Node = document_.createElement(Me.f_basicItemData.f_ITEM)
        Dim nameArray As Object() = keySet.toArray()
        Dim size2 As Integer = nameArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size2
            Dim name As String = CType(nameArray(index), String)
            Dim value As String = CType(hashMap.[get](name), String)
            value = stringUtil_.getNonNull(value)
            node_.appendChild(ModDomHelper.createNameValueNodes(document_, name, value))
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Dim totalNode As Node = ModDomHelper.createNameValueNodes(document_, Me.f_basicItemData.f_TOTAL, JR.toString(Me.f_itemInterface.getTotal()))
        node_.appendChild(totalNode)
        Dim size As Integer = Me.f_vector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim domNodeInterface_ As DomNodeInterface = CType(Me.f_vector.[get](index), DomNodeInterface)
            Dim customNode As Node = domNodeInterface_.toXmlNode(document_)
            node_.appendChild(customNode)
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return node_
        End Function
    

        Public Overridable Overloads Function toXmlDoc() As Document
        Return Nothing
        End Function
    

        Public Overridable Overloads Function view() As String
        Return Nothing
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

