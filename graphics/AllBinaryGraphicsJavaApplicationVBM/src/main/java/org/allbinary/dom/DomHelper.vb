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

    Public Class DomHelper
        Public f_logUtil As LogUtil
        Public Shared f_instance As DomHelper

        Shared Sub New()
            DomHelper.f_instance = New DomHelper()
        End Sub

        Private Sub jfields_DomHelper()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As DomHelper
        Return DomHelper.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_DomHelper()
        End Sub
    

        Public Overridable Overloads Function createDocument() As Document
        Try
            Dim factory As DocumentBuilderFactory = DocumentBuilderFactory.newInstance()
            Dim builder As DocumentBuilder = factory.newDocumentBuilder()
            Dim document_ As Document = builder.newDocument()
            Return document_
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function createDocument(ByVal xmlFile As File) As Document
        Try
            Dim factory As DocumentBuilderFactory = DocumentBuilderFactory.newInstance()
            Dim builder As DocumentBuilder = factory.newDocumentBuilder()
            Dim document_ As Document = builder.parse(xmlFile)
            Return document_
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function toString(ByVal document_ As Document) As String
        Try
            Dim domSource As DOMSource = New DOMSource(document_)
            Dim byteArrayOutputStream_ As ByteArrayOutputStream = New ByteArrayOutputStream()
            Dim streamResult As StreamResult = New StreamResult(byteArrayOutputStream_)
            Dim copyTransformerFactory As TransformerFactory = TransformerFactory.newInstance()
            Dim copyTransformer As Transformer = copyTransformerFactory.newTransformer()
            copyTransformer.transform(domSource, streamResult)
            Return JR.toString(byteArrayOutputStream_)
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Sub save(ByVal file_ As File, ByVal document_ As Document)
        Try
            Dim copyTransformerFactory As TransformerFactory = TransformerFactory.newInstance()
            Dim copyTransformer As Transformer = copyTransformerFactory.newTransformer()
            Dim domSource As DOMSource = New DOMSource(document_)
            file_.createNewFile()
            Dim streamResult As StreamResult = New StreamResult(file_)
            copyTransformer.transform(domSource, streamResult)
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function getChildNodeList(ByVal nodeName As String, ByVal nodeList As NodeList) As NodeList
        Dim numberOfNodes As Integer = nodeList.getLength()
        If True Then
        Dim index As Integer = 0
        Do While index < numberOfNodes
            Dim node_ As Node = nodeList.item(index)
            If node_.getNodeName().compareTo(nodeName) = 0 Then
                Return node_.getChildNodes()
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Throw JR.toThrow(New JException(JR.str(nodeName) & " Node Not Found"))
        End Function
    

        Public Overridable Overloads Function getChildrenWithoutTextNodes(ByVal nodeName As String, ByVal nodeList As NodeList) As BasicArrayList
        Dim list As BasicArrayList = New BasicArrayListD()
        Dim childNodeList As NodeList = Me.getChildNodeList(nodeName, nodeList)
        Dim numberOfChildren As Integer = childNodeList.getLength()
        If True Then
        Dim index As Integer = 0
        Do While index < numberOfChildren
            Dim node_ As Node = childNodeList.item(index)
            If Not JR.same(node_.getNodeType(), Node.f_TEXT_NODE) Then
                list.add(node_)
            End If
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return list
        End Function
    

        Public Overridable Overloads Function getWithoutTextNodes(ByVal nodeList As NodeList) As BasicArrayList
        Dim list As BasicArrayList = New BasicArrayListD()
        Dim numberOfChildren As Integer = nodeList.getLength()
        If True Then
        Dim index As Integer = 0
        Do While index < numberOfChildren
            Dim node_ As Node = nodeList.item(index)
            If Not JR.same(node_.getNodeType(), Node.f_TEXT_NODE) Then
                list.add(node_)
            End If
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Return list
        End Function
    

        Public Overridable Overloads Function searchNodeList(ByVal nodeName As String, ByVal nodeList As NodeList) As Node
        Dim numberOfNodes As Integer = nodeList.getLength()
        If True Then
        Dim index As Integer = 0
        Do While index < numberOfNodes
            Dim node_ As Node = nodeList.item(index)
            Me.f_logUtil.putF("NodeName: " & JR.str(node_.getNodeName()), Me, "searchNodeList")
            If node_.getNodeName().compareTo(nodeName) = 0 Then
                Return node_
            End If
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        Throw JR.toThrow(New JException(JR.str(nodeName) & " Node Not Found in search"))
        End Function
    

        Public Overridable Overloads Function searchNodeList(ByVal nodeName As String, ByVal nodeList As BasicArrayList) As Node
        Dim numberOfNodes As Integer = nodeList.size()
        If True Then
        Dim index As Integer = 0
        Do While index < numberOfNodes
            Dim node_ As Node = CType(nodeList.[get](index), Node)
            Me.f_logUtil.putF("NodeName: " & JR.str(node_.getNodeName()), Me, "searchNodeList")
            If node_.getNodeName().compareTo(nodeName) = 0 Then
                Return node_
            End If
        jcontinue5:
            index += 1
        Loop
        End If
        jbreak5:
        Throw JR.toThrow(New JException(JR.str(nodeName) & " Node Not Found in search"))
        End Function
    End Class

End Namespace

