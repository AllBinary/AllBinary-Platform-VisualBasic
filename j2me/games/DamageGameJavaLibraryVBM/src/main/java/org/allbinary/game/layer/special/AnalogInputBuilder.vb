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

    Public Class AnalogInputBuilder
        Public Shared f_instance As AnalogInputBuilder

        Shared Sub New()
            AnalogInputBuilder.f_instance = New AnalogInputBuilder()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As AnalogInputBuilder
        Return AnalogInputBuilder.f_instance
        End Function
    

        Public Overridable Overloads Sub disable(ByVal inputProcessorArray As GameInputProcessor(), ByVal collidableDestroyableDamageableLayer As CollidableDestroyableDamageableLayer)
        inputProcessorArray(Canvas.f_UP) = New SpecialUpGameInputProcessor(collidableDestroyableDamageableLayer)
        inputProcessorArray(Canvas.f_DOWN) = New SpecialDownGameInputProcessor(collidableDestroyableDamageableLayer)
        inputProcessorArray(Canvas.f_RIGHT) = New SpecialRightGameInputProcessor(collidableDestroyableDamageableLayer)
        inputProcessorArray(Canvas.f_LEFT) = New SpecialLeftGameInputProcessor(collidableDestroyableDamageableLayer)
        inputProcessorArray(Canvas.f_KEY_NUM0) = New Special1GameInputProcessor(collidableDestroyableDamageableLayer)
        inputProcessorArray(Canvas.f_KEY_NUM5) = New Special3GameInputProcessor(collidableDestroyableDamageableLayer)
        End Sub
    

        Public Overridable Overloads Sub enable(ByVal inputProcessorArray As GameInputProcessor(), ByVal collidableDestroyableDamageableLayer As CollidableDestroyableDamageableLayer)
        inputProcessorArray(Canvas.f_UP) = New SpecialAnalogUpGameInputProcessor(collidableDestroyableDamageableLayer)
        inputProcessorArray(Canvas.f_DOWN) = New SpecialAnalogDownGameInputProcessor(collidableDestroyableDamageableLayer)
        inputProcessorArray(Canvas.f_RIGHT) = New SpecialAnalogRightGameInputProcessor(collidableDestroyableDamageableLayer)
        inputProcessorArray(Canvas.f_LEFT) = New SpecialAnalogLeftGameInputProcessor(collidableDestroyableDamageableLayer)
        inputProcessorArray(Canvas.f_KEY_NUM0) = New SpecialAnalogLeftTriggerGameInputProcessor(collidableDestroyableDamageableLayer)
        inputProcessorArray(Canvas.f_KEY_NUM5) = New SpecialAnalogRightTriggerGameInputProcessor(collidableDestroyableDamageableLayer)
        End Sub
    End Class

End Namespace

