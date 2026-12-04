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

    Public Class GenericProfileAction
        Implements DomNodeInterface
        Public f_logUtil As LogUtil
        Public f_name As String
        Public f_genericProfileActionScript As GenericProfileActionScript
        Public f_genericProfileActionJPanel As GenericProfileActionJPanel

        Private Sub jfields_GenericProfileAction()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal genericProfileActionJPanel_ As GenericProfileActionJPanel, ByVal node_ As Node)
            Me.jfields_GenericProfileAction()
        Dim actionNameNode As Node = DomSearchHelper.getNode(GenericProfileActionData.f_NAME, node_.getChildNodes())
        If actionNameNode IsNot Nothing Then
            Me.f_name = DomNodeHelper.getTextNodeValue(actionNameNode)
        Else
            Throw JR.toThrow(New JException("Profile Action Name Node Null"))
        End If
        Me.setGenericProfileActionScript(New GenericProfileActionScript(Me.f_genericProfileActionJPanel, node_))
        End Sub
    

        Public Sub New(ByVal name As String)
            Me.jfields_GenericProfileAction()
        Me.f_name = name
        Me.setGenericProfileActionScript(New GenericProfileActionScript(Me.f_genericProfileActionJPanel))
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Sub setName(ByVal name As String)
        Me.f_name = name
        End Sub
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        hashMap.put(GenericProfileActionData.f_NAME, Me.f_name)
        Me.f_logUtil.putF("HashMap: " & JR.str(JR.toString(hashMap)), Me, "toHashMap()")
        Return hashMap
        End Function
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim node_ As Node = ModDomHelper.createNodeWithValueNodes(document_, GenericProfileActionData.f_NAME, Me.toHashMap())
        node_.appendChild(Me.getGenericProfileActionScript().toXmlNode(document_))
        Return node_
        End Function
    

        Public Overridable Overloads Function getGenericProfileActionScript() As GenericProfileActionScript
        Return Me.f_genericProfileActionScript
        End Function
    

        Public Overridable Overloads Sub setGenericProfileActionScript(ByVal genericProfileActionScript_ As GenericProfileActionScript)
        Me.f_genericProfileActionScript = genericProfileActionScript_
        End Sub

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

