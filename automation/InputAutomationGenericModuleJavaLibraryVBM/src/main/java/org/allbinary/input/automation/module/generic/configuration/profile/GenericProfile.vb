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

    Public Class GenericProfile
        Public f_logUtil As LogUtil
        Public f_name As String
        Public f_vector As BasicArrayList
        Public f_genericProfileActions As GenericProfileActions

        Private Sub jfields_GenericProfile()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal node_ As Node)
            Me.jfields_GenericProfile()
        Me.setName(DomNodeHelper.getTextNodeValue(node_))
        Me.f_vector = New BasicArrayListD()
        Dim nodeList As NodeList = node_.getChildNodes()
        Me.f_logUtil.putF("Name: " & JR.str(Me.getName()) & " Child Nodes: " & JR.str(nodeList.getLength()), Me, "Contructor")
        If True Then
        Dim index As Integer = 0
        Do While index < nodeList.getLength()
            Dim profileNode As Node = nodeList.item(index)
            If profileNode.getNodeName().compareTo(GenericProfileDataWorkerData.f_NAME) = 0 Then
                Dim genericProfileDataWorkerType_ As GenericProfileDataWorkerType = GenericProfileDataWorkerType.getInstance(profileNode)
                Me.f_logUtil.putF("Adding GenericProfileDataWorkerType: " & JR.str(JR.toString(genericProfileDataWorkerType_)), Me, "Contructor")
                Me.f_vector.add(genericProfileDataWorkerType_)
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Sub New(ByVal name As String)
            Me.jfields_GenericProfile()
        Me.setName(name)
        Me.f_vector = New BasicArrayListD()
        End Sub
    

        Public Overridable Overloads Function getGenericProfileDataWorkerTypeVector() As BasicArrayList
        Return Me.f_vector
        End Function
    

        Public Overridable Overloads Sub add(ByVal genericProfileDataWorkerType_ As GenericProfileDataWorkerType)
        If Not (Me.f_vector.contains(genericProfileDataWorkerType_)) Then
        Me.f_vector.add(genericProfileDataWorkerType_)
        End If
        End Sub
    

        Public Overridable Overloads Sub remove(ByVal genericProfileDataWorkerType_ As GenericProfileDataWorkerType)
        Me.f_vector.remove(genericProfileDataWorkerType_)
        End Sub
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim node_ As Node = ModDomHelper.createTextNode(document_, GenericProfileData.f_NAME, Me.f_name)
        Dim size As Integer = Me.f_vector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim genericProfileDataWorkerType_ As GenericProfileDataWorkerType = CType(Me.f_vector.[get](index), GenericProfileDataWorkerType)
            node_.appendChild(genericProfileDataWorkerType_.toXmlNode(document_))
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return node_
        End Function
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Sub setName(ByVal name As String)
        Me.f_name = name
        End Sub
    

        Public Overridable Overloads Function getGenericProfileActions() As GenericProfileActions
        Return Me.f_genericProfileActions
        End Function
    

        Public Overridable Overloads Sub setGenericProfileActions(ByVal genericProfileActions_ As GenericProfileActions)
        Me.f_genericProfileActions = genericProfileActions_
        End Sub
    End Class

End Namespace

