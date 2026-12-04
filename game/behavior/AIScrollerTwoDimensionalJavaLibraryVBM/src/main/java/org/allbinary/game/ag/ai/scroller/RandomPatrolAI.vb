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

    Public Class RandomPatrolAI
        Inherits BasePatrolAI
        Public f_changedDirection As Boolean

        Private Sub jfields_RandomPatrolAI()
            Me.f_changedDirection = True
        End Sub
    

        Public Sub New(ByVal hashtable_ As ABHashtable, ByVal ownerLayerInterface As AllBinaryLayer, ByVal gameInput_ As GameInput)
            MyBase.New(hashtable_, ownerLayerInterface, gameInput_)
            Me.jfields_RandomPatrolAI()
        
        Me.updateRandomDistance()
        End Sub
    

        Public Overloads Sub updateRandomDistance()
        Me.f_currentDistance = MyRandomFactory.getInstance().getAbsoluteNextInt(Me.f_maxDistance.intValue())
        End Sub
    

        Public Overloads Overrides Sub processAI(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        MyBase.update()
        MyBase.processKeyAI(Me.f_keyDirection)
        If Me.f_changedDirection Then
            MyBase.processKeyAI(Canvas.f_KEY_NUM1)
            Me.updateRandomDistance()
            Me.f_changedDirection = False
        End If
        End Sub
    

        Public Overloads Overrides Sub nextDirection()
        MyBase.nextDirection()
        Me.f_changedDirection = True
        End Sub
    End Class

End Namespace

