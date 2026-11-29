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

    Public Class UserEmailConfigurationView
        Implements DomNodeInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_userEmailConfigurationInterface As UserEmailConfigurationInterface

        Private Sub jfields_UserEmailConfigurationView()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal node As Node)
            Me.jfields_UserEmailConfigurationView()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_CONSTRUCTOR, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        Me.f_userEmailConfigurationInterface = CType(New UserEmailConfiguration(), UserEmailConfigurationInterface)
        Dim childNodeList As NodeList = node.getChildNodes()
        Dim userEmailEventsConfigurationNode As Node = DomSearchHelper.getNodeNoThrow(UserEmailEventsConfigurationData.f_NAME, childNodeList)
        Dim userEmailEventsConfigurationView As UserEmailEventsConfigurationView = New UserEmailEventsConfigurationView(userEmailEventsConfigurationNode)
        Me.f_userEmailConfigurationInterface.setUserEmailEventsConfigurationInterface(userEmailEventsConfigurationView.getUserEmailEventsConfigurationInterface())
        End Sub
    

        Public Sub New(ByVal userEmailConfigurationInterface As UserEmailConfigurationInterface)
            Me.jfields_UserEmailConfigurationView()
        Me.f_userEmailConfigurationInterface = userEmailConfigurationInterface
        End Sub
    

        Public Overridable Overloads Function getEmailConfigurationInterface() As UserEmailConfigurationInterface
        Return Me.f_userEmailConfigurationInterface
        End Function
    

        Public Overridable Overloads Function toXmlNode(ByVal document As Document) As Node
        Dim emailConfigurationMapping As UserEmailConfigurationMapping = New UserEmailConfigurationMapping(Me.f_userEmailConfigurationInterface)
        Dim hashMap As HashMap = emailConfigurationMapping.toHashMap()
        Dim node As Node = ModDomHelper.createNameValueNodes(document, UserEmailConfigurationData.f_NAME, hashMap)
        Dim userEmailConfigurationInterface As UserEmailConfigurationInterface = Me.getEmailConfigurationInterface()
        Dim userEmailEventsConfigurationInterface As UserEmailEventsConfigurationInterface = userEmailConfigurationInterface.getUserEmailEventsConfigurationInterface()
        Dim userEmailEventsConfigurationView As UserEmailEventsConfigurationView = New UserEmailEventsConfigurationView(userEmailEventsConfigurationInterface)
        node.appendChild(userEmailEventsConfigurationView.toXmlNode(document))
        Return node
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

