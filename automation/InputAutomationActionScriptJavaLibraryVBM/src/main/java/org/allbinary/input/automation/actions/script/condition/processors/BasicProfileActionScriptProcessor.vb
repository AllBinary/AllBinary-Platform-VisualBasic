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

    Public Class BasicProfileActionScriptProcessor
        Inherits ProfileActionScriptItem
        Implements ProfileActionScriptProcessorInterface
    

        Public Sub New(ByVal label As String, ByVal node_ As Node)
            MyBase.New(label, node_)
        
        End Sub
    

        Public Sub New(ByVal label As String)
            MyBase.New(label)
        
        End Sub
    

        Public Overloads Overrides Sub actionPerformed(ByVal actionEvent As ActionEvent)
        MyBase.actionPerformed(actionEvent)
        If actionEvent.getActionCommand().compareTo(ProfileActionScriptItem.f_DELETE) = 0 Then
            If TypeOf Me.getParent() Is ProfileActionScriptConditionInterface Then
                Dim profileActionScriptConditionInterface_ As ProfileActionScriptConditionInterface = CType(Me.getParent(), ProfileActionScriptConditionInterface)
                profileActionScriptConditionInterface_.removeProcessor(CType(Me, ProfileActionScriptProcessorInterface))
                JTreeInterfaceFactory.getInstance().getJTreeInterface().updateJTree()
            End If
        End If
        End Sub
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim node_ As Node = document_.createElement(GenericProfileActionScriptProcessorData.f_NAME)
        Return node_
        End Function

        Private Function jimpl_CustomTreeNodeInterface_getJPopupMenu_1() As JPopupMenu Implements CustomTreeNodeInterface.getJPopupMenu
            Return Me.getJPopupMenu()
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function

        Private Sub jimpl_ProfileActionScriptItemInterface_process_1(ByVal jp0 As Object) Implements ProfileActionScriptItemInterface.process
            Me.process(jp0)
        End Sub
    End Class

End Namespace

