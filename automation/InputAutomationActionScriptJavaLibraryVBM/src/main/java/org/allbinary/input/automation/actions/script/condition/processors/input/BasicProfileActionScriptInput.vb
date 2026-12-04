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

    Public Class BasicProfileActionScriptInput
        Inherits BasicProfileActionScriptProcessor
        Implements ProfileActionScriptInputInterface
        Public f_logUtil As LogUtil
        Public f_inputRobotInterface As InputRobotInterface
        Public f_time As Integer

        Private Sub jfields_BasicProfileActionScriptInput()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal label As String, ByVal node_ As Node)
            MyBase.New(label, node_)
            Me.jfields_BasicProfileActionScriptInput()
        
        Me.f_logUtil.putF(JR.str(Me.f_commonStrings.f_START) & JR.str(label), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Dim actionNode As Node = DomSearchHelper.getNode(GenericProfileActionScriptInputData.f_TYPE, node_.getChildNodes())
        Dim inputTypeString As String = DomNodeHelper.getTextNodeValue(actionNode)
        Dim timeNode As Node = DomSearchHelper.getNodeNoThrow(GenericProfileActionScriptInputData.f_DELAY, node_.getChildNodes())
        If timeNode IsNot Nothing Then
            Dim delayString As String = DomNodeHelper.getTextNodeValue(timeNode)
            Me.setTime(JInteger.valueOf(delayString).intValue())
        Else
            Me.setTime(0)
        End If
        Me.setInputRobotInterface(InputRobotFactory.getInstance().[get](inputTypeString))
        End Sub
    

        Public Sub New(ByVal label As String)
            MyBase.New(label)
            Me.jfields_BasicProfileActionScriptInput()
        
        Me.f_logUtil.putF(JR.str(Me.f_commonStrings.f_START) & JR.str(label), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Dim inputRobotFactory_ As InputRobotFactory = InputRobotFactory.getInstance()
        Dim hashtable_ As ABHashtable = CType(inputRobotFactory_.[get](), ABHashtable)
        Dim [set] As [Set] = hashtable_.keySet()
        Dim iterator_ As Iterator = [set].iterator()
        Me.setInputRobotInterface(inputRobotFactory_.[get](CType(iterator_.[next](), String)))
        Me.setTime(0)
        End Sub
    

        Public Overridable Overloads Function getTime() As Integer
        Return Me.f_time
        End Function
    

        Public Overridable Overloads Sub setTime(ByVal time As Integer)
        Me.f_time = time
        End Sub
    

        Public Overridable Overloads Function BasicProfileActionScriptInput_toHashMap() As HashMap
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        hashMap.put(GenericProfileActionScriptInputData.f_TYPE, Me.getInputRobotInterface().getName())
        hashMap.put(GenericProfileActionScriptInputData.f_DELAY, JInteger.toString(Me.getTime()))
        Me.f_logUtil.putF("HashMap: " & JR.str(JR.toString(hashMap)), Me, "toHashMap()")
        Return hashMap
        End Function
    

        Public Overloads Overrides Function toXmlNode(ByVal document_ As Document) As Node
        Dim node_ As Node = ModDomHelper.createNodeWithValueNodes(document_, GenericProfileActionScriptInputData.f_NAME, Me.BasicProfileActionScriptInput_toHashMap())
        Return node_
        End Function
    

        Public Overridable Overloads Sub setInputRobotInterface(ByVal inputRobotInterface_ As InputRobotInterface)
        Me.f_inputRobotInterface = inputRobotInterface_
        End Sub
    

        Public Overridable Overloads Function getInputRobotInterface() As InputRobotInterface
        Return Me.f_inputRobotInterface
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(MyBase.ToString())
        stringBuffer.append(" Input Type: ")
        If Me.getInputRobotInterface() IsNot Nothing Then
            stringBuffer.append(Me.getInputRobotInterface().getName())
        Else
            stringBuffer.append(StringUtil.getInstance().f_NULL_STRING)
        End If
        stringBuffer.append(" Time: ")
        stringBuffer.appendlong(Me.getTime())
        Return JR.toString(stringBuffer)
        End Function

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

