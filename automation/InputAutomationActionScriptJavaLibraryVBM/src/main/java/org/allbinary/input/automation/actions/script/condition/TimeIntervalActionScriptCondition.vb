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

    Public Class TimeIntervalActionScriptCondition
        Inherits BasicProfileActionScriptCondition
        Implements TimeIntervalActionScriptConditionInterface
        Public f_logUtil As LogUtil
        Public f_timeIntervalActionScriptConditionJPanel As TimeIntervalActionScriptConditionJPanel
        Public f_timeHelper As TimeDelayHelper
        Public Const f_NAME As String = "Time Interval"

        Private Sub jfields_TimeIntervalActionScriptCondition()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal node_ As Node)
            MyBase.New(TimeIntervalActionScriptCondition.f_NAME, node_)
            Me.jfields_TimeIntervalActionScriptCondition()
        
        Dim actionNode As Node = DomSearchHelper.getNode(TimeIntervalActionScriptConditionData.f_NAME, node_.getChildNodes())
        If actionNode IsNot Nothing Then
            Dim nodeList As NodeList = actionNode.getChildNodes()
            If True Then
            Dim index As Integer = 0
            Do While index < nodeList.getLength()
                Dim childNode As Node = nodeList.item(index)
                If childNode.getNodeName().compareTo(TimeIntervalActionScriptConditionData.f_TIME) = 0 Then
                    Dim interval As String = DomNodeHelper.getTextNodeValue(childNode)
                    Me.setTimeDelayHelper(New TimeDelayHelper(JInteger.valueOf(interval)))
                Else
                    Throw JR.toThrow(New JException("Time Interval Action Script Condition Unknown Node"))
                End If
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
        Else
            Throw JR.toThrow(New JException("Time Interval Action Script Condition Node Null"))
        End If
        Me.init()
        End Sub
    

        Public Sub New()
            MyBase.New(TimeIntervalActionScriptCondition.f_NAME)
            Me.jfields_TimeIntervalActionScriptCondition()
        
        Me.setTimeDelayHelper(New TimeDelayHelper(0))
        Me.init()
        End Sub
    

        Public Overloads Sub init()
        Me.f_timeIntervalActionScriptConditionJPanel = New TimeIntervalActionScriptConditionJPanel(Me)
        End Sub
    

        Public Overloads Overrides Sub showDialog()
        Me.f_timeIntervalActionScriptConditionJPanel.getTimeIntervalActionJDialog().setVisible(True)
        End Sub
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        hashMap.put(TimeIntervalActionScriptConditionData.f_TIME, JInteger.toString(Me.f_timeHelper.f_delay))
        Me.f_logUtil.putF("HashMap: " & JR.str(JR.toString(hashMap)), Me, "toHashMap()")
        Return hashMap
        End Function
    

        Public Overloads Overrides Function toXmlNode(ByVal document_ As Document) As Node
        Dim node_ As Node = MyBase.toXmlNode(document_)
        node_.appendChild(ModDomHelper.createNodeWithValueNodes(document_, TimeIntervalActionScriptConditionData.f_NAME, Me.toHashMap()))
        Return node_
        End Function
    

        Public Overridable Overloads Sub log()
        Me.f_logUtil.putF("Time Interval: " & JR.str(Me.f_timeHelper.f_delay), Me, "log")
        End Sub
    

        Public Overridable Overloads Function getTimeDelayHelper() As TimeDelayHelper
        Return Me.f_timeHelper
        End Function
    

        Public Overridable Overloads Sub setTimeDelayHelper(ByVal timeHelper As TimeDelayHelper)
        Me.f_timeHelper = timeHelper
        End Sub
    

        Public Overloads Overrides Function shouldProcess(ByVal frame As Object) As Boolean
        Dim timeHelper As TimeDelayHelper = Me.getTimeDelayHelper()
        If timeHelper.isTimeTNT() Then
            timeHelper.setStartTimeTNT()
            Return MyBase.shouldProcess(frame)
        End If
        Return False
        End Function

        Private Function jimpl_TimeIntervalActionScriptConditionInterface_getTimeDelayHelper_1() As TimeDelayHelper Implements TimeIntervalActionScriptConditionInterface.getTimeDelayHelper
            Return Me.getTimeDelayHelper()
        End Function

        Private Sub jimpl_TimeIntervalActionScriptConditionInterface_log_2() Implements TimeIntervalActionScriptConditionInterface.log
            Me.log()
        End Sub
    End Class

End Namespace

