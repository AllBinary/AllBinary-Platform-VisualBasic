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

    Public Class SmallLongFactory
        Public f_NEGATIVE_MAX As Integer
        Public f_POSITIVE_MAX As Integer
        Public f_INTEGER_ARRAY As Object()
        Public f_STRING_ARRAY As String()
        Public f_MIN As Integer
        Public f_lastMin As Integer
        Public f_lastNegativeMin As Integer
        Public Shared f_instance As SmallLongFactory

        Shared Sub New()
            SmallLongFactory.f_instance = New SmallLongFactory()
        End Sub

        Private Sub jfields_SmallLongFactory()
            Me.f_NEGATIVE_MAX = 500
            Me.f_POSITIVE_MAX = &H2D1
            Me.f_INTEGER_ARRAY = New Object((Me.f_NEGATIVE_MAX + Me.f_POSITIVE_MAX) - 1) {}
            Me.f_STRING_ARRAY = New String((Me.f_NEGATIVE_MAX + Me.f_POSITIVE_MAX) - 1) {}
            Me.f_MIN = 0
            Me.f_lastMin = 0
            Me.f_lastNegativeMin = 0
        End Sub
    

        Public Shared Overloads Function getInstance() As SmallLongFactory
        Return SmallLongFactory.f_instance
        End Function
    

        Public Overridable Overloads Sub initWithRange(ByVal value As Integer, ByVal negativeValue As Integer)
        If True Then
        Dim index As Integer = value - 1
        Do While index >= Me.f_lastMin
            Me.f_INTEGER_ARRAY(index + Me.f_NEGATIVE_MAX) = JR.boxLong(index)
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        If True Then
        Dim index As Integer = negativeValue - 1
        Do While index >= Me.f_lastNegativeMin
            Me.f_INTEGER_ARRAY(index) = JR.boxLong(-(index))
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
        If Me.f_INTEGER_ARRAY(0) Is Nothing Then
            If (Me.f_lastMin < Me.f_POSITIVE_MAX) OrElse (Me.f_lastNegativeMin < Me.f_NEGATIVE_MAX) Then
                If True Then
                Dim index As Integer = Me.f_POSITIVE_MAX - 1
                Do While index >= Me.f_lastMin
                    Me.f_INTEGER_ARRAY(index + Me.f_NEGATIVE_MAX) = JR.boxLong(index)
                jcontinue3:
                    index -= 1
                Loop
                End If
                jbreak3:
                If True Then
                Dim index As Integer = Me.f_NEGATIVE_MAX - 1
                Do While index >= Me.f_lastNegativeMin
                    Me.f_INTEGER_ARRAY(index) = JR.boxLong(-(index))
                jcontinue4:
                    index -= 1
                Loop
                End If
                jbreak4:
                Me.f_lastMin = Me.f_POSITIVE_MAX
                Me.f_lastNegativeMin = Me.f_NEGATIVE_MAX
            End If
        End If
        End Sub
    

        Public Sub New()
            Me.jfields_SmallLongFactory()
        End Sub
    

        Public Overridable Overloads Function getInstanceNoThrow(ByVal index As Long) As Object
        If (index + Me.f_NEGATIVE_MAX) > (Me.f_INTEGER_ARRAY.Length - 1) Then
            Return Me.f_INTEGER_ARRAY((-1) + Me.f_NEGATIVE_MAX)
        End If
        Return Me.f_INTEGER_ARRAY((CInt(index)) + Me.f_NEGATIVE_MAX)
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

