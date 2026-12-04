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

    Public Class SmallIntegerSingletonFactory
        Public f_NEGATIVE_MAX As Integer
        Public f_POSITIVE_MAX As Integer
        Public f_INTEGER_ARRAY As Object()
        Public f_STRING_ARRAY As String()
        Public f_MIN As Integer
        Public f_lastMin As Integer
        Public f_lastNegativeMin As Integer
        Public Shared f_instance As SmallIntegerSingletonFactory

        Shared Sub New()
            SmallIntegerSingletonFactory.f_instance = New SmallIntegerSingletonFactory()
        End Sub

        Private Sub jfields_SmallIntegerSingletonFactory()
            Me.f_NEGATIVE_MAX = 500
            Me.f_POSITIVE_MAX = &H2D1
            Me.f_INTEGER_ARRAY = New Object((Me.f_NEGATIVE_MAX + Me.f_POSITIVE_MAX) - 1) {}
            Me.f_STRING_ARRAY = New String((Me.f_NEGATIVE_MAX + Me.f_POSITIVE_MAX) - 1) {}
            Me.f_MIN = 0
            Me.f_lastMin = 0
            Me.f_lastNegativeMin = 0
        End Sub
    

        Public Shared Overloads Function getInstance() As SmallIntegerSingletonFactory
        Return SmallIntegerSingletonFactory.f_instance
        End Function
    

        Public Overridable Overloads Function getMin() As Integer
        Dim minAllowed As Integer = Me.getMinAllowed()
        If Me.f_MIN <= minAllowed Then
            If J2MEUtil.isJ2ME() Then
            ElseIf AndroidUtil.isAndroid() Then
                Dim logUtil_ As LogUtil = LogUtil.getInstance()
                logUtil_.putF(JR.toString(New StringMaker().append("Android InputFactory was initialized before GameMidlet: ").appendint(Me.f_MIN)), Me, "getMin")
                Me.initWithRange(&H291, 6)
            Else
                Dim logUtil_ As LogUtil = LogUtil.getInstance()
                logUtil_.putF(JR.toString(New StringMaker().append("InputFactory was initialized before GameMidlet or KeyFactoryInitializer - Currently this is occurs on JS build by TouchMotionGestureFactory constructor: ").appendint(Me.f_MIN)), Me, "getMin")
                Me.initWithRange(&H2D0, 6)
            End If
        End If
        If Me.f_MIN <= minAllowed Then
            Dim logUtil_ As LogUtil = LogUtil.getInstance()
            logUtil_.put("This means you loaded the InputFactory before determining the platform input size requirements.", Me, "getMin", New JException())
        End If
        Return Me.f_MIN
        End Function
    

        Public Overloads Function getMinAllowed() As Integer
        If J2MEUtil.isJ2ME() Then
            Return 0
        Else
            If AndroidUtil.isAndroid() Then
                Return &H101
            Else
                Return 23
            End If
        End If
        End Function
    

        Public Overridable Overloads Sub initWithRange(ByVal value As Integer, ByVal negativeValue As Integer)
        If True Then
        Dim index As Integer = value - 1
        Do While index >= Me.f_lastMin
            Me.f_INTEGER_ARRAY(index + Me.f_NEGATIVE_MAX) = JR.boxInteger(index)
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        If True Then
        Dim index As Integer = negativeValue - 1
        Do While index >= Me.f_lastNegativeMin
            Me.f_INTEGER_ARRAY(index) = JR.boxInteger(-(index))
        jcontinue2:
            index -= 1
        Loop
        End If
        jbreak2:
        If Me.f_lastMin < value Then
            Me.f_lastMin = value
            Me.f_MIN = value
        End If
        If Me.f_lastNegativeMin < negativeValue Then
            Me.f_lastNegativeMin = negativeValue
        End If
        End Sub
    

        Public Overridable Overloads Sub init()
        If (Me.f_lastMin < Me.f_POSITIVE_MAX) OrElse (Me.f_lastNegativeMin < Me.f_NEGATIVE_MAX) Then
            If True Then
            Dim index As Integer = Me.f_POSITIVE_MAX - 1
            Do While index >= Me.f_lastMin
                Me.f_INTEGER_ARRAY(index + Me.f_NEGATIVE_MAX) = JR.boxInteger(index)
            jcontinue3:
                index -= 1
            Loop
            End If
            jbreak3:
            If True Then
            Dim index As Integer = Me.f_NEGATIVE_MAX - 1
            Do While index >= Me.f_lastNegativeMin
                Me.f_INTEGER_ARRAY(index) = JR.boxInteger(-(index))
            jcontinue4:
                index -= 1
            Loop
            End If
            jbreak4:
            Me.f_lastMin = Me.f_POSITIVE_MAX
            Me.f_MIN = Me.f_lastMin
            Me.f_lastNegativeMin = Me.f_NEGATIVE_MAX
        End If
        End Sub
    

        Public Sub New()
            Me.jfields_SmallIntegerSingletonFactory()
        Me.initWithRange(23, 0)
        End Sub
    

        Public Overridable Overloads Function getAt(ByVal index As Integer) As Object
        Return Me.f_INTEGER_ARRAY(index + Me.f_NEGATIVE_MAX)
        End Function
    

        Public Overridable Overloads Function getAtNoThrow(ByVal index As Integer) As Object
        If (index + Me.f_NEGATIVE_MAX) > (Me.f_INTEGER_ARRAY.Length - 1) Then
            Return Me.f_INTEGER_ARRAY((-1) + Me.f_NEGATIVE_MAX)
        End If
        Return Me.f_INTEGER_ARRAY(index + Me.f_NEGATIVE_MAX)
        End Function
    

        Public Overridable Overloads Function createInstance(ByVal index As Integer) As Object
        Dim integer_ As Object = Me.getAt(index)
        If integer_ Is Nothing Then
            integer_ = JR.boxInteger(index)
        End If
        Return integer_
        End Function
    

        Public Overridable Overloads Function getString(ByVal index As Integer) As String
        Dim i As Integer = index + Me.f_NEGATIVE_MAX
        If Me.f_STRING_ARRAY(i) Is Nothing Then
            Me.f_STRING_ARRAY(i) = JR.toString(Me.f_INTEGER_ARRAY(i))
        End If
        Return Me.f_STRING_ARRAY(i)
        End Function
    End Class

End Namespace

