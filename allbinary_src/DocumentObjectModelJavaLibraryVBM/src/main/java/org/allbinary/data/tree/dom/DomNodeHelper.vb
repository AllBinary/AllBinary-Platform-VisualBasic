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

    Public Class DomNodeHelper
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getFirstChildElement(ByVal parentNode As Node) As Node
        Dim node As Node = parentNode.getFirstChild()
        If (node IsNot Nothing) AndAlso (node.getNodeType() <> Node.f_ELEMENT_NODE) Then
            Dim nodeList As NodeList = parentNode.getChildNodes()
            If True Then
            Dim index As Integer = 0
            Do While index < nodeList.getLength()
                node = nodeList.item(index)
                If node.getNodeType() = 1 Then
                    GoTo jbreak1
                End If
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
        End If
        Return node
        End Function
    

        Public Shared Overloads Function getTextNodeValue(ByVal node As Node) As String
        Dim nodeTextNode As Node = node.getFirstChild()
        If nodeTextNode IsNot Nothing Then
            Return nodeTextNode.getNodeValue()
        Else
            Return StringUtil.getInstance().f_EMPTY_STRING
        End If
        End Function
    

        Public Shared Overloads Function getTextNodeValue(ByVal nodeName As String, ByVal nodeList As NodeList) As String
        Dim node As Node = DomSearchHelper.getNode(nodeName, nodeList)
        Return DomNodeHelper.getTextNodeValue(node)
        End Function
    

        Public Shared Overloads Function getTextNodesValue(ByVal node As Node) As String
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim nodeList As NodeList = node.getChildNodes()
        If True Then
        Dim index As Integer = 0
        Do While index < nodeList.getLength()
            Dim nodeTextNode As Node = nodeList.item(index)
            If nodeTextNode.getNodeType() = Node.f_TEXT_NODE Then
                If nodeTextNode IsNot Nothing Then
                    stringBuffer.append(nodeTextNode.getNodeValue())
                End If
            End If
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

