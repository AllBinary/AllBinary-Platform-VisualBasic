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

    Public Class CenterStaticViewPositionFactory
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal z As Integer) As ViewPositionBase
        Dim displayInfoSingleton_ As DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        Return New StaticViewPosition((displayInfoSingleton_.getLastWidth() >> 1), (displayInfoSingleton_.getLastHeight() >> 1), z)
        End Function
    End Class

End Namespace

