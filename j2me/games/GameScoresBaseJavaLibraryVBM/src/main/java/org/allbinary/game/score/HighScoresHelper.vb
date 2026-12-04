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

    Public Class HighScoresHelper
        Inherits HighScoresHelperBase
        Public f_circularIndexUtil As CircularIndexUtil
        Public f_lastIndex As Integer

        Public Sub New()
            Me.jfields_HighScoresHelper()
        End Sub

        Private Sub jfields_HighScoresHelper()
            Me.f_circularIndexUtil = CircularIndexUtil.createInstanceAt(0, 0)
            Me.f_lastIndex = -1
        End Sub
    

        Public Overloads Overrides Sub setHighScoresArray(ByVal highScoresArrayP As HighScores())
        MyBase.setHighScoresArray(highScoresArrayP)
        Me.f_circularIndexUtil.setSize(Me.f_highScoresArrayP.Length)
        End Sub
    

        Public Overloads Overrides Function getNextHighScores() As HighScores
        Dim highScores_ As HighScores = Me.f_highScoresArrayP(Me.f_circularIndexUtil.getIndex())
        Dim index As Integer = 0
        Do While ((highScores_.getTotal() < 1) OrElse (Me.f_lastIndex = Me.f_circularIndexUtil.getIndex())) AndAlso (index < Me.f_highScoresArrayP.Length)
            Me.f_circularIndexUtil.[next]()
            highScores_ = Me.f_highScoresArrayP(Me.f_circularIndexUtil.getIndex())
            index += 1
        jcontinue1:
        Loop
        jbreak1:
        Me.f_lastIndex = Me.f_circularIndexUtil.getIndex()
        Return highScores_
        End Function
    

        Public Overloads Overrides Function isAnyHighScores() As Boolean
        If Me.f_highScoresArrayP.Length < 1 Then
            Return False
        End If
        Dim anyScores As Boolean = False
        Dim highScores_ As HighScores = Nothing
        If True Then
        Dim index As Integer = Me.f_highScoresArrayP.Length - 1
        Do While index >= 0
            highScores_ = Me.f_highScoresArrayP(index)
            If highScores_.getTotal() > 0 Then
                anyScores = True
            End If
        jcontinue2:
            index -= 1
        Loop
        End If
        jbreak2:
        Return anyScores
        End Function
    End Class

End Namespace

