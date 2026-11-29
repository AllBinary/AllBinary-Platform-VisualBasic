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

    Public Class UserConfigurationView
        Implements DomNodeInterface
        Public f_userConfigurationInterface As UserConfigurationInterface
    

        Public Sub New(ByVal node As Node)
        Me.f_userConfigurationInterface = CType(New UserConfiguration(), UserConfigurationInterface)
        Dim childNodeList As NodeList = node.getChildNodes()
        Dim emailConfigurationNode As Node = DomSearchHelper.getNode(UserEmailConfigurationData.f_NAME, childNodeList)
        Dim userEmailConfigurationView As UserEmailConfigurationView = New UserEmailConfigurationView(emailConfigurationNode)
        Dim userEmailConfigurationInterface As UserEmailConfigurationInterface = CType(userEmailConfigurationView.getEmailConfigurationInterface(), UserEmailConfigurationInterface)
        Me.f_userConfigurationInterface.setUserEmailConfigurationInterface(userEmailConfigurationInterface)
        Dim timeCreatedNode As Node = DomSearchHelper.getNode(EntryData.getInstance().f_TIMECREATED, childNodeList)
        Dim timeCreatedView As TimeCreatedView = New TimeCreatedView(timeCreatedNode)
        Me.f_userConfigurationInterface.setTimeCreated(timeCreatedView.getTimeCreated())
        Dim timeLastModifiedNode As Node = DomSearchHelper.getNode(EntryData.getInstance().f_LASTMODIFIED, childNodeList)
        Dim timeLastModifiedView As TimeLastModifiedView = New TimeLastModifiedView(timeLastModifiedNode)
        Me.f_userConfigurationInterface.setTimeLastModified(timeLastModifiedView.getTimeLastModified())
        End Sub
    

        Public Sub New(ByVal userConfigurationInterface As UserConfigurationInterface)
        Me.f_userConfigurationInterface = userConfigurationInterface
        End Sub
    

        Public Overridable Overloads Function getUserConfigurationInterface() As UserConfigurationInterface
        Return Me.f_userConfigurationInterface
        End Function
    

        Public Overridable Overloads Function toXmlNode(ByVal document As Document) As Node
        Dim node As Node = document.createElement(UserConfigurationData.f_NAME)
        Dim userEmailConfigurationView As UserEmailConfigurationView = New UserEmailConfigurationView(Me.f_userConfigurationInterface.getUserEmailConfigurationInterface())
        node.appendChild(userEmailConfigurationView.toXmlNode(document))
        Dim timeCreatedView As TimeCreatedView = New TimeCreatedView(Me.f_userConfigurationInterface.getTimeCreated())
        node.appendChild(timeCreatedView.toXmlNode(document))
        Dim timeLastModifiedView As TimeLastModifiedView = New TimeLastModifiedView(Me.f_userConfigurationInterface.getTimeLastModified())
        node.appendChild(timeLastModifiedView.toXmlNode(document))
        Return node
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

