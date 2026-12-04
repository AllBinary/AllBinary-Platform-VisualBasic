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

    Public Class MouseActionScriptInput
        Inherits BasicProfileActionScriptInput
        Implements MouseActionScriptInputInterface
        Public f_logUtil As LogUtil
        Public f_point As Point
        Public f_buttons As Integer
        Public f_mouseActionScriptInputJPanel As MouseActionScriptInputJPanel
        Public Const f_NAME As String = "Mouse"

        Private Sub jfields_MouseActionScriptInput()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal node_ As Node)
            MyBase.New(MouseActionScriptInput.f_NAME, node_)
            Me.jfields_MouseActionScriptInput()
        
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Me.f_point = New Point()
        Dim actionNode As Node = DomSearchHelper.getNode(MouseActionScriptInputData.f_NAME, node_.getChildNodes())
        If actionNode IsNot Nothing Then
            Dim nodeList As NodeList = actionNode.getChildNodes()
            If True Then
            Dim index As Integer = 0
            Do While index < nodeList.getLength()
                Dim childNode As Node = nodeList.item(index)
                If childNode.getNodeName().compareTo(MouseActionScriptInputData.f_BUTTONS) = 0 Then
                    Dim buttons As String = DomNodeHelper.getTextNodeValue(childNode)
                    Me.setButtonClicks(JInteger.valueOf(buttons).intValue())
                ElseIf childNode.getNodeName().compareTo(MouseActionScriptInputData.f_MOVE) = 0 Then
                    Dim mouseXNode As Node = DomSearchHelper.getNode(MouseActionScriptInputData.f_MOVE_X, childNode.getChildNodes())
                    Dim mouseXString As String = DomNodeHelper.getTextNodeValue(mouseXNode)
                    Dim mouseXInteger As Object = JInteger.valueOf(mouseXString)
                    Dim mouseYNode As Node = DomSearchHelper.getNode(MouseActionScriptInputData.f_MOVE_Y, childNode.getChildNodes())
                    Dim mouseYString As String = DomNodeHelper.getTextNodeValue(mouseYNode)
                    Dim mouseYInteger As Object = JInteger.valueOf(mouseYString)
                    Dim newPoint As Point = New Point(JR.intValue(mouseXInteger), JR.intValue(mouseYInteger))
                    Me.setPoint(newPoint)
                Else
                    Throw JR.toThrow(New JException("Action Script Input Unknown Node"))
                End If
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
        Else
            Throw JR.toThrow(New JException("Action Script Input Node Null"))
        End If
        Me.setAllowsChildren(False)
        Me.f_mouseActionScriptInputJPanel = New MouseActionScriptInputJPanel(Me)
        End Sub
    

        Public Sub New()
            MyBase.New(MouseActionScriptInput.f_NAME)
            Me.jfields_MouseActionScriptInput()
        
        Me.f_point = New Point()
        Me.setAllowsChildren(False)
        Me.f_mouseActionScriptInputJPanel = New MouseActionScriptInputJPanel(Me)
        End Sub
    

        Public Overridable Overloads Sub setPoint(ByVal point_ As Point)
        Me.f_point = point_
        End Sub
    

        Public Overridable Overloads Function getPoint() As Point
        Return Me.f_point
        End Function
    

        Public Overridable Overloads Function getButtonClicks() As Integer
        Return Me.f_buttons
        End Function
    

        Public Overridable Overloads Sub setButtonClicks(ByVal buttons As Integer)
        Me.f_buttons = buttons
        End Sub
    

        Public Overloads Overrides Sub showDialog()
        Me.f_mouseActionScriptInputJPanel.getMouseActionJDialog().setVisible(True)
        End Sub
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        hashMap.put(MouseActionScriptInputData.f_BUTTONS, JInteger.toString(Me.getButtonClicks()))
        Me.f_logUtil.putF("HashMap: " & JR.str(JR.toString(hashMap)), Me, "toHashMap()")
        Return hashMap
        End Function
    

        Public Overloads Overrides Function toXmlNode(ByVal document_ As Document) As Node
        Dim node_ As Node = MyBase.toXmlNode(document_)
        Dim mouseNode As Node = ModDomHelper.createNodeWithValueNodes(document_, MouseActionScriptInputData.f_NAME, Me.toHashMap())
        node_.appendChild(mouseNode)
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        hashMap.put(MouseActionScriptInputData.f_MOVE_X, JInteger.toString(Me.getPoint().f_x))
        hashMap.put(MouseActionScriptInputData.f_MOVE_Y, JInteger.toString(Me.getPoint().f_y))
        mouseNode.appendChild(ModDomHelper.createNodeWithValueNodes(document_, MouseActionScriptInputData.f_MOVE, hashMap))
        Return node_
        End Function
    

        Public Overloads Overrides Sub process(ByVal frame As Object)
        MouseInputAutomationProcessor.process(Me)
        End Sub
    

        Public Overridable Overloads Sub log()
        Dim buttonStringBuffer As StringMaker = New StringMaker()
        buttonStringBuffer.append("1: ")
        Dim booleanFactory_ As BooleanFactory = BooleanFactory.getInstance()
        If (Me.getButtonClicks() And InputEvent.f_BUTTON1_MASK) <> 0 Then
            buttonStringBuffer.append(booleanFactory_.f_TRUE_STRING)
        Else
            buttonStringBuffer.append(booleanFactory_.f_FALSE_STRING)
        End If
        buttonStringBuffer.append(" 2: ")
        If (Me.getButtonClicks() And InputEvent.f_BUTTON2_MASK) <> 0 Then
            buttonStringBuffer.append(booleanFactory_.f_TRUE_STRING)
        Else
            buttonStringBuffer.append(booleanFactory_.f_FALSE_STRING)
        End If
        buttonStringBuffer.append(" 3: ")
        If (Me.getButtonClicks() And InputEvent.f_BUTTON3_MASK) <> 0 Then
            buttonStringBuffer.append(booleanFactory_.f_TRUE_STRING)
        Else
            buttonStringBuffer.append(booleanFactory_.f_FALSE_STRING)
        End If
        Me.f_logUtil.putF("Input Type: " & JR.str(Me.getInputRobotInterface().getName()) & " Point: " & JR.str(Me.getPoint()) & " Buttons Clicked: " & JR.str(JR.toString(buttonStringBuffer)), Me, "log")
        End Sub

        Private Sub jimpl_MouseActionScriptInputInterface_setPoint_1(ByVal jp0 As Point) Implements MouseActionScriptInputInterface.setPoint
            Me.setPoint(jp0)
        End Sub

        Private Function jimpl_MouseActionScriptInputInterface_getPoint_2() As Point Implements MouseActionScriptInputInterface.getPoint
            Return Me.getPoint()
        End Function

        Private Function jimpl_MouseActionScriptInputInterface_getButtonClicks_3() As Integer Implements MouseActionScriptInputInterface.getButtonClicks
            Return Me.getButtonClicks()
        End Function

        Private Sub jimpl_MouseActionScriptInputInterface_setButtonClicks_4(ByVal jp0 As Integer) Implements MouseActionScriptInputInterface.setButtonClicks
            Me.setButtonClicks(jp0)
        End Sub

        Private Sub jimpl_MouseActionScriptInputInterface_log_5() Implements MouseActionScriptInputInterface.log
            Me.log()
        End Sub

        Private Sub jimpl_ProfileActionScriptInputInterface_setInputRobotInterface_1(ByVal jp0 As InputRobotInterface) Implements ProfileActionScriptInputInterface.setInputRobotInterface
            Me.setInputRobotInterface(jp0)
        End Sub

        Private Function jimpl_ProfileActionScriptInputInterface_getInputRobotInterface_2() As InputRobotInterface Implements ProfileActionScriptInputInterface.getInputRobotInterface
            Return Me.getInputRobotInterface()
        End Function

        Private Function jimpl_ProfileActionScriptInputInterface_getTime_3() As Integer Implements ProfileActionScriptInputInterface.getTime
            Return Me.getTime()
        End Function

        Private Sub jimpl_ProfileActionScriptInputInterface_setTime_4(ByVal jp0 As Integer) Implements ProfileActionScriptInputInterface.setTime
            Me.setTime(jp0)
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

