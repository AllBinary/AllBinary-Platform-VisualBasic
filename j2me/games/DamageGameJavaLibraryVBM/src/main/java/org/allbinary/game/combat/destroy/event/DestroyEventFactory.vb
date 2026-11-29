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

    Public Class DestroyEventFactory
        Implements AllBinaryEventObjectFactoryInterface
        Public f_combatGameCanvas As AllBinaryGameCanvas
    

        Public Sub New(ByVal combatGameCanvas As AllBinaryGameCanvas)
        Me.f_combatGameCanvas = combatGameCanvas
        End Sub
    

        Public Overridable Overloads Function getInstance() As AllBinaryEventObject
        Return New DestroyedEvent(Me.f_combatGameCanvas)
        End Function

        Private Function jimpl_AllBinaryEventObjectFactoryInterface_getInstance_1() As AllBinaryEventObject Implements AllBinaryEventObjectFactoryInterface.getInstance
            Return Me.getInstance()
        End Function
    End Class

End Namespace

