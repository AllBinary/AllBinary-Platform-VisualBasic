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

    Public Class ModDomHelper
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function createTextNode(ByVal document As Document, ByVal name As String, ByVal text As String) As Node
        Dim newValueNode As Node = document.createElement(name)
        Dim newValueTextNode As Node = document.createTextNode(text)
        newValueNode.appendChild(newValueTextNode)
        Return newValueNode
        End Function
    

        Public Shared Overloads Function createValueNode(ByVal document As Document, ByVal text As String) As Node
        Return ModDomHelper.createTextNode(document, DomData.f_VALUE, text)
        End Function
    

        Public Shared Overloads Function createNameNode(ByVal document As Document, ByVal text As String) As Node
        Return ModDomHelper.createTextNode(document, DomData.f_NAME, text)
        End Function
    

        Public Shared Overloads Function createIndexNode(ByVal document As Document, ByVal index As Integer) As Node
        Return ModDomHelper.createTextNode(document, DomData.f_INDEX, JR.toString(JR.boxInteger(index)))
        End Function
    

        Public Shared Overloads Function createNameValueNodes(ByVal document As Document, ByVal elementName As String, ByVal nameText As String, ByVal valueText As String) As Node
        Dim newNode As Node = document.createElement(elementName)
        newNode.appendChild(ModDomHelper.createNameNode(document, nameText))
        newNode.appendChild(ModDomHelper.createValueNode(document, valueText))
        Return newNode
        End Function
    

        Public Shared Overloads Function createNameValueNodes(ByVal document As Document, ByVal elementNameAndNameText As String, ByVal valueText As String) As Node
        Dim newNode As Node = ModDomHelper.createNameValueNodes(document, elementNameAndNameText, elementNameAndNameText, valueText)
        Return newNode
        End Function
    

        Public Shared Overloads Function createNameValueIndexNodes(ByVal document As Document, ByVal elementNameAndNameText As String, ByVal index As Integer, ByVal valueText As String) As Node
        Dim newNode As Node = ModDomHelper.createNameValueNodes(document, elementNameAndNameText, valueText)
        newNode.appendChild(ModDomHelper.createIndexNode(document, index))
        Return newNode
        End Function
    

        Public Shared Overloads Function createNameValueNodes(ByVal document As Document, ByVal rootNode As String, ByVal hashMap As HashMap) As Node
        Dim node As Node = document.createElement(rootNode)
        Return ModDomHelper.createNameValueNodes(document, node, hashMap)
        End Function
    

        Public Shared Overloads Function createNameValueNodes(ByVal document As Document, ByVal node As Node, ByVal hashMap As HashMap) As Node
        Dim stringUtil As StringUtil = StringUtil.getInstance()
        Dim keySet As [Set] = hashMap.keySet()
        Dim keyArray As Object() = keySet.toArray()
        Dim size As Integer = keyArray.Length
        If True Then
        Dim i As Integer = 0
        Do While i < size
            Dim objectKey As Object = keyArray(i)
            Dim name As String = CType(objectKey, String)
            Dim anyType As Object = CObj(hashMap.[get](objectKey))
            If anyType Is Nothing Then
                Dim value As String = stringUtil.f_EMPTY_STRING
                node.appendChild(ModDomHelper.createNameValueNodes(document, name, value))
            ElseIf TypeOf anyType Is String Then
                Dim value As String = stringUtil.getNonNull(CType(anyType, String))
                node.appendChild(ModDomHelper.createNameValueNodes(document, name, value))
            ElseIf TypeOf anyType Is HashMap Then
                node.appendChild(ModDomHelper.createNameValueNodes(document, name, hashMap))
            Else
                Throw JR.toThrow(New JException("HashMap value is the wrong instance and is: " & JR.str(ClassUtil.viewAll(anyType, CommonSeps.getInstance().f_NEW_LINE))))
            End If
        jcontinue1:
            i += 1
        Loop
        End If
        jbreak1:
        Return node
        End Function
    

        Public Shared Overloads Function createNameValueNodes(ByVal document As Document, ByVal rootNodeName As String, ByVal duplicateNodeName As String, ByVal valueVector As BasicArrayList) As Node
        Dim stringUtil As StringUtil = StringUtil.getInstance()
        Dim node As Node = document.createElement(rootNodeName)
        Dim size As Integer = valueVector.size()
        If True Then
        Dim i As Integer = 0
        Do While i < size
            Dim value As String = stringUtil.getNonNull(CType(valueVector.[get](i), String))
            node.appendChild(ModDomHelper.createNameValueNodes(document, duplicateNodeName, value))
        jcontinue2:
            i += 1
        Loop
        End If
        jbreak2:
        Return node
        End Function
    

        Public Shared Overloads Function createNameValueIndexNodes(ByVal document As Document, ByVal rootNodeName As String, ByVal duplicateNodeName As String, ByVal valueVector As BasicArrayList) As Node
        Dim stringUtil As StringUtil = StringUtil.getInstance()
        Dim node As Node = document.createElement(rootNodeName)
        Dim size As Integer = valueVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim value As String = stringUtil.getNonNull(CType(valueVector.[get](index), String))
            node.appendChild(ModDomHelper.createNameValueIndexNodes(document, duplicateNodeName, index, value))
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Return node
        End Function
    

        Public Shared Overloads Function createNodeWithValueNodes(ByVal document As Document, ByVal rootNode As String, ByVal hashMap As HashMap) As Node
        Dim node As Node = document.createElement(rootNode)
        Return ModDomHelper.createNodeWithValueNodes(document, node, hashMap)
        End Function
    

        Public Shared Overloads Function createNodeWithValueNodes(ByVal document As Document, ByVal node As Node, ByVal hashMap As HashMap) As Node
        Dim stringUtil As StringUtil = StringUtil.getInstance()
        Dim keySet As [Set] = hashMap.keySet()
        Dim keyArray As Object() = keySet.toArray()
        Dim size As Integer = keyArray.Length
        If True Then
        Dim i As Integer = 0
        Do While i < size
            Dim name As String = CType(keyArray(i), String)
            Dim anyType As Object = CObj(hashMap.[get](name))
            Dim value As String = stringUtil.getNonNull(CType(anyType, String))
            node.appendChild(ModDomHelper.createTextNode(document, name, value))
        jcontinue4:
            i += 1
        Loop
        End If
        jbreak4:
        Return node
        End Function
    End Class

End Namespace

