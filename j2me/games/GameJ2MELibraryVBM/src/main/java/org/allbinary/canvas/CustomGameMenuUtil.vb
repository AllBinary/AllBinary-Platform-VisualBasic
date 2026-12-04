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

    Public Class CustomGameMenuUtil

        Public Sub New()
        End Sub
    

        Public Shared Overloads Sub add(ByVal canvas_ As MyCanvas)
        Dim gameCommandsFactory_ As GameCommandsFactory = GameCommandsFactory.getInstance()
        If AppletUtil.isAppletLoader(canvas_) Then
        ElseIf J2MEUtil.isHTML() Then
        Else
            canvas_.addCommand(gameCommandsFactory_.f_EXIT_COMMAND)
        End If
        End Sub
    End Class

End Namespace

