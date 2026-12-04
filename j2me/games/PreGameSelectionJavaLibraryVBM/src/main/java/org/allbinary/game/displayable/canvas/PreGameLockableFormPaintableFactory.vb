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

    Public Class PreGameLockableFormPaintableFactory
        Inherits ItemPaintableFactory
        Public f_lockedIndex As Integer
    

        Public Sub New(ByVal lockedIndex As Integer)
        Me.f_lockedIndex = lockedIndex
        End Sub
    

        Public Overloads Overrides Function getInstanceItemPaintable(ByVal paintableForm_ As PaintableForm) As ItemPaintable
        Return New PreGameLockablePaintable(CType(paintableForm_, ScrollCurrentSelectionForm), Me.f_lockedIndex)
        End Function
    End Class

End Namespace

