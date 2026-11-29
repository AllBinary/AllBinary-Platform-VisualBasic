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

    Public Class EmailServerConfigurationView
        Implements DomNodeInterface
        Public f_emailServerConfigurationInterface As EmailServerConfigurationInterface
    

        Public Sub New(ByVal node As Node)
        Dim childNodeList As NodeList = node.getChildNodes()
        Dim server As String = DomNodeHelper.getTextNodeValue(EmailServerConfigurationData.f_SERVER, childNodeList)
        Dim accountName As String = DomNodeHelper.getTextNodeValue(EmailServerConfigurationData.f_ACCOUNT, childNodeList)
        Dim password As String = DomNodeHelper.getTextNodeValue(EmailServerConfigurationData.f_PASSWORD, childNodeList)
        Me.f_emailServerConfigurationInterface = CType(New EmailServerConfiguration(accountName, password, server), EmailServerConfigurationInterface)
        End Sub
    

        Public Sub New(ByVal emailServerConfigurationInterface As EmailServerConfigurationInterface)
        Me.f_emailServerConfigurationInterface = emailServerConfigurationInterface
        End Sub
    

        Public Overridable Overloads Function getEmailConfigurationInterface() As EmailServerConfigurationInterface
        Return Me.f_emailServerConfigurationInterface
        End Function
    

        Public Overridable Overloads Function toXmlNode(ByVal document As Document) As Node
        Dim emailConfigurationMapping As EmailServerConfigurationMapping = New EmailServerConfigurationMapping(Me.f_emailServerConfigurationInterface)
        Dim hashMap As HashMap = emailConfigurationMapping.toHashMap()
        Dim node As Node = ModDomHelper.createNodeWithValueNodes(document, EmailServerConfigurationData.f_NAME, hashMap)
        Return node
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

