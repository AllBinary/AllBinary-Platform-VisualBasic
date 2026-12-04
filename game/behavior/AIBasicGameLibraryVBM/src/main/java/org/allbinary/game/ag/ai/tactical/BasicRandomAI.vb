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

    Public Class BasicRandomAI
        Inherits BasicAI
        Public f_i_random As Integer
        Public f_inputProbability As InputProbability
        Public f_visitor As Visitor
        Public f_keyArray As Integer()
        Public f_myRandomFactory As MyRandomFactory

        Private Sub jfields_BasicRandomAI()
            Me.f_i_random = 0
            Me.f_keyArray = New Integer() {Canvas.f_UP, Canvas.f_DOWN, Canvas.f_LEFT, Canvas.f_RIGHT, Canvas.f_KEY_NUM1, Canvas.f_KEY_NUM7, Canvas.f_KEY_NUM9}
            Me.f_myRandomFactory = MyRandomFactory.getInstance()
        End Sub
    

        Public Sub New(ByVal ownerLayerInterface As AllBinaryLayer, ByVal gameInput_ As GameInput, ByVal inputProbability_ As InputProbability, ByVal visitor_ As Visitor)
            MyBase.New(ownerLayerInterface, gameInput_)
            Me.jfields_BasicRandomAI()
        
        Me.f_inputProbability = inputProbability_
        Me.f_visitor = visitor_
        End Sub
    

        Public Overloads Overrides Sub processAI(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        If Me.f_inputProbability.getTimeDelayHelper().isTime(GameTickTimeDelayHelperFactory.getInstance().f_startTime) Then
            Me.f_i_random = Me.f_myRandomFactory.getAbsoluteNextInt(Me.f_inputProbability.getMax())
            Dim repeat As Boolean = False
            Dim repeatLikelyhoodIntegerArray As Object() = Me.f_inputProbability.getRepeatLikelyhoodIntegerArray()
            If (Me.getLastKey() <> (-1)) AndAlso (repeatLikelyhoodIntegerArray(Me.getLastKey()).intValue() >= Me.f_i_random) Then
                repeat = True
            End If
            If Not (repeat) Then
                Dim likelyhoodIntegerArray As Object()() = Me.f_inputProbability.getLikelyhoodIntegerArray()
                Me.f_i_random = Me.f_myRandomFactory.getAbsoluteNextInt(Me.f_inputProbability.getMax())
                Dim size As Integer = Me.f_keyArray.Length
                Dim likelyhoodIntegerKeyArray As Object() = Nothing
                If True Then
                Dim index As Integer = 0
                Do While index < size
                    Dim key As Integer = Me.f_keyArray(index)
                    likelyhoodIntegerKeyArray = likelyhoodIntegerArray(key)
                    If (likelyhoodIntegerArray.Length >= key) AndAlso (likelyhoodIntegerKeyArray(0) IsNot Nothing) Then
                        If (Me.f_i_random >= likelyhoodIntegerKeyArray(0).intValue()) AndAlso (Me.f_i_random < likelyhoodIntegerKeyArray(1).intValue()) Then
                            Me.setLastKey(key)
                            GoTo jbreak1
                        End If
                    End If
                jcontinue1:
                    index += 1
                Loop
                End If
                jbreak1:
            End If
            Me.f_visitor.visit(Me)
        End If
        End Sub
    End Class

End Namespace

