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

    Public Class ContextConfigurationView
        Implements DomNodeInterface
        Public f_contextConfigurationInterface As ContextConfigurationInterface
    

        Public Sub New(ByVal node_ As Node)
        Dim childNodeList As NodeList = node_.getChildNodes()
        Me.f_contextConfigurationInterface = New ContextConfiguration()
        Dim emailConfigurationNode As Node = DomSearchHelper.getNode(EmailServerConfigurationData.f_NAME, childNodeList)
        Dim emailServerConfigurationView_ As EmailServerConfigurationView = New EmailServerConfigurationView(emailConfigurationNode)
        Me.f_contextConfigurationInterface.setEmailServerConfigurationInterface(CType(emailServerConfigurationView_.getEmailConfigurationInterface(), EmailServerConfigurationInterface))
        End Sub
    

        Public Sub New(ByVal contextConfigurationInterface_ As ContextConfigurationInterface)
        Me.f_contextConfigurationInterface = contextConfigurationInterface_
        End Sub
    

        Public Overridable Overloads Function getContextConfigurationInterface() As ContextConfigurationInterface
        Return Me.f_contextConfigurationInterface
        End Function
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim node_ As Node = document_.createElement(ContextConfigurationData.getInstance().f_NAME)
        Dim emailServerConfigurationView_ As EmailServerConfigurationView = New EmailServerConfigurationView(Me.getContextConfigurationInterface().getEmailServerConfigurationInterface())
        node_.appendChild(emailServerConfigurationView_.toXmlNode(document_))
        Return node_
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

