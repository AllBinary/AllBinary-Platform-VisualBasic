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

    Public Class GenericProfileActionScriptJPanel
        Inherits JPanel
        Implements JTreeInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_defaultMutableTreeNode As DefaultMutableTreeNode
        Public f_genericProfileActionScript As GenericProfileActionScript
        Public f_actionScriptJTree As JTree
        Public f_jScrollPane1 As JScrollPane

        Private Sub jfields_GenericProfileActionScriptJPanel()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_defaultMutableTreeNode = New DefaultMutableTreeNode("Root")
        End Sub
    

        Public Sub New()
            Me.jfields_GenericProfileActionScriptJPanel()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Me.initComponents()
        End Sub
    

        Public Overridable Overloads Sub updateJTree()
        Dim defaultTreeModel As DefaultTreeModel = New DefaultTreeModel(Me.getGenericProfileActionScript())
        Me.getActionScriptJTree().setModel(defaultTreeModel)
        Me.repaint()
        Me.f_logUtil.putF("Updated UI", Me, "updateJTree")
        End Sub
    

        Public Overridable Overloads Function getGenericProfileActionScript() As GenericProfileActionScript
        Return Me.f_genericProfileActionScript
        End Function
    

        Public Overridable Overloads Sub setGenericProfileActionScript(ByVal genericProfileActionScript_ As GenericProfileActionScript)
        Me.f_genericProfileActionScript = genericProfileActionScript_
        End Sub
    

        Public Overridable Overloads Function getActionScriptJTree() As JTree
        Return Me.f_actionScriptJTree
        End Function
    

        Public Overridable Overloads Sub setActionScriptJTree(ByVal actionScriptJTree As JTree)
        Me.f_actionScriptJTree = actionScriptJTree
        End Sub
    

        Public Overloads Sub initComponents()
        Me.f_jScrollPane1 = New JScrollPane()
        Me.f_actionScriptJTree = New JTree()
        Me.setLayout(New GridLayout(1, 0))
        Me.f_actionScriptJTree.setPreferredSize(New Dimension(500, 500))
        Me.f_actionScriptJTree.addMouseListener(New GenericProfileActionScriptJPanel_jAnon1(Me))
        Me.f_jScrollPane1.setViewportView(Me.f_actionScriptJTree)
        Me.add(Me.f_jScrollPane1)
        End Sub
    

        Public Overloads Sub actionScriptJTreeMouseReleased(ByVal evt As MouseEvent)
        Dim button As Integer = evt.getButton()
        If button = MouseEvent.f_BUTTON3 Then
            Dim treePath As TreePath = Me.getActionScriptJTree().getSelectionPath()
            If treePath IsNot Nothing Then
                Dim anyType As Object = treePath.getLastPathComponent()
                If TypeOf anyType Is CustomTreeNodeInterface Then
                    Dim customTreeNodeInterface_ As CustomTreeNodeInterface = CType(anyType, CustomTreeNodeInterface)
                    Dim jPopupMenu As JPopupMenu = customTreeNodeInterface_.getJPopupMenu()
                    jPopupMenu.show(CType(evt.getSource(), JComponent), evt.getX(), evt.getY())
                End If
            End If
        End If
        End Sub
    

        Public Overloads Sub actionScriptJTreeMouseClicked(ByVal evt As MouseEvent)
        End Sub

        Private Sub jimpl_JTreeInterface_updateJTree_1() Implements JTreeInterface.updateJTree
            Me.updateJTree()
        End Sub

        Private Function jimpl_JTreeInterface_getActionScriptJTree_2() As JTree Implements JTreeInterface.getActionScriptJTree
            Return Me.getActionScriptJTree()
        End Function
    End Class

    Public Class GenericProfileActionScriptJPanel_jAnon1
        Inherits MouseAdapter
        Public jouter As GenericProfileActionScriptJPanel

        Public Sub New(ByVal jouter As GenericProfileActionScriptJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub mouseClicked(ByVal evt As MouseEvent)
                Me.jouter.actionScriptJTreeMouseClicked(evt)
        End Sub

        Public Overloads Sub mouseReleased(ByVal evt As MouseEvent)
                Me.jouter.actionScriptJTreeMouseReleased(evt)
        End Sub
    End Class

End Namespace

