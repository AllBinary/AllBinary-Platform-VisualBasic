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
    

        Public Shared Overloads Function createTextNode(ByVal document_ As Document, ByVal name As String, ByVal text As String) As Node
        Dim newValueNode As Node = document_.createElement(name)
        Dim newValueTextNode As Node = document_.createTextNode(text)
        newValueNode.appendChild(newValueTextNode)
        Return newValueNode
        End Function
    

        Public Shared Overloads Function createValueNode(ByVal document_ As Document, ByVal text As String) As Node
        Return ModDomHelper.createTextNode(document_, DomData.f_VALUE, text)
        End Function
    

        Public Shared Overloads Function createNameNode(ByVal document_ As Document, ByVal text As String) As Node
        Return ModDomHelper.createTextNode(document_, DomData.f_NAME, text)
        End Function
    

        Public Shared Overloads Function createIndexNode(ByVal document_ As Document, ByVal index As Integer) As Node
        Return ModDomHelper.createTextNode(document_, DomData.f_INDEX, JR.toString(JR.boxInteger(index)))
        End Function
    

        Public Shared Overloads Function createNameValueNodes(ByVal document_ As Document, ByVal elementName As String, ByVal nameText As String, ByVal valueText As String) As Node
        Dim newNode As Node = document_.createElement(elementName)
        newNode.appendChild(ModDomHelper.createNameNode(document_, nameText))
        newNode.appendChild(ModDomHelper.createValueNode(document_, valueText))
        Return newNode
        End Function
    

        Public Shared Overloads Function createNameValueNodes(ByVal document_ As Document, ByVal elementNameAndNameText As String, ByVal valueText As String) As Node
        Dim newNode As Node = ModDomHelper.createNameValueNodes(document_, elementNameAndNameText, elementNameAndNameText, valueText)
        Return newNode
        End Function
    

        Public Shared Overloads Function createNameValueIndexNodes(ByVal document_ As Document, ByVal elementNameAndNameText As String, ByVal index As Integer, ByVal valueText As String) As Node
        Dim newNode As Node = ModDomHelper.createNameValueNodes(document_, elementNameAndNameText, valueText)
        newNode.appendChild(ModDomHelper.createIndexNode(document_, index))
        Return newNode
        End Function
    

        Public Shared Overloads Function createNameValueNodes(ByVal document_ As Document, ByVal rootNode As String, ByVal hashMap As HashMap) As Node
        Dim node_ As Node = document_.createElement(rootNode)
        Return ModDomHelper.createNameValueNodes(document_, node_, hashMap)
        End Function
    

        Public Shared Overloads Function createNameValueNodes(ByVal document_ As Document, ByVal node_ As Node, ByVal hashMap As HashMap) As Node
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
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
                Dim value As String = stringUtil_.f_EMPTY_STRING
                node_.appendChild(ModDomHelper.createNameValueNodes(document_, name, value))
            ElseIf TypeOf anyType Is String Then
                Dim value As String = stringUtil_.getNonNull(CType(anyType, String))
                node_.appendChild(ModDomHelper.createNameValueNodes(document_, name, value))
            ElseIf TypeOf anyType Is HashMap Then
                node_.appendChild(ModDomHelper.createNameValueNodes(document_, name, hashMap))
            Else
                Throw JR.toThrow(New JException("HashMap value is the wrong instance and is: " & JR.str(ClassUtil.viewAll(anyType, CommonSeps.getInstance().f_NEW_LINE))))
            End If
        jcontinue1:
            i += 1
        Loop
        End If
        jbreak1:
        Return node_
        End Function
    

        Public Shared Overloads Function createNameValueNodes(ByVal document_ As Document, ByVal rootNodeName As String, ByVal duplicateNodeName As String, ByVal valueVector As BasicArrayList) As Node
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        Dim node_ As Node = document_.createElement(rootNodeName)
        Dim size As Integer = valueVector.size()
        If True Then
        Dim i As Integer = 0
        Do While i < size
            Dim value As String = stringUtil_.getNonNull(CType(valueVector.[get](i), String))
            node_.appendChild(ModDomHelper.createNameValueNodes(document_, duplicateNodeName, value))
        jcontinue2:
            i += 1
        Loop
        End If
        jbreak2:
        Return node_
        End Function
    

        Public Shared Overloads Function createNameValueIndexNodes(ByVal document_ As Document, ByVal rootNodeName As String, ByVal duplicateNodeName As String, ByVal valueVector As BasicArrayList) As Node
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        Dim node_ As Node = document_.createElement(rootNodeName)
        Dim size As Integer = valueVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim value As String = stringUtil_.getNonNull(CType(valueVector.[get](index), String))
            node_.appendChild(ModDomHelper.createNameValueIndexNodes(document_, duplicateNodeName, index, value))
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Return node_
        End Function
    

        Public Shared Overloads Function createNodeWithValueNodes(ByVal document_ As Document, ByVal rootNode As String, ByVal hashMap As HashMap) As Node
        Dim node_ As Node = document_.createElement(rootNode)
        Return ModDomHelper.createNodeWithValueNodes(document_, node_, hashMap)
        End Function
    

        Public Shared Overloads Function createNodeWithValueNodes(ByVal document_ As Document, ByVal node_ As Node, ByVal hashMap As HashMap) As Node
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        Dim keySet As [Set] = hashMap.keySet()
        Dim keyArray As Object() = keySet.toArray()
        Dim size As Integer = keyArray.Length
        If True Then
        Dim i As Integer = 0
        Do While i < size
            Dim name As String = CType(keyArray(i), String)
            Dim anyType As Object = CObj(hashMap.[get](name))
            Dim value As String = stringUtil_.getNonNull(CType(anyType, String))
            node_.appendChild(ModDomHelper.createTextNode(document_, name, value))
        jcontinue4:
            i += 1
        Loop
        End If
        jbreak4:
        Return node_
        End Function
    End Class

End Namespace

