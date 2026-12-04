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

    Public Class NullTickable
        Implements TickableInterface
        Public f_NAME As String
        Public Shared f_SINGLETON As NullTickable

        Shared Sub New()
            NullTickable.f_SINGLETON = New NullTickable()
        End Sub

        Public Sub New()
            Me.jfields_NullTickable()
        End Sub

        Private Sub jfields_NullTickable()
            Me.f_NAME = "NulLTickable"
        End Sub
    

        Public Shared Overloads Function getInstance() As NullTickable
        Return NullTickable.f_SINGLETON
        End Function
    

        Public Overridable Overloads Sub processTick(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_NAME
        End Function

        Private Sub jimpl_TickableInterface_processTick_1(ByVal jp0 As AllBinaryLayerManager) Implements TickableInterface.processTick
            Me.processTick(jp0)
        End Sub

        Private Function jimpl_NamedInterface_getName_1() As String Implements NamedInterface.getName
            Return Me.getName()
        End Function
    End Class

End Namespace

