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

    Public Class ImageActionScriptOutput
        Inherits BasicProfileActionScriptOutput
        Implements ImageActionScriptOutputInterface
        Public f_logUtil As LogUtil
        Public f_saved As Boolean
        Public f_display As Boolean
        Public f_imageTypes As ImageTypes
        Public f_actionScriptOutputJPanel As ImageActionScriptOutputJPanel
        Public Const f_NAME As String = "Captures"

        Private Sub jfields_ImageActionScriptOutput()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_saved = False
            Me.f_display = False
        End Sub
    

        Public Sub New(ByVal node_ As Node)
            MyBase.New(ImageActionScriptOutput.f_NAME, node_)
            Me.jfields_ImageActionScriptOutput()
        
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Dim actionNode As Node = DomSearchHelper.getNode(ImageActionScriptOutputData.f_NAME, node_.getChildNodes())
        If actionNode IsNot Nothing Then
            Dim nodeList As NodeList = actionNode.getChildNodes()
            If True Then
            Dim index As Integer = 0
            Do While index < nodeList.getLength()
                Dim childNode As Node = nodeList.item(index)
                If childNode.getNodeName().compareTo(ImageActionScriptOutputData.f_SAVE) = 0 Then
                    Dim booleanString As String = DomNodeHelper.getTextNodeValue(childNode)
                    Me.setSaved(JR.booleanValue(JR.boxBoolean(booleanString)))
                ElseIf childNode.getNodeName().compareTo(ImageActionScriptOutputData.f_DISPLAY) = 0 Then
                    Dim booleanString As String = DomNodeHelper.getTextNodeValue(childNode)
                    Me.setSaved(JR.booleanValue(JR.boxBoolean(booleanString)))
                ElseIf childNode.getNodeName().compareTo(ImageActionScriptOutputData.f_TYPES) = 0 Then
                    Me.setImageTypes(New ImageTypes(childNode))
                Else
                    Throw JR.toThrow(New JException("Action Script Output Unknown Node"))
                End If
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
        Else
            Throw JR.toThrow(New JException("Action Script Output Node Null"))
        End If
        Me.setAllowsChildren(False)
        Me.f_actionScriptOutputJPanel = New ImageActionScriptOutputJPanel(Me)
        End Sub
    

        Public Sub New()
            MyBase.New(ImageActionScriptOutput.f_NAME)
            Me.jfields_ImageActionScriptOutput()
        
        Me.setImageTypes(New ImageTypes())
        Me.setAllowsChildren(False)
        Me.f_actionScriptOutputJPanel = New ImageActionScriptOutputJPanel(Me)
        End Sub
    

        Public Overridable Overloads Function getActionScriptOutputJPanel() As ImageActionScriptOutputJPanel
        Return Me.f_actionScriptOutputJPanel
        End Function
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        hashMap.put(ImageActionScriptOutputData.f_DISPLAY, JBoolean.toString(Me.isDisplay()))
        hashMap.put(ImageActionScriptOutputData.f_SAVE, JBoolean.toString(Me.isSaved()))
        Me.f_logUtil.putF("HashMap: " & JR.str(JR.toString(hashMap)), Me, "toHashMap()")
        Return hashMap
        End Function
    

        Public Overloads Overrides Function toXmlNode(ByVal document_ As Document) As Node
        Dim node_ As Node = MyBase.toXmlNode(document_)
        Dim newNode As Node = ModDomHelper.createNodeWithValueNodes(document_, ImageActionScriptOutputData.f_NAME, Me.toHashMap())
        newNode.appendChild(Me.getImageTypes().toXmlNode(document_))
        node_.appendChild(newNode)
        Return node_
        End Function
    

        Public Overloads Overrides Sub process(ByVal frame As Object)
        ImageActionScriptOutputProcessor.process(Me, frame)
        End Sub
    

        Public Overloads Overrides Sub showDialog()
        Me.f_actionScriptOutputJPanel.getCapturedImageActionJDialog().setVisible(True)
        End Sub
    

        Public Overridable Overloads Function isSaved() As Boolean
        Return Me.f_saved
        End Function
    

        Public Overridable Overloads Sub setSaved(ByVal saved As Boolean)
        Me.f_saved = saved
        End Sub
    

        Public Overridable Overloads Function isDisplay() As Boolean
        Return Me.f_display
        End Function
    

        Public Overridable Overloads Sub setDisplay(ByVal display As Boolean)
        Me.f_display = display
        End Sub
    

        Public Overridable Overloads Function future_toString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(" Is Save: ")
        stringBuffer.appendboolean(Me.isSaved())
        stringBuffer.append(" Is Display: ")
        stringBuffer.appendboolean(Me.isDisplay())
        stringBuffer.append(" ")
        stringBuffer.append(JR.toString(Me.getImageTypes()))
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Sub log()
        Me.f_logUtil.putF(Me.future_toString(), Me, "log")
        End Sub
    

        Public Overridable Overloads Function getImageTypes() As ImageTypes
        Return Me.f_imageTypes
        End Function
    

        Public Overridable Overloads Sub setImageTypes(ByVal imageTypes_ As ImageTypes)
        Me.f_imageTypes = imageTypes_
        End Sub

        Private Function jimpl_ImageActionScriptOutputInterface_getImageTypes_1() As ImageTypes Implements ImageActionScriptOutputInterface.getImageTypes
            Return Me.getImageTypes()
        End Function

        Private Sub jimpl_ImageActionScriptOutputInterface_setImageTypes_2(ByVal jp0 As ImageTypes) Implements ImageActionScriptOutputInterface.setImageTypes
            Me.setImageTypes(jp0)
        End Sub

        Private Function jimpl_ImageActionScriptOutputInterface_isSaved_3() As Boolean Implements ImageActionScriptOutputInterface.isSaved
            Return Me.isSaved()
        End Function

        Private Sub jimpl_ImageActionScriptOutputInterface_setSaved_4(ByVal jp0 As Boolean) Implements ImageActionScriptOutputInterface.setSaved
            Me.setSaved(jp0)
        End Sub

        Private Function jimpl_ImageActionScriptOutputInterface_isDisplay_5() As Boolean Implements ImageActionScriptOutputInterface.isDisplay
            Return Me.isDisplay()
        End Function

        Private Sub jimpl_ImageActionScriptOutputInterface_setDisplay_6(ByVal jp0 As Boolean) Implements ImageActionScriptOutputInterface.setDisplay
            Me.setDisplay(jp0)
        End Sub

        Private Sub jimpl_ImageActionScriptOutputInterface_log_7() Implements ImageActionScriptOutputInterface.log
            Me.log()
        End Sub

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

