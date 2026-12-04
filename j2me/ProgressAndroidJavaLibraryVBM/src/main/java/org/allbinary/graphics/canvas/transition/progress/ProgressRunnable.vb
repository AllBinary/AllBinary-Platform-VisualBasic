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

    Public Class ProgressRunnable
        Inherits ARunnable
        Public f_midletActivity As SimpleProgressActivityInterface
        Public f_progressCanvas As ProgressCanvas
    

        Public Sub New(ByVal midletActivity As Activity, ByVal progressCanvas_ As ProgressCanvas)
        Dim midletActivity2 As MidletActivityBase = CType(midletActivity, MidletActivityBase)
        Me.f_midletActivity = CType(midletActivity2, SimpleProgressActivityInterface)
        Me.f_progressCanvas = progressCanvas_
        End Sub
    

        Public Overloads Overrides Sub run()
        End Sub
    End Class

End Namespace

