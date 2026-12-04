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

    Public Class FtpConfigurationView
        Implements DomNodeInterface
        Public f_ftpConfigurationInterface As FtpConfigurationInterface
    

        Public Sub New(ByVal node_ As Node)
        Me.setFtpConfigurationInterface(CType(New FtpConfiguration(), FtpConfigurationInterface))
        Dim chileNodeList As NodeList = node_.getChildNodes()
        Dim server As String = DomNodeHelper.getTextNodeValue(FtpConfigurationData.f_SERVER, chileNodeList)
        Me.getFtpConfigurationInterface().setServer(server)
        Dim userName As String = DomNodeHelper.getTextNodeValue(FtpConfigurationData.f_USERNAME, chileNodeList)
        Me.getFtpConfigurationInterface().setUserName(userName)
        Dim password As String = DomNodeHelper.getTextNodeValue(FtpConfigurationData.f_PASSWORD, chileNodeList)
        Me.getFtpConfigurationInterface().setPassword(password)
        Dim path As String = DomNodeHelper.getTextNodeValue(FtpConfigurationData.f_PATH, chileNodeList)
        Me.getFtpConfigurationInterface().setPath(path)
        End Sub
    

        Public Sub New(ByVal ftpConfigurationInterface_ As FtpConfigurationInterface)
        Me.setFtpConfigurationInterface(ftpConfigurationInterface_)
        End Sub
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim ftpConfigurationMapping_ As FtpConfigurationMapping = New FtpConfigurationMapping(Me.getFtpConfigurationInterface())
        Dim hashMap As HashMap = ftpConfigurationMapping_.toHashMap()
        Dim node_ As Node = ModDomHelper.createNameValueNodes(document_, FtpConfigurationData.f_NAME, hashMap)
        Return node_
        End Function
    

        Public Overridable Overloads Function getFtpConfigurationInterface() As FtpConfigurationInterface
        Return Me.f_ftpConfigurationInterface
        End Function
    

        Public Overridable Overloads Sub setFtpConfigurationInterface(ByVal ftpConfigurationInterface_ As FtpConfigurationInterface)
        Me.f_ftpConfigurationInterface = ftpConfigurationInterface_
        End Sub

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

