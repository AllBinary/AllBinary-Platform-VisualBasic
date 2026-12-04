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

    Public Class AndroidGameStatistics
        Inherits BaseGameStatistics
        Public f_view As BaseViewWrapper
        Public f_totalOnDraws As Long
        Public f_ANDROID_STRING_ARRAY As String()
        Public f_TOTAL_ONDRAWS As String
        Public f_ONDRAWS_RATE As String

        Private Sub jfields_AndroidGameStatistics()
            Me.f_view = BaseViewWrapper.f_NULL_VIEW_WRAPPER
            Me.f_ANDROID_STRING_ARRAY = New String((14) - 1) {}
            Me.f_TOTAL_ONDRAWS = " Total onDraws: "
            Me.f_ONDRAWS_RATE = " onDraws(/10) Sec: "
        End Sub
    

        Public Sub New()
            Me.jfields_AndroidGameStatistics()
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        If True Then
        Dim index As Integer = 0
        Do While index < Me.f_ANDROID_STRING_ARRAY.Length
            Me.f_ANDROID_STRING_ARRAY(index) = stringUtil_.f_EMPTY_STRING
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub initView(ByVal view As View)
        MyBase.init()
        Me.f_view = New ViewWrapper(view)
        Me.f_totalOnDraws = 0
        End Sub
    

        Public Overloads Overrides Sub process()
        Me.f_view.postInvalidate()
        End Sub
    

        Public Overridable Overloads Sub nextOnDraw()
        Me.f_totalOnDraws += 1L
        End Sub
    

        Public Overloads Overrides Function toStringArray() As String()
        Dim stringArray As String() = MyBase.toStringArray()
        If True Then
        Dim index As Integer = 0
        Do While index < stringArray.Length
            Me.f_ANDROID_STRING_ARRAY(index) = stringArray(index)
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Dim totalTime As Long = Me.getTimeDelayHelper().getElapsed(Me.f_gameTickTimeDelayHelper.f_startTime)
        totalTime = (totalTime \ 10000)
        Me.f_ANDROID_STRING_ARRAY(10) = Me.f_TOTAL_ONDRAWS
        Me.f_ANDROID_STRING_ARRAY(11) = JLong.toString(Me.f_totalOnDraws)
        Me.f_ANDROID_STRING_ARRAY(12) = Me.f_ONDRAWS_RATE
        Me.f_ANDROID_STRING_ARRAY(13) = JLong.toString(Me.f_totalOnDraws \ totalTime)
        Return Me.f_ANDROID_STRING_ARRAY
        End Function
    

        Public Overrides Function ToString() As String
        Dim totalTime As Long = Me.getTimeDelayHelper().getElapsed(Me.f_gameTickTimeDelayHelper.f_startTime)
        totalTime = (totalTime \ 1000)
        If totalTime > 0 Then
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append(MyBase.toStringAt(totalTime))
            If Me.f_totalOnDraws > 0 Then
                stringBuffer.append(Me.f_TOTAL_ONDRAWS)
                stringBuffer.append(JLong.toString(Me.f_totalOnDraws))
                stringBuffer.append(Me.f_ONDRAWS_RATE)
                Dim drawsOverTime As String = JLong.toString(Me.f_totalOnDraws \ totalTime)
                stringBuffer.append(drawsOverTime)
            End If
            Return JR.toString(stringBuffer)
        Else
            Return Me.f_NOT
        End If
        End Function
    End Class

End Namespace

