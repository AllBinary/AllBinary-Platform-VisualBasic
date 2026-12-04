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

    Public Class KeyboardActionScriptInput
        Inherits BasicProfileActionScriptInput
        Implements KeyboardActionScriptInputInterface
        Public f_logUtil As LogUtil
        Public f_keyArray As Object()
        Public f_keyboardActionScriptInputJPanel As KeyboardActionScriptInputJPanel
        Public f_press As Boolean
        Public f_release As Boolean
        Public f_delayBetweenKeys As Integer
        Public Const f_NAME As String = "Keyboard"

        Private Sub jfields_KeyboardActionScriptInput()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_keyArray = New Object() {KeySingletonFactory.getInstance(KeyEvent.f_VK_0)}
        End Sub
    

        Public Sub New(ByVal node_ As Node)
            MyBase.New(KeyboardActionScriptInput.f_NAME, node_)
            Me.jfields_KeyboardActionScriptInput()
        
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Dim actionNode As Node = DomSearchHelper.getNode(KeyboardActionScriptInputData.f_NAME, node_.getChildNodes())
        If actionNode IsNot Nothing Then
            Dim nodeList As NodeList = actionNode.getChildNodes()
            Dim vector_ As BasicArrayList = New BasicArrayListD()
            If True Then
            Dim index As Integer = 0
            Do While index < nodeList.getLength()
                Dim childNode As Node = nodeList.item(index)
                If childNode.getNodeName().startsWith(KeyboardActionScriptInputData.f_KEY) Then
                    Dim keyString As String = DomNodeHelper.getTextNodeValue(childNode)
                    vector_.add(JInteger.valueOf(keyString))
                ElseIf childNode.getNodeName().compareTo(KeyboardActionScriptInputData.f_DELAY_BETWEEN_KEYS) = 0 Then
                    Dim time As String = DomNodeHelper.getTextNodeValue(childNode)
                    Me.setDelayBetweenKeys(JInteger.valueOf(time).intValue())
                ElseIf childNode.getNodeName().compareTo(KeyboardActionScriptInputData.f_PRESS) = 0 Then
                    Dim value As String = DomNodeHelper.getTextNodeValue(childNode)
                    Me.setPress(JBoolean.valueOf(value))
                ElseIf childNode.getNodeName().compareTo(KeyboardActionScriptInputData.f_RELEASE) = 0 Then
                    Dim value As String = DomNodeHelper.getTextNodeValue(childNode)
                    Me.setRelease(JBoolean.valueOf(value))
                Else
                    Throw JR.toThrow(New JException("Action Script Input Unknown Node"))
                End If
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            Me.setKeyArray(CType(vector_.toArrayType(New Object((vector_.size()) - 1) {}), Object()))
        Else
            Throw JR.toThrow(New JException("Action Script Input Node Null"))
        End If
        Me.setAllowsChildren(False)
        If (Not (Me.isPress())) AndAlso (Not (Me.isRelease())) Then
            Me.setNormal()
        End If
        Me.f_keyboardActionScriptInputJPanel = New KeyboardActionScriptInputJPanel(Me)
        End Sub
    

        Public Sub New()
            MyBase.New(KeyboardActionScriptInput.f_NAME)
            Me.jfields_KeyboardActionScriptInput()
        
        If (Not (Me.isPress())) AndAlso (Not (Me.isRelease())) Then
            Me.setNormal()
        End If
        Me.setAllowsChildren(False)
        Me.setTime(120)
        Me.f_keyboardActionScriptInputJPanel = New KeyboardActionScriptInputJPanel(Me)
        End Sub
    

        Public Overridable Overloads Function getDelayBetweenKeys() As Integer
        Return Me.f_delayBetweenKeys
        End Function
    

        Public Overridable Overloads Sub setDelayBetweenKeys(ByVal delayBetweenKeys As Integer)
        Me.f_delayBetweenKeys = delayBetweenKeys
        End Sub
    

        Public Overridable Overloads Function isPress() As Boolean
        Return Me.f_press
        End Function
    

        Public Overridable Overloads Sub setPress(ByVal press As Boolean)
        Me.f_press = press
        End Sub
    

        Public Overridable Overloads Function isRelease() As Boolean
        Return Me.f_release
        End Function
    

        Public Overridable Overloads Sub setRelease(ByVal release As Boolean)
        Me.f_release = release
        End Sub
    

        Public Overridable Overloads Function isNormal() As Boolean
        Return Me.isRelease() AndAlso Me.isPress()
        End Function
    

        Public Overridable Overloads Sub setNormal()
        Me.setPress(True)
        Me.setRelease(True)
        End Sub
    

        Public Overridable Overloads Function getKeyArray() As Object()
        Return Me.f_keyArray
        End Function
    

        Public Overridable Overloads Sub setKeyArray(ByVal keyArray As Object())
        If keyArray IsNot Nothing Then
        Me.f_logUtil.putF(JR.str(CommonLabels.getInstance().f_START) & JR.str(keyArray.Length), Me, "setKeyArray")
        End If
        Me.f_keyArray = keyArray
        End Sub
    

        Public Overloads Overrides Sub showDialog()
        Me.f_keyboardActionScriptInputJPanel.getKeyActionJDialog().setVisible(True)
        End Sub
    

        Public Overridable Overloads Function getText() As String
        Return Me.getText(Me.getKeyArray())
        End Function
    

        Public Overridable Overloads Sub setText(ByVal text As String)
        Me.f_logUtil.putF(JR.str(CommonLabels.getInstance().f_START) & JR.str(text), Me, "setText")
        Dim integerArray As Object() = Me.integerArrayValue(text)
        Me.setKeyArray(integerArray)
        End Sub
    

        Public Shared Overloads Function getText(ByVal integerArray As Object()) As String
        Dim index As Integer = 0
        Dim stringBuffer As StringMaker = New StringMaker()
        Do While index < integerArray.Length
            Dim nextInteger As Object = integerArray(index)
            If KeyUtil.isNormallyDisplayed(nextInteger) Then
                stringBuffer.append(KeyEvent.getKeyText(nextInteger))
            Else
                stringBuffer.append("&#" & JR.str(nextInteger) & ";")
            End If
            index += 1
        jcontinue2:
        Loop
        jbreak2:
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overloads Function integerArrayValue(ByVal text As String) As Object()
        Me.f_logUtil.putF(JR.str(CommonLabels.getInstance().f_START) & JR.str(text), Me, "integerArrayValue")
        Dim vector_ As BasicArrayList = New BasicArrayListD()
        Dim index As Integer = 0
        Do While index < JString.length(text)
            Dim aChar As Char = JString.charAt(text, index)
            If aChar = "&"c Then
                If JString.charAt(text, index + 1) = "#"c Then
                    Dim endIndex As Integer = JString.indexOf(text, ";"c, index + 1)
                    If endIndex <> (-1) Then
                        Dim nextCharString As String = JString.substring(text, index + 2, endIndex)
                        Me.f_logUtil.putF(JR.str(CommonLabels.getInstance().f_NEXT) & " Char String: " & JR.str(nextCharString), Me, "integerArrayValue")
                        vector_.add(JInteger.valueOf(JString.substring(nextCharString, index, JString.length(nextCharString))))
                        index = (index + JString.length(nextCharString)) + 3
                        GoTo jcontinue3
                    End If
                End If
            End If
            vector_.add(KeySingletonFactory.getHashtable().[get](JString.valueOf(aChar)))
            index += 1
        jcontinue3:
        Loop
        jbreak3:
        Dim integerArray As Object() = CType(vector_.toArrayType(New Object((vector_.size()) - 1) {}), Object())
        Return integerArray
        End Function
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        If True Then
        Dim index As Integer = 0
        Do While index < Me.getKeyArray().Length
            hashMap.put(JR.str(KeyboardActionScriptInputData.f_KEY) & JR.str(index), JInteger.toString(Me.getKeyArray()(index)))
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        hashMap.put(KeyboardActionScriptInputData.f_DELAY_BETWEEN_KEYS, JInteger.toString(Me.getDelayBetweenKeys()))
        hashMap.put(KeyboardActionScriptInputData.f_PRESS, JBoolean.toString(Me.isPress()))
        hashMap.put(KeyboardActionScriptInputData.f_RELEASE, JBoolean.toString(Me.isRelease()))
        Me.f_logUtil.putF("HashMap: " & JR.str(JR.toString(hashMap)), Me, "toHashMap()")
        Return hashMap
        End Function
    

        Public Overloads Overrides Function toXmlNode(ByVal document_ As Document) As Node
        Dim node_ As Node = MyBase.toXmlNode(document_)
        node_.appendChild(ModDomHelper.createNodeWithValueNodes(document_, KeyboardActionScriptInputData.f_NAME, Me.toHashMap()))
        Return node_
        End Function
    

        Public Overloads Overrides Sub process(ByVal frame As Object)
        KeyboardInputAutomationProcessor.process(Me)
        End Sub
    

        Public Overridable Overloads Sub log()
        Me.f_logUtil.putF(JR.toString(Me), Me, "log")
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(MyBase.ToString())
        stringBuffer.append(" Text: ")
        stringBuffer.append(Me.getText())
        stringBuffer.append(" isPress: ")
        stringBuffer.appendboolean(Me.isPress())
        stringBuffer.append(" isRelease: ")
        stringBuffer.appendboolean(Me.isRelease())
        stringBuffer.append(" Between Key Delay: ")
        stringBuffer.appendint(Me.getDelayBetweenKeys())
        Return JR.toString(stringBuffer)
        End Function

        Private Function jimpl_KeyboardActionScriptInputInterface_getDelayBetweenKeys_1() As Integer Implements KeyboardActionScriptInputInterface.getDelayBetweenKeys
            Return Me.getDelayBetweenKeys()
        End Function

        Private Function jimpl_KeyboardActionScriptInputInterface_getKeyArray_2() As Object() Implements KeyboardActionScriptInputInterface.getKeyArray
            Return Me.getKeyArray()
        End Function

        Private Function jimpl_KeyboardActionScriptInputInterface_isPress_3() As Boolean Implements KeyboardActionScriptInputInterface.isPress
            Return Me.isPress()
        End Function

        Private Function jimpl_KeyboardActionScriptInputInterface_isRelease_4() As Boolean Implements KeyboardActionScriptInputInterface.isRelease
            Return Me.isRelease()
        End Function

        Private Function jimpl_KeyboardActionScriptInputInterface_isNormal_5() As Boolean Implements KeyboardActionScriptInputInterface.isNormal
            Return Me.isNormal()
        End Function

        Private Sub jimpl_KeyboardActionScriptInputInterface_setPress_6(ByVal jp0 As Boolean) Implements KeyboardActionScriptInputInterface.setPress
            Me.setPress(jp0)
        End Sub

        Private Sub jimpl_KeyboardActionScriptInputInterface_setRelease_7(ByVal jp0 As Boolean) Implements KeyboardActionScriptInputInterface.setRelease
            Me.setRelease(jp0)
        End Sub

        Private Sub jimpl_KeyboardActionScriptInputInterface_setNormal_8() Implements KeyboardActionScriptInputInterface.setNormal
            Me.setNormal()
        End Sub

        Private Function jimpl_KeyboardActionScriptInputInterface_getText_9() As String Implements KeyboardActionScriptInputInterface.getText
            Return Me.getText()
        End Function

        Private Sub jimpl_KeyboardActionScriptInputInterface_setText_10(ByVal jp0 As String) Implements KeyboardActionScriptInputInterface.setText
            Me.setText(jp0)
        End Sub

        Private Sub jimpl_KeyboardActionScriptInputInterface_log_11() Implements KeyboardActionScriptInputInterface.log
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

