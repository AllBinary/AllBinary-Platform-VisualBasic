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

    Public Class SpinnerAI
        Inherits BasicAI
        Public f_isEven As Boolean
        Public f_direction As Integer()
    

        Public Sub New(ByVal direction As Integer(), ByVal ownerLayerInterface As AllBinaryLayer, ByVal gameInput_ As GameInput)
            MyBase.New(ownerLayerInterface, gameInput_)
        
        Me.f_direction = direction
        End Sub
    

        Public Overloads Overrides Sub processAI(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        If Me.f_isEven Then
            MyBase.processKeyAI(Me.f_direction(0))
            Me.f_isEven = False
        Else
            MyBase.processKeyAI(Canvas.f_KEY_NUM1)
            Me.f_isEven = True
        End If
        End Sub
    End Class

End Namespace

