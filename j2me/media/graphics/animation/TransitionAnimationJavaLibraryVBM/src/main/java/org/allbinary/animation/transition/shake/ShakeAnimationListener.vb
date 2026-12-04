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

    Public Class ShakeAnimationListener

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub onSmallShakeEvent()
        End Sub
    

        Public Overridable Overloads Sub onMediumShakeEvent()
        End Sub
    

        Public Overridable Overloads Sub onLargeShakeEvent()
        End Sub
    

        Public Overridable Overloads Sub onShakeEvent(ByVal shakeEvent_ As ShakeEvent)
        End Sub
    

        Public Overridable Overloads Function [getType]() As Integer
        Return 0
        End Function
    End Class

End Namespace

