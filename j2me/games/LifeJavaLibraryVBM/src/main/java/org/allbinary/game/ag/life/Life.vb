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

    Public Class Life
        Implements LifeInterface
        Public f_lives As Short
        Public f_startLives As Short
        Public f_maxlives As Short
        Public Shared f_NO_LIFE As Life

        Shared Sub New()
            Life.f_NO_LIFE = Life.createLife()
        End Sub
    

        Public Shared Overloads Function createLife() As Life
        Try
            Return New Life(CShort(0), CShort(0))
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Throw JR.toThrow(New JRuntimeException())
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Sub New(ByVal lives As Short, ByVal maxlives As Short)
        Me.f_maxlives = maxlives
        If lives > Me.f_maxlives Then
            Throw JR.toThrow(New JException("To Many Lives"))
        End If
        Me.f_lives = lives
        Me.f_startLives = lives
        End Sub
    

        Public Overridable Overloads Function [get]() As Short
        Return Me.f_lives
        End Function
    

        Public Overridable Overloads Sub [set](ByVal lives As Short)
        Me.f_lives = lives
        End Sub
    

        Public Overridable Overloads Sub reset()
        Me.f_lives = Me.f_startLives
        End Sub
    

        Public Overridable Overloads Sub add(ByVal lives As Short)
        If Not (Me.reachedLimit()) Then
            If (CInt(Me.f_lives) + CInt(lives)) <= Me.getMaxlives() Then
                Me.f_lives = CShort((CInt(Me.f_lives) + CInt(lives)))
            Else
                Me.f_lives = Me.getMaxlives()
            End If
        End If
        End Sub
    

        Public Overridable Overloads Function isAlive() As Boolean
        If Me.f_lives <= 0 Then
            Return False
        Else
            Return True
        End If
        End Function
    

        Public Overridable Overloads Function getMaxlives() As Short
        Return Me.f_maxlives
        End Function
    

        Public Overloads Function reachedLimit() As Boolean
        If (Me.f_lives > Me.f_maxlives) OrElse (Me.f_lives < 0) Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Sub deaths(ByVal lives As Short)
        If Not (Me.reachedLimit()) Then
            If (CInt(Me.f_lives) - CInt(lives)) >= 0 Then
                Me.f_lives = CShort((CInt(Me.f_lives) - CInt(lives)))
            Else
                Me.f_lives = 0
            End If
        End If
        End Sub
    

        Public Overridable Overloads Function getStartLives() As Short
        Return Me.f_startLives
        End Function
    

        Public Overridable Overloads Sub setStartLives(ByVal startLives As Short)
        Me.f_startLives = startLives
        End Sub

        Private Function jimpl_LifeInterface_get_1() As Short Implements LifeInterface.[get]
            Return Me.[get]()
        End Function

        Private Sub jimpl_LifeInterface_set_2(ByVal jp0 As Short) Implements LifeInterface.[set]
            Me.[set](jp0)
        End Sub

        Private Sub jimpl_LifeInterface_reset_3() Implements LifeInterface.reset
            Me.reset()
        End Sub

        Private Sub jimpl_LifeInterface_add_4(ByVal jp0 As Short) Implements LifeInterface.add
            Me.add(jp0)
        End Sub

        Private Sub jimpl_LifeInterface_deaths_5(ByVal jp0 As Short) Implements LifeInterface.deaths
            Me.deaths(jp0)
        End Sub

        Private Function jimpl_LifeInterface_getMaxlives_6() As Short Implements LifeInterface.getMaxlives
            Return Me.getMaxlives()
        End Function

        Private Function jimpl_LifeInterface_isAlive_7() As Boolean Implements LifeInterface.isAlive
            Return Me.isAlive()
        End Function
    End Class

End Namespace

