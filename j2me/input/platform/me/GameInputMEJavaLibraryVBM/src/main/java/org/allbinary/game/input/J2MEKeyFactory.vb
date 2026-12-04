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

    Public Class J2MEKeyFactory
        Public f_gameKeyFactory As GameKeyFactory
        Public Shared f_instance As J2MEKeyFactory

        Shared Sub New()
            J2MEKeyFactory.f_instance = New J2MEKeyFactory()
        End Sub

        Private Sub jfields_J2MEKeyFactory()
            Me.f_gameKeyFactory = GameKeyFactory.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As J2MEKeyFactory
        Return J2MEKeyFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_J2MEKeyFactory()
        End Sub
    

        Public Overridable Overloads Sub init()
        Dim gameKeyArray As GameKey() = New GameKey() {Me.f_gameKeyFactory.f_DOWN, Me.f_gameKeyFactory.f_FIRE, Me.f_gameKeyFactory.f_GAME_A, Me.f_gameKeyFactory.f_GAME_B, Me.f_gameKeyFactory.f_GAME_C, Me.f_gameKeyFactory.f_GAME_D, Me.f_gameKeyFactory.f_KEY_NUM0, Me.f_gameKeyFactory.f_KEY_NUM1, Me.f_gameKeyFactory.f_KEY_NUM2, Me.f_gameKeyFactory.f_KEY_NUM3, Me.f_gameKeyFactory.f_KEY_NUM4, Me.f_gameKeyFactory.f_KEY_NUM5, Me.f_gameKeyFactory.f_KEY_NUM6, Me.f_gameKeyFactory.f_KEY_NUM7, Me.f_gameKeyFactory.f_KEY_NUM8, Me.f_gameKeyFactory.f_KEY_NUM9, Me.f_gameKeyFactory.f_KEY_POUND, Me.f_gameKeyFactory.f_KEY_STAR, Me.f_gameKeyFactory.f_LEFT, Me.f_gameKeyFactory.f_LEVEL_DOWN, Me.f_gameKeyFactory.f_LEVEL_UP, Me.f_gameKeyFactory.f_NONE, Me.f_gameKeyFactory.f_RIGHT, Me.f_gameKeyFactory.f_UP}
        Dim inputFactory_ As InputFactory = InputFactory.getInstance()
        If True Then
        Dim index As Integer = gameKeyArray.Length
        Do While (JR.preDec(index)) >= 0
            inputFactory_.add(gameKeyArray(index).getId(), gameKeyArray(index))
        jcontinue1:
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Function isSubmission(ByVal input_ As Input) As Boolean
        If JR.same(input_, Me.f_gameKeyFactory.f_FIRE) Then
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function isDelete(ByVal input_ As Input) As Boolean
        If JR.same(input_, Me.f_gameKeyFactory.f_GAME_D) Then
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function isBackSpace(ByVal input_ As Input) As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function isUp(ByVal input_ As Input) As Boolean
        If JR.same(input_, Me.f_gameKeyFactory.f_UP) Then
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function isDown(ByVal input_ As Input) As Boolean
        If JR.same(input_, Me.f_gameKeyFactory.f_DOWN) Then
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function isLeft(ByVal input_ As Input) As Boolean
        If JR.same(input_, Me.f_gameKeyFactory.f_LEFT) Then
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function isRight(ByVal input_ As Input) As Boolean
        If JR.same(input_, Me.f_gameKeyFactory.f_RIGHT) Then
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function isEnter(ByVal input_ As Input) As Boolean
        If JR.same(input_, Me.f_gameKeyFactory.f_FIRE) Then
            Return True
        End If
        Return False
        End Function
    End Class

End Namespace

