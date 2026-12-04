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

    Public Class DomSearchHelper
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getNodeNoThrow(ByVal nodeName As String, ByVal nodeList As NodeList) As Node
        Dim numberOfNodes As Integer = nodeList.getLength()
        If True Then
        Dim index As Integer = 0
        Do While index < numberOfNodes
            Dim node_ As Node = nodeList.item(index)
            If node_.getNodeName().compareTo(nodeName) = 0 Then
                Return node_
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return Nothing
        End Function
    

        Public Shared Overloads Function getNode(ByVal nodeName As String, ByVal nodeList As NodeList) As Node
        Dim node_ As Node = DomSearchHelper.getNodeNoThrow(nodeName, nodeList)
        If node_ IsNot Nothing Then
            Return node_
        Else
            Throw JR.toThrow(New JException(JR.str(nodeName) & " Node Not Found in search"))
        End If
        End Function
    

        Public Shared Overloads Function getChildNodeList(ByVal nodeName As String, ByVal nodeList As NodeList) As NodeList
        Dim node_ As Node = DomSearchHelper.getNode(nodeName, nodeList)
        Return node_.getChildNodes()
        End Function
    

        Public Shared Overloads Function getAllNodes(ByVal nodeName As String, ByVal nodeList As NodeList) As BasicArrayList
        Dim vector_ As BasicArrayList = DomSearchHelper.getAllNodesNoThrow(nodeName, nodeList)
        If vector_ Is Nothing Then
            Throw JR.toThrow(New JException(JR.str(nodeName) & " Node Not Found in search"))
        Else
            Return vector_
        End If
        End Function
    

        Public Shared Overloads Function getAllNodesNoThrow(ByVal nodeName As String, ByVal nodeList As NodeList) As BasicArrayList
        Dim nodeVector As BasicArrayList = New BasicArrayListD()
        Dim numberOfNodes As Integer = nodeList.getLength()
        If True Then
        Dim index As Integer = 0
        Do While index < numberOfNodes
            Dim node_ As Node = nodeList.item(index)
            If node_.getNodeName().compareTo(nodeName) = 0 Then
                nodeVector.add(node_)
            End If
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return nodeVector
        End Function
    End Class

End Namespace

