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

    Public Class TimedFireAI
        Inherits BasicAI
        Public f_maxFireDelayTimeHelper As TimeDelayHelper
        Public f_delay As Integer
        Public Shared f_TIME As Object

        Shared Sub New()
            TimedFireAI.f_TIME = SmallIntegerSingletonFactory.getInstance().getAt(1)
        End Sub

        Private Sub jfields_TimedFireAI()
            Me.f_maxFireDelayTimeHelper = New TimeDelayHelper(0)
        End Sub
    

        Public Sub New(ByVal delay As Integer, ByVal ownerLayerInterface As AllBinaryLayer, ByVal gameInput_ As GameInput)
            MyBase.New(ownerLayerInterface, gameInput_)
            Me.jfields_TimedFireAI()
        
        Me.f_delay = delay
        End Sub
    

        Public Overloads Overrides Sub processAI(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        Dim timeFiredInterface_ As TimeFiredInterface = CType(Me.getOwnerLayerInterface(), TimeFiredInterface)
        If Me.f_maxFireDelayTimeHelper.isTime(GameTickTimeDelayHelperFactory.getInstance().f_startTime) AndAlso ((timeFiredInterface_.getLastFireTime() + Me.f_maxFireDelayTimeHelper.f_delay) < Me.f_maxFireDelayTimeHelper.getStartTime()) Then
            MyBase.processKeyAI(Canvas.f_KEY_NUM1)
            Me.f_maxFireDelayTimeHelper.f_delay = Me.f_delay
        End If
        End Sub
    End Class

End Namespace

