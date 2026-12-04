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

    Public Class MultiKeyPressesAI
        Inherits KeyPressesAI
        Public f_toggleTimeHelper As TimeDelayHelper
        Public f_gameTickTimeDelayHelper As GameTickTimeDelayHelper

        Private Sub jfields_MultiKeyPressesAI()
            Me.f_toggleTimeHelper = New TimeDelayHelper(600)
            Me.f_gameTickTimeDelayHelper = GameTickTimeDelayHelperFactory.getInstance()
        End Sub
    

        Public Sub New(ByVal hashtable_ As ABHashtable, ByVal ownerLayerInterface As AllBinaryLayer, ByVal gameInput_ As GameInput)
            MyBase.New(hashtable_, ownerLayerInterface, gameInput_)
            Me.jfields_MultiKeyPressesAI()
        
        Me.update()
        End Sub
    

        Public Overloads Overrides Sub processAI(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        End Sub
    

        Public Overloads Sub update()
        Dim gameInput_ As GameInput = Me.getGameInput()
        Dim keys As Object() = Me.f_keys
        Dim size As Integer = keys.Length
        If Me.isOn() Then
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim key As Integer = keys(index).intValue()
                If key <> (-1) Then
                    gameInput_.add(Me.f_gameKeyEventFactory.getInstanceForKey(Me, key))
                End If
            jcontinue2:
                index += 1
            Loop
            End If
            jbreak2:
        Else
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim key As Integer = keys(index).intValue()
                If key <> (-1) Then
                    gameInput_.addForRemoval(Me.f_gameKeyEventFactory.getInstanceForKey(Me, key))
                End If
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
        End If
        End Sub
    

        Public Overloads Overrides Sub toggle()
        If Me.f_toggleTimeHelper.isTime(Me.f_gameTickTimeDelayHelper.f_startTime) Then
            MyBase.toggle()
            Me.update()
        End If
        End Sub
    

        Public Overloads Overrides Sub disable()
        If Me.f_toggleTimeHelper.isTime(Me.f_gameTickTimeDelayHelper.f_startTime) Then
            MyBase.disable()
            Me.update()
        End If
        End Sub
    

        Public Overloads Overrides Sub enable()
        If Me.f_toggleTimeHelper.isTime(Me.f_gameTickTimeDelayHelper.f_startTime) Then
            MyBase.enable()
            Me.update()
        End If
        End Sub
    End Class

End Namespace

